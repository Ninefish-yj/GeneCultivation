using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火龙·升龙（火系大招样板，v7「分件 + 关键姿态分镜」重做）：
    /// 定位是「一团凝成龙形的火焰招式」，不是生物：龙首用实绘像素龙首分件（PxFireDragonArt 裁出颅/吻/角鬃/长须，刚性变换保持清晰），
    /// 躯干与尾是程序火焰缎带（关键姿态表驱动脊线 + 焰舌撕裂边 + 四段色阶 + 深红描边），喷息是手绘火流分件（PxFireDragonBreathArt）。
    /// 技能四拍（400×400 / 6.0s / 30fps / 180 帧）：
    /// ①蓄势预兆：地面法阵亮起 → 火焰涡流内聚 → 盘卷剪影成形 → 压紧 squash hold → 昂首（小冲击帧）；
    /// ②爆发：瞬间弹射（大姿态跳变 + 多段橙红残影 + 月牙焰刃 + 速度线 + 震屏）→ 冲顶 → 顶点盘 C hold → 炸开；
    /// ③命中/喷息：爆燃云团 + 宝珠环 + 冲击波 + 白闪冲击帧 → 龙首后弓蓄息 → 猛地前探喷出火流 + 扇形火墙（白闪冲击帧）；
    /// ④收势：龙形碎裂成焰屑/余烬飞散，法阵渐灭。节奏 慢-爆-停-散，全部关键姿态插值/PxStick 确定性随机，无 UnityEngine 依赖。
    /// </summary>
    public sealed partial class PxFireDragon : IPxEffect
    {
        public const int FrameW = 400;
        public const int FrameH = 400;
        public const int FrameOx = 0;
        public const int FrameOy = 0;
        public const float Duration = 6.0f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("fire-dragon", "火龙·升龙",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "dark");

        private const int AW = PxFireDragonArt.W;
        private const int AH = PxFireDragonArt.H;
        private const int BW = PxFireDragonBreathArt.W;
        private const int BH = PxFireDragonBreathArt.H;

        private static readonly uint OUT = PxColor.Hex("#2a0808");
        private static readonly uint DKR = PxColor.Hex("#7a0a0a");
        private static readonly uint RED = PxColor.Hex("#d42a16");
        private static readonly uint ORA = PxColor.Hex("#ff7a1a");
        private static readonly uint YEL = PxColor.Hex("#ffd84a");
        private static readonly uint HOT = PxColor.Hex("#fff6c0");
        private static readonly uint WHT = PxColor.Hex("#ffffff");

        private readonly uint[] _pal = PxFireDragonArt.Pal;
        private readonly sbyte[] _bidx = new sbyte[BW * BH];
        // 四姿态实绘分件索引（0 Coil / 1 Dash / 2 Apex / 3 Breath）
        private readonly sbyte[][] _pi = new sbyte[4][];
        private readonly int[] _pw = new int[4];
        private readonly int[] _ph = new int[4];

        private float _t;

        public PxFireDragon()
        {
            string[][] rowsArr = { PxFireDragonPoseArt.CoilRows, PxFireDragonPoseArt.DashRows, PxFireDragonPoseArt.ApexRows, PxFireDragonPoseArt.BreathRows };
            int[] ws = { PxFireDragonPoseArt.CoilW, PxFireDragonPoseArt.DashW, PxFireDragonPoseArt.ApexW, PxFireDragonPoseArt.BreathW };
            int[] hs = { PxFireDragonPoseArt.CoilH, PxFireDragonPoseArt.DashH, PxFireDragonPoseArt.ApexH, PxFireDragonPoseArt.BreathH };
            for (int k = 0; k < 4; k++)
            {
                _pw[k] = ws[k]; _ph[k] = hs[k];
                _pi[k] = new sbyte[ws[k] * hs[k]];
                for (int y = 0; y < hs[k]; y++)
                {
                    string row = rowsArr[k][y];
                    for (int x = 0; x < ws[k]; x++)
                        _pi[k][y * ws[k] + x] = row != null && x < row.Length ? PxFireDragonArt.IndexOf(row[x]) : (sbyte)-1;
                }
            }
            for (int y = 0; y < BH; y++)
            {
                string row = PxFireDragonBreathArt.Rows[y];
                for (int x = 0; x < BW; x++)
                {
                    int i = y * BW + x;
                    _bidx[i] = row != null && x < row.Length ? PxFireDragonArt.IndexOf(row[x]) : (sbyte)-1;
                }
            }
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float u = PxMath.Clamp(_t / Duration);
            float frame = _t * Fps;
            DrawBackShow(p, u, frame);
        }

        public void Draw(PxPainter p)
        {
            float u = PxMath.Clamp(_t / Duration);
            float frame = _t * Fps;
            DrawShow(p, u, frame);
        }
    }
}
