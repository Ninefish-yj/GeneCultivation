// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。


namespace Code.Combat.Fx.PixelFx
{
    /// <summary>领域 14 色同系色板共享表：同一色族只存一份，改色只改一处。</summary>
    public static class PxDomainPalettes
    {
        public static readonly uint[] P0 = { PxColor.Hex("#180606"), PxColor.Hex("#300C0A"), PxColor.Hex("#4C120E"), PxColor.Hex("#6C1A14"), PxColor.Hex("#8E221A"), PxColor.Hex("#B42C20"), PxColor.Hex("#D83828"), PxColor.Hex("#F54832"), PxColor.Hex("#FF6040"), PxColor.Hex("#FF7A50"), PxColor.Hex("#FF9668"), PxColor.Hex("#FFB486"), PxColor.Hex("#FFD6B0"), PxColor.Hex("#FFF8EA") };
        public static readonly uint[] P1 = { PxColor.Hex("#1A0F04"), PxColor.Hex("#33200A"), PxColor.Hex("#4F3210"), PxColor.Hex("#6E4816"), PxColor.Hex("#8F5E1C"), PxColor.Hex("#B37822"), PxColor.Hex("#D4962A"), PxColor.Hex("#F0B436"), PxColor.Hex("#FFCC44"), PxColor.Hex("#FFD95E"), PxColor.Hex("#FFE47E"), PxColor.Hex("#FFEEA2"), PxColor.Hex("#FFF6CC"), PxColor.Hex("#FFFDEE") };
        public static readonly uint[] P2 = { PxColor.Hex("#14100E"), PxColor.Hex("#2A2320"), PxColor.Hex("#423A34"), PxColor.Hex("#5A5048"), PxColor.Hex("#766A60"), PxColor.Hex("#8E3A22"), PxColor.Hex("#B44E2A"), PxColor.Hex("#D8703C"), PxColor.Hex("#EF9250"), PxColor.Hex("#FFAE64"), PxColor.Hex("#FFC87E"), PxColor.Hex("#FFDCA0"), PxColor.Hex("#FFF0C8"), PxColor.Hex("#FFFCEC") };
        public static readonly uint[] P3 = { PxColor.Hex("#140806"), PxColor.Hex("#2B0F08"), PxColor.Hex("#45170B"), PxColor.Hex("#632010"), PxColor.Hex("#872B10"), PxColor.Hex("#B53A0E"), PxColor.Hex("#DE4E12"), PxColor.Hex("#FA6A16"), PxColor.Hex("#FF8A20"), PxColor.Hex("#FFAE2A"), PxColor.Hex("#FFC840"), PxColor.Hex("#FFE472"), PxColor.Hex("#FFF3B0"), PxColor.Hex("#FFFDF0") };
        public static readonly uint[] P4 = { PxColor.Hex("#120B08"), PxColor.Hex("#241710"), PxColor.Hex("#38241A"), PxColor.Hex("#503222"), PxColor.Hex("#6B4630"), PxColor.Hex("#8A2A14"), PxColor.Hex("#B43C18"), PxColor.Hex("#DA541E"), PxColor.Hex("#F26A24"), PxColor.Hex("#FF862E"), PxColor.Hex("#FFA840"), PxColor.Hex("#FFC65C"), PxColor.Hex("#FFE290"), PxColor.Hex("#FFFAD8") };
        public static readonly uint[] P5 = { PxColor.Hex("#140E08"), PxColor.Hex("#2A1C10"), PxColor.Hex("#402A18"), PxColor.Hex("#583A22"), PxColor.Hex("#744C2C"), PxColor.Hex("#966238"), PxColor.Hex("#B87C44"), PxColor.Hex("#D89852"), PxColor.Hex("#F0B262"), PxColor.Hex("#FFC878"), PxColor.Hex("#FFDA90"), PxColor.Hex("#FFE8AC"), PxColor.Hex("#FFF4D0"), PxColor.Hex("#FFFDF0") };
        public static readonly uint[] P6 = { PxColor.Hex("#160404"), PxColor.Hex("#2E0806"), PxColor.Hex("#4A0D0A"), PxColor.Hex("#6A120E"), PxColor.Hex("#8F1A10"), PxColor.Hex("#B82214"), PxColor.Hex("#D9301A"), PxColor.Hex("#F0421E"), PxColor.Hex("#FF5A28"), PxColor.Hex("#FF7A34"), PxColor.Hex("#FF9E48"), PxColor.Hex("#FFC468"), PxColor.Hex("#FFE6A8"), PxColor.Hex("#FFFBE8") };
        public static readonly uint[] P7 = { PxColor.Hex("#16070E"), PxColor.Hex("#2C0D18"), PxColor.Hex("#451226"), PxColor.Hex("#631934"), PxColor.Hex("#852344"), PxColor.Hex("#AB2C52"), PxColor.Hex("#D03862"), PxColor.Hex("#F0486E"), PxColor.Hex("#FF6078"), PxColor.Hex("#FF7C88"), PxColor.Hex("#FF9898"), PxColor.Hex("#FFB8B0"), PxColor.Hex("#FFD8CC"), PxColor.Hex("#FFF2EA") };
        public static readonly uint[] P8 = { PxColor.Hex("#1C0C0A"), PxColor.Hex("#361814"), PxColor.Hex("#522520"), PxColor.Hex("#70342C"), PxColor.Hex("#8F473A"), PxColor.Hex("#B45A48"), PxColor.Hex("#D4705A"), PxColor.Hex("#F0866C"), PxColor.Hex("#FF9C80"), PxColor.Hex("#FFB096"), PxColor.Hex("#FFC6AE"), PxColor.Hex("#FFDAC6"), PxColor.Hex("#FFECDE"), PxColor.Hex("#FFF9F2") };
        public static readonly uint[] P9 = { PxColor.Hex("#1A1206"), PxColor.Hex("#33240B"), PxColor.Hex("#4F3810"), PxColor.Hex("#6E5117"), PxColor.Hex("#8F6A1E"), PxColor.Hex("#B88A26"), PxColor.Hex("#D9A62E"), PxColor.Hex("#F0C13A"), PxColor.Hex("#FFD44A"), PxColor.Hex("#FFE06A"), PxColor.Hex("#FFEB8E"), PxColor.Hex("#FFF4B8"), PxColor.Hex("#FFFCE0"), PxColor.Hex("#FFFFFF") };
        public static readonly uint[] P10 = { PxColor.Hex("#1C1712"), PxColor.Hex("#322A20"), PxColor.Hex("#4A3E30"), PxColor.Hex("#655644"), PxColor.Hex("#85735C"), PxColor.Hex("#A88460"), PxColor.Hex("#C8A478"), PxColor.Hex("#E6C494"), PxColor.Hex("#F5D8AC"), PxColor.Hex("#FFE4C0"), PxColor.Hex("#FFEED6"), PxColor.Hex("#FFF6E6"), PxColor.Hex("#FFFCF4"), PxColor.Hex("#FFFFFF") };
        public static readonly uint[] P11 = { PxColor.Hex("#1A140A"), PxColor.Hex("#332816"), PxColor.Hex("#4E3E22"), PxColor.Hex("#6B562E"), PxColor.Hex("#8A7040"), PxColor.Hex("#AA8A52"), PxColor.Hex("#C8A466"), PxColor.Hex("#E4BE7C"), PxColor.Hex("#FFD494"), PxColor.Hex("#FFE0A8"), PxColor.Hex("#FFEABC"), PxColor.Hex("#FFF2D0"), PxColor.Hex("#FFF8E2"), PxColor.Hex("#FFFDF2") };
        public static readonly uint[] P12 = { PxColor.Hex("#141210"), PxColor.Hex("#262220"), PxColor.Hex("#3E3834"), PxColor.Hex("#58504A"), PxColor.Hex("#7A716A"), PxColor.Hex("#6E3A1E"), PxColor.Hex("#9C5228"), PxColor.Hex("#C46E34"), PxColor.Hex("#E08A44"), PxColor.Hex("#F2A658"), PxColor.Hex("#FFC070"), PxColor.Hex("#FFDA98"), PxColor.Hex("#FFF0C4"), PxColor.Hex("#FFFDF0") };
        public static readonly uint[] P13 = { PxColor.Hex("#120D12"), PxColor.Hex("#241A22"), PxColor.Hex("#3A2A34"), PxColor.Hex("#523A46"), PxColor.Hex("#6C4C5A"), PxColor.Hex("#7E3A3E"), PxColor.Hex("#A04A48"), PxColor.Hex("#C45C54"), PxColor.Hex("#E4766A"), PxColor.Hex("#FF9080"), PxColor.Hex("#FFAA9A"), PxColor.Hex("#FFC8B8"), PxColor.Hex("#FFE0D4"), PxColor.Hex("#FFF6EE") };
        public static readonly uint[] P14 = { PxColor.Hex("#0D141B"), PxColor.Hex("#17242F"), PxColor.Hex("#213644"), PxColor.Hex("#2F4C5E"), PxColor.Hex("#436373"), PxColor.Hex("#4E7E96"), PxColor.Hex("#5E97B0"), PxColor.Hex("#75B1C8"), PxColor.Hex("#8FC9DC"), PxColor.Hex("#A9DCEB"), PxColor.Hex("#C6ECF4"), PxColor.Hex("#DDF4F9"), PxColor.Hex("#EEFAFC"), PxColor.Hex("#FFFFFF") };
        public static readonly uint[] P15 = { PxColor.Hex("#0B1620"), PxColor.Hex("#122636"), PxColor.Hex("#1A384E"), PxColor.Hex("#264E66"), PxColor.Hex("#376377"), PxColor.Hex("#3E7E96"), PxColor.Hex("#4C96AC"), PxColor.Hex("#61AEBE"), PxColor.Hex("#7CC4D0"), PxColor.Hex("#9CD6DC"), PxColor.Hex("#BCE5E6"), PxColor.Hex("#D6F0F0"), PxColor.Hex("#ECF8F8"), PxColor.Hex("#FFFFFF") };
        public static readonly uint[] P16 = { PxColor.Hex("#0C101C"), PxColor.Hex("#151B2E"), PxColor.Hex("#1E2740"), PxColor.Hex("#2A3552"), PxColor.Hex("#3A4462"), PxColor.Hex("#475A7C"), PxColor.Hex("#567290"), PxColor.Hex("#6E8CA4"), PxColor.Hex("#89A6BC"), PxColor.Hex("#A6C0D2"), PxColor.Hex("#C4D9E6"), PxColor.Hex("#DCEBF2"), PxColor.Hex("#EEF6F9"), PxColor.Hex("#FFFFFF") };
        public static readonly uint[] P17 = { PxColor.Hex("#0A1515"), PxColor.Hex("#112424"), PxColor.Hex("#183533"), PxColor.Hex("#224B46"), PxColor.Hex("#325F57"), PxColor.Hex("#3A7A6C"), PxColor.Hex("#499382"), PxColor.Hex("#61AE9A"), PxColor.Hex("#7CC6AC"), PxColor.Hex("#9CDCC2"), PxColor.Hex("#BCECD8"), PxColor.Hex("#D9F4E8"), PxColor.Hex("#EDFAF3"), PxColor.Hex("#FFFFFF") };
        public static readonly uint[] P18 = { PxColor.Hex("#0A121E"), PxColor.Hex("#102033"), PxColor.Hex("#17304A"), PxColor.Hex("#214460"), PxColor.Hex("#2E5870"), PxColor.Hex("#386E86"), PxColor.Hex("#45869C"), PxColor.Hex("#5A9FB2"), PxColor.Hex("#74B7C6"), PxColor.Hex("#93CDD8"), PxColor.Hex("#B4E0E6"), PxColor.Hex("#D2EFF0"), PxColor.Hex("#EAF7F7"), PxColor.Hex("#FFFFFF") };
        public static readonly uint[] P19 = { PxColor.Hex("#080D16"), PxColor.Hex("#0F1726"), PxColor.Hex("#162438"), PxColor.Hex("#1F3348"), PxColor.Hex("#2C4256"), PxColor.Hex("#365568"), PxColor.Hex("#456B7C"), PxColor.Hex("#5A8494"), PxColor.Hex("#769EB0"), PxColor.Hex("#96BAC8"), PxColor.Hex("#B7D6DE"), PxColor.Hex("#D3EAEE"), PxColor.Hex("#ECF6F7"), PxColor.Hex("#FFFFFF") };
        public static readonly uint[] P20 = { PxColor.Hex("#0E151E"), PxColor.Hex("#16263A"), PxColor.Hex("#203A52"), PxColor.Hex("#2C506C"), PxColor.Hex("#38698A"), PxColor.Hex("#4484A6"), PxColor.Hex("#529DBE"), PxColor.Hex("#68B4D0"), PxColor.Hex("#82C9DE"), PxColor.Hex("#9FDCEA"), PxColor.Hex("#BCE8F1"), PxColor.Hex("#D6F2F7"), PxColor.Hex("#EAF9FB"), PxColor.Hex("#FFFFFF") };
        public static readonly uint[] P21 = { PxColor.Hex("#0B1417"), PxColor.Hex("#132529"), PxColor.Hex("#1D393D"), PxColor.Hex("#2A5052"), PxColor.Hex("#3B6562"), PxColor.Hex("#448276"), PxColor.Hex("#549C8C"), PxColor.Hex("#6DB6A2"), PxColor.Hex("#89CCB6"), PxColor.Hex("#A9DFCB"), PxColor.Hex("#C8ECD9"), PxColor.Hex("#DDF5E7"), PxColor.Hex("#EEFAF2"), PxColor.Hex("#FFFFFF") };
        public static readonly uint[] P22 = { PxColor.Hex("#0D1120"), PxColor.Hex("#161C33"), PxColor.Hex("#202945"), PxColor.Hex("#2C3856"), PxColor.Hex("#3D4966"), PxColor.Hex("#4A5F84"), PxColor.Hex("#5C7898"), PxColor.Hex("#7591AC"), PxColor.Hex("#90AAC2"), PxColor.Hex("#ADC4D6"), PxColor.Hex("#CBD9E8"), PxColor.Hex("#E2EEF4"), PxColor.Hex("#F1F7F9"), PxColor.Hex("#FFFFFF") };
        public static readonly uint[] P23 = { PxColor.Hex("#0E0C1C"), PxColor.Hex("#1A1633"), PxColor.Hex("#26204A"), PxColor.Hex("#332B63"), PxColor.Hex("#42387C"), PxColor.Hex("#554A96"), PxColor.Hex("#6A60AD"), PxColor.Hex("#837CBD"), PxColor.Hex("#9D9CD2"), PxColor.Hex("#B8B8E4"), PxColor.Hex("#D2D2F0"), PxColor.Hex("#E8E8F8"), PxColor.Hex("#F4F4FC"), PxColor.Hex("#FFFFFF") };
        public static uint[] Get(int index)
        {
            return index >= 0 && index < _all.Length ? _all[index] : null;
        }
        private static readonly uint[][] _all = {
            P0,
            P1,
            P2,
            P3,
            P4,
            P5,
            P6,
            P7,
            P8,
            P9,
            P10,
            P11,
            P12,
            P13,
            P14,
            P15,
            P16,
            P17,
            P18,
            P19,
            P20,
            P21,
            P22,
            P23
        };
    }
}
