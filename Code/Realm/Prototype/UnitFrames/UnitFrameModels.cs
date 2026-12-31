using System.Collections.Generic;

namespace Code.Realm.Prototype.UnitFrames
{
    /// <summary>
    /// 原创单位帧动画分组（与原版 <see cref="ActorAnimationSequences"/> 的帧名前缀对齐，反编译 719 核实）：
    /// idle_0..3（≤4）、walk_0..5、swim_0..5；<c>_head</c>/<c>_item</c> 为附加部件，本加载器首版只取主帧。
    /// </summary>
    public enum UnitFrameAnim
    {
        Idle,
        Walk,
        Swim
    }

    /// <summary>清单中单个帧的元数据（与 tools/unit_atlas_slice.py 产物 <c>unit_sprites.json</c> 的 Frames 条目对齐）。</summary>
    public sealed class UnitFrameEntry
    {
        /// <summary>磁盘文件名（含扩展名，如 <c>myunit_idle_0.png</c>）。</summary>
        public string File;

        /// <summary>Sprite.name，权威取帧键（如 <c>idle_0</c>），必须落在 asset 的 animation_idle/walk/swim 数组里。</summary>
        public string Name;

        /// <summary>所属分组（由 <see cref="Name"/> 解析得到）。</summary>
        public UnitFrameAnim Anim;

        /// <summary>组内帧序号（数值，非字典序）。</summary>
        public int Seq;

        /// <summary>裁 bbox（x,y,w,h）；无裁剪时为 null。仅记录，不参与取帧。</summary>
        public int[] Bbox;
    }

    /// <summary>
    /// 单位帧清单的纯逻辑模型（不绑定 Newtonsoft / Unity）。JSON 反序列化在 Unity 加载器内完成，
    /// 反序列化后映射到本模型，交由纯逻辑层校验与排序。
    /// </summary>
    public sealed class UnitFrameManifest
    {
        /// <summary>默认轴心 X（0..1），居中 0.5。</summary>
        public float PivotX = 0.5f;

        /// <summary>默认轴心 Y（0..1），居中 0.5；站立脚底对齐候选初值 ≈0.15，待实机校准。</summary>
        public float PivotY = 0.5f;

        /// <summary>每单位像素数（Pixels Per Unit）；首件实体落地后对照原版校准，缺省 1。</summary>
        public float Ppu = 1f;

        /// <summary>单格宽（px）；0 = 由贴图尺寸自适应。</summary>
        public int CellW;

        /// <summary>单格高（px）；0 = 由贴图尺寸自适应。</summary>
        public int CellH;

        /// <summary>过滤模式标记（清单字符串，Point/Bilinear）；单位实体贴图固定 Point 硬边像素。</summary>
        public string FilterMode = "Point";

        /// <summary>分组 → 帧名有序清单（清单文件里的顺序未必有序，校验层按 Seq 重排）。</summary>
        public readonly Dictionary<UnitFrameAnim, List<string>> Animations =
            new Dictionary<UnitFrameAnim, List<string>>();

        /// <summary>帧明细（文件名 / 帧名 / 分组 / 序号 / bbox）。</summary>
        public readonly List<UnitFrameEntry> Frames = new List<UnitFrameEntry>();
    }

    /// <summary>清单校验结果。<see cref="Ok"/> 为 false 时调用方应回退原版外形，不得出帧。</summary>
    public sealed class UnitFrameValidationReport
    {
        public bool Ok = true;
        public readonly List<string> Errors = new List<string>();
        public readonly List<string> Warnings = new List<string>();

        public void AddError(string pMessage)
        {
            Ok = false;
            Errors.Add(pMessage);
        }

        public void AddWarning(string pMessage)
        {
            Warnings.Add(pMessage);
        }
    }
}
