// ============================================================
// 文件: CombatFxArt.Crack.cs
// 归属: CombatFxArt（程序化战斗图元工厂）
// 职责: 地面裂纹路径生成与绘制
// 说明: 由原 CombatFxArt.cs 按职责拆分，方法体与行为未改动。
// ============================================================
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {
        // v0.45.23：预生成裂纹路径（随机游走+弹坑+三层效果）
        private static void BuildCrackPaths()
        {
            // 41x41图元，中心在(20,20)，弹坑半径约6
            float cx = 20f, cy = 20f;
            float crater = 6f;
            int count = 9; // 9条主干（8-11 条区间）
            float minLen = 8f, maxLen = 16f;
            
            var segs = new System.Collections.Generic.List<float>();
            var segW = new System.Collections.Generic.List<float>();
            var rubble = new System.Collections.Generic.List<Vector2>();
            
            System.Random rng = new System.Random(42); // 固定种子，和游戏一致
            
            // 8-11条主干，每条随机游走
            float baseAng = (float)rng.NextDouble() * Mathf.PI * 2f;
            for (int i = 0; i < count; i++)
            {
                float a = baseAng + i * Mathf.PI * 2f / count + ((float)rng.NextDouble() - 0.5f) * 0.6f;
                float len = Mathf.Lerp(minLen, maxLen, (float)rng.NextDouble());
                WalkCrack(segs, segW, cx, cy, 
                    cx + Mathf.Cos(a) * crater * 0.85f, 
                    cy + Mathf.Sin(a) * crater * 0.85f, 
                    a, len, true, rng);
            }
            
            // 散落碎石（6-17块）
            int rubbleCount = 6 + count;
            for (int i = 0; i < rubbleCount; i++)
            {
                float a = (float)rng.NextDouble() * Mathf.PI * 2f;
                float d = crater * (1.3f + (float)rng.NextDouble() * 1.4f);
                rubble.Add(new Vector2(cx + Mathf.Cos(a) * d, cy + Mathf.Sin(a) * d));
            }
            
            _crackSegs = segs.ToArray();
            _crackSegW = segW.ToArray();
            _crackRubble = rubble.ToArray();
        }
        
        // v0.45.23：裂纹随机游走
        private static void WalkCrack(System.Collections.Generic.List<float> segs, System.Collections.Generic.List<float> segW,
            float cx, float cy, float fx, float fy, float ang, float len, bool main, System.Random rng)
        {
            int steps = Mathf.RoundToInt(len);
            float prevX = fx, prevY = fy;
            
            for (int s = 0; s < steps; s++)
            {
                float k = s / (float)steps;
                ang += ((float)rng.NextDouble() - 0.5f) * 0.7f;
                fx += Mathf.Cos(ang);
                fy += Mathf.Sin(ang);
                
                // 记录线段
                segs.Add(prevX); segs.Add(prevY);
                segs.Add(fx); segs.Add(fy);
                
                // 线宽：近中心粗（2.2px），远中心细（0.8px）
                float w = main ? Mathf.Lerp(2.2f, 0.8f, k) : 1.2f;
                segW.Add(w);
                
                prevX = fx; prevY = fy;
                
                // 随机分支（7%概率）
                if (main && k > 0.2f && rng.NextDouble() < 0.07)
                {
                    float side = rng.NextDouble() < 0.5 ? -1f : 1f;
                    WalkCrack(segs, segW, cx, cy, fx, fy, 
                        ang + side * (0.5f + (float)rng.NextDouble() * 0.6f), 
                        3f + (float)rng.NextDouble() * len * 0.3f, false, rng);
                }
            }
        }
        
        private static float CrackAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            
            // v0.45.23：预生成随机游走裂纹路径
            if (_crackSegs != null && _crackSegs.Length > 0)
            {
                float minDist = 999f;
                for (int i = 0; i < _crackSegW.Length; i++)
                {
                    float x1 = _crackSegs[i * 4];
                    float y1 = _crackSegs[i * 4 + 1];
                    float x2 = _crackSegs[i * 4 + 2];
                    float y2 = _crackSegs[i * 4 + 3];
                    float wSeg = _crackSegW[i];
                    float d = SegDist(x, y, x1, y1, x2, y2);
                    if (d < wSeg)
                    {
                        float segA = 1f - d / wSeg;
                        if (segA > a) a = segA;
                    }
                }
            }
            
            // v0.45.23：弹坑效果（中心椭圆，带深度渐变）
            float dx = x - cx, dy = y - cy;
            float craterR = 6f;
            float e = Mathf.Sqrt((dx / craterR) * (dx / craterR) + (dy / craterR) * (dy / craterR));
            if (e <= 1f)
            {
                float depth = 1f - e;
                float craterA = Mathf.Lerp(0.45f, 0.85f, depth);
                if (craterA > a) a = craterA;
            }
            
            // v0.45.23：碎石效果（随机散点）
            if (_crackRubble != null)
            {
                for (int i = 0; i < _crackRubble.Length; i++)
                {
                    float rx = _crackRubble[i].x, ry = _crackRubble[i].y;
                    float d = Mathf.Sqrt((x - rx) * (x - rx) + (y - ry) * (y - ry));
                    if (d < 1.5f)
                    {
                        float rubbleA = 1f - d / 1.5f;
                        if (rubbleA > a) a = rubbleA * 0.85f;
                    }
                }
            }
            
            return Mathf.Clamp01(a);
        }

    }
}
