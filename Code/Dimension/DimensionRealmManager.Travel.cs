using System;
using System.IO;
using Code.Core;
using Code.Data;
using Code.UI;

namespace Code.Dimension
{
    public static partial class DimensionRealmManager
    {
        private sealed class Visit
        {
            internal UnitDimensionSpace Space;
            internal long ActorId;
            internal long LocalId;
            internal DimensionWorldArchive Home;
            internal LiveWorld Background;
            internal ActorData DepartingActor;
            internal double LastTime;
        }

        private sealed class TravelLoad
        {
            internal DimensionWorldFiles Files;
            internal Visit Entering;
            internal DimensionWorldArchive Departed;
            internal int Width;
            internal int Height;
            internal int Absorbed;
        }

        private static Visit _visit;
        private static Visit _requested;
        private static TravelLoad _loading;

        public static bool IsVisiting => _visit != null;
        public static bool IsTravelPending => _requested != null || _loading != null;
        public static UnitDimensionSpace VisitingSpace => _visit?.Space;
        public static Actor Traveler
        {
            get
            {
                Actor actor = IsVisiting ? ActorLookup.ById(_visit.LocalId) : null;
                return actor != null && actor.isAlive() ? actor : null;
            }
        }

        internal static bool IsTravelLoad(string folder) =>
            _loading != null && string.Equals(folder, _loading.Files.Folder, StringComparison.Ordinal);

        private static bool HasAccess(UnitDimensionSpace space, Actor actor)
        {
            if (actor == null || !actor.isAlive() || actor.asset.skip_save) return false;
            long id = actor.getID();
            return space != null && GetSpace(space.OwnerId) == space && !space.IsHeirlessRuin
                && space.Region?.Carved == true
                && (id == space.OwnerId || space.Residents.Contains(id)) && !IsBanned(space.OwnerId, id)
                && DimensionRealmRules.StageForTier(CultivationData.GetRealmTier(actor)) != DimensionSpaceStage.None;
        }

        // 仅供显式载入原版地图的调用方使用。单位派遣、召回和自主往返不进入读档队列。
        public static bool LoadSpaceForEditing(long ownerId, long actorId)
        {
            var space = GetSpace(ownerId);
            if (SmoothLoader.isLoading() || !CanEnter(space, ActorLookup.ById(actorId)) ||
                !_away.IsEmpty)
            {
                DSDebug.Warning($"[维度空间] 无法独占载入地图，主人 {ownerId}，单位 {actorId}");
                return false;
            }
            _requested = new Visit { Space = space, ActorId = actorId };
            return true;
        }

        public static bool ReturnToMainWorld()
        {
            if (!IsVisiting || IsTravelPending || SmoothLoader.isLoading())
            {
                DSDebug.Warning("[维度空间] 当前没有可结束的访问");
                return false;
            }
            _requested = _visit;
            return true;
        }

        // UI 只排队。年度队列排空后再捕获当前地图，避免把帧内的旧单位引用带入新世界。
        private static void ProcessTravel()
        {
            Visit request = _requested;
            bool absorb = request == null && !IsVisiting && _world.Collapsed.Count > 0;
            if (request == null && !absorb) return;
            _requested = null;
            if (!absorb && !IsVisiting && (!_away.IsEmpty ||
                !CanEnter(request.Space, ActorLookup.ById(request.ActorId))))
            {
                NotifyMinor("dim_window_travel_blocked");
                return;
            }

            FlushLiveWorlds();
            var load = new TravelLoad { Files = new DimensionWorldFiles() };
            bool scheduled = false;
            try
            {
                SavedMap target;
                if (absorb)
                    target = PrepareAccretion(load);
                else if (IsVisiting)
                    target = ComposeHome(load.Files, out load.Departed);
                else
                {
                    load.Entering = request;
                    target = PrepareDestination(request, load.Files);
                }
                load.Width = checked(target.width * DimensionRealMapRules.ZoneTileSize);
                load.Height = checked(target.height * DimensionRealMapRules.ZoneTileSize);
                DimensionRealmWindow.Hide();
                ResetLiveWorlds();
                _loading = load;
                target.check();
                SmoothLoader.prepare();
                World.world.save_manager.loadData(target, load.Files.Folder);
                scheduled = true;
            }
            finally
            {
                // 原版异步加载仍要从该目录读取统计数据库和附档。
                if (!scheduled)
                {
                    _loading = null;
                    load.Files.Dispose();
                }
            }
        }

        private static SavedMap PrepareDestination(Visit visit, DimensionWorldFiles files)
        {
            using (var source = new DimensionWorldFiles())
            {
                visit.Home = source.Capture(true);
                SavedMap home = source.ReadMap();
                CleanSnapshotTerrain(home);
                // 主图快照与当前原版对象已隔离，旅行者不参与后台移动、生产或繁殖。
                SavedMap target = OpenDestination(visit.Space, files);
                visit.LocalId = DimensionTraveler.Enter(home, target, visit.ActorId, visit.Space.Region,
                    CanLand, (x, y) => DSDebug.Verbose($"[维度空间] 门口不可通行，落点移至 ({x},{y})"));
                visit.DepartingActor = home.actors_data.Find(a => a.id == visit.ActorId);
                home.actors_data.Remove(visit.DepartingActor);
                visit.Background = new LiveWorld(home, DimensionRealMapRules.StableSeed(home.width * 65536L + home.height));
                visit.LastTime = target.mapStats.world_time;
                ActorData traveler = target.actors_data.Find(a => a.id == visit.LocalId);
                target.camera_pos_x = traveler.x;
                target.camera_pos_y = traveler.y;
                target.camera_zoom = home.camera_zoom;
                target.mapStats.population = target.actors_data.Count;
                return target;
            }
        }

        private static bool CleanSnapshotTerrain(SavedMap map) =>
            DimensionLayout.RestoreTemporaryTerrain(ReadTerrain(map),
                Code.Combat.TerrainRewrite.TerrainRewriteRuntime.TemporaryTerrainOrigins());

        private static bool CanLand(string id)
        {
            TileType tile = AssetManager.tiles.get(id);
            if (tile == null || tile.id != id) throw new InvalidDataException("无法识别维度地形 " + id);
            return !tile.block && !tile.liquid;
        }

        // 在后台世界的独立副本上归还旅行者，自动存档不修改下次合成的来源。
        private static SavedMap ComposeHome(DimensionWorldFiles files, out DimensionWorldArchive departed)
        {
            using (var current = new DimensionWorldFiles())
            {
                AdvanceHomeSnapshot();
                departed = current.Capture(false);
                SavedMap child = current.ReadMap();
                CleanSnapshotTerrain(child);
                _visit.Background.Terrain();
                var background = _visit.Background.Map;
                background.actors_data.Add(_visit.DepartingActor);
                try { _visit.Home.Map = files.Encode(background); }
                finally { background.actors_data.RemoveAt(background.actors_data.Count - 1); }
                SavedMap home = files.Restore(_visit.Home);
                DimensionTraveler.Return(home, child, _visit.ActorId, _visit.LocalId, Traveler != null);
                home.mapStats.population = home.actors_data.Count;
                child.mapStats.population = child.actors_data.Count;
                departed.Map = current.Encode(child);
                return home;
            }
        }

        private static void AdvanceHomeSnapshot()
        {
            double now = World.world.map_stats.world_time;
            _visit.Background.Advance(DimensionEcology.Elapsed(_visit.LastTime, now));
            _visit.LastTime = now;
        }

        internal static SavedMap SaveVisit(string folder, bool compress)
        {
            using (var files = new DimensionWorldFiles())
            {
                SavedMap home = ComposeHome(files, out var departed);
                VisitingSpace.WorldArchive = departed;
                DimensionWorldFiles.CommitHome(folder, compress, home, _visit.Home);
                return home;
            }
        }

        private static void CompleteTravel()
        {
            TravelLoad load = _loading;
            if (MapBox.width != load.Width || MapBox.height != load.Height)
                throw new InvalidDataException("切换后的世界尺寸与快照不一致");
            if (load.Absorbed > 0)
            {
                _world.Collapsed.RemoveRange(0, load.Absorbed);
                _world.MainRegion = new DimensionMapRect(0, 0, load.Width, load.Height);
                NotifyMinor("dim_evt_absorbed", load.Absorbed, load.Width, load.Height);
            }
            else if (load.Entering != null)
            {
                Actor actor = ActorLookup.ById(load.Entering.LocalId);
                if (actor == null || !actor.isAlive() || !DimensionTraveler.MatchesOrigin(actor.data, load.Entering.ActorId))
                    throw new InvalidDataException("维度加载后缺少旅行者 " + load.Entering.LocalId);
                CultivationData.SetInDimensionSpace(actor, true);
            }
            else VisitingSpace.WorldArchive = load.Departed;
            _visit?.Background.Dispose();
            _visit = load.Entering;
            _lastSceneTime = World.world.map_stats.world_time;
            _loading = null;
            load.Files.Dispose();
        }

        private static void ResetTravel()
        {
            _requested = null;
            _visit?.Background.Dispose();
            _visit = null;
            _loading?.Files.Dispose();
            _loading = null;
        }
    }
}
