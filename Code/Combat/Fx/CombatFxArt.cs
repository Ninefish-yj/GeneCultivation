using System;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {
        private static Sprite[] _hitStars;
        internal static Sprite[] HitStars { get { EnsureInit(); return _hitStars; } }
        private static Sprite[] _sparks;
        internal static Sprite[] Sparks { get { EnsureInit(); return _sparks; } }
        private static Sprite _glint;
        internal static Sprite Glint { get { EnsureInit(); return _glint; } }
        private static Sprite _white;
        internal static Sprite White { get { EnsureInit(); return _white; } }

        private static Sprite _detailedFireVortex;
        internal static Sprite DetailedFireVortex { get { EnsureInit(); return _detailedFireVortex; } }
        private static Sprite _detailedSoulLantern;
        internal static Sprite DetailedSoulLantern { get { EnsureInit(); return _detailedSoulLantern; } }

        private static Sprite _atomBeam;
        internal static Sprite AtomBeam { get { EnsureInit(); return _atomBeam; } }

        private static int _initState;

        private static void EnsureInit()
        {
            if (_initState != 0) return;
            _initState = 1;
            try
            {
                _initState = Init() ? 2 : 0;
            }
            catch (Exception e)
            {
                _initState = 0;
                Code.Core.DSDebug.Error("[CombatFxArt] 初始化异常: " + e.Message);
            }
        }

        private static bool Init()
        {
            try
            {
                _hitStars = new[]
                {
                    Make(9, 9, (x, y) => Star5At(x, y, 9, 9, 4.2f)),
                    Make(13, 13, (x, y) => Star5At(x, y, 13, 13, 6.1f)),
                    Make(17, 17, (x, y) => Star5At(x, y, 17, 17, 8.0f))
                };
                _sparks = new[]
                {
                    Make(5, 5, (x, y) => Diamond(x, y, 5, 5, 1.6f)),
                    Make(7, 7, (x, y) => Diamond(x, y, 7, 7, 2.4f)),
                    Make(9, 9, (x, y) => Diamond(x, y, 9, 9, 3.2f)),
                    Make(3, 9, (x, y) => Bar(x, y, 3, 9, 0.9f)),
                    Make(5, 13, (x, y) => Bar(x, y, 5, 13, 1.5f))
                };
                _glint = Make(48, 48, (x, y) => MangaGlintAt(x, y, 48, 48), DesignPpu(9, 48));
                _white = Make(1, 1, (x, y) => 1f);
                _detailedFireVortex = MakeDetailedFireVortex(160, 160);
                _detailedSoulLantern = MakeDetailedSoulLantern(160, 160);
                _atomBeam = MakeAtomBeam(96, 96);
                _atomGroundDisc = MakeAtomGroundDisc(96, 96);
                _handRuneRing = MakeHandRuneRing(128, 128);
                _handDivineCircle = MakeHandDivineCircle(128, 128);
                _handRuneGlow = MakeHandRuneGlow(64, 64);
                _handAsh = MakeHandAsh(64, 64);
                _handEmber = MakeHandEmber(64, 64);
                _handScorch = MakeHandScorch(64, 64);
                _handEmbersFloat = MakeHandEmbersFloat(64, 64);
                BakeRunes();
                ApplyExternalOverrides();
                FlushAtlas();
                return true;
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Error("[CombatFxArt] 精灵生成失败: " + e.Message);
                return false;
            }
        }

    }
}
