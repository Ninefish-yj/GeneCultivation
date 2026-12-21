# 现有特效缺陷清单（roster 定义 vs 实现）

技巧总数 450；无缺陷（不计素材互借）393

- P_NOFX: 37
- P_STAGE: 19
- P_DUR: 3
- P_FRAME: 3
- P_PAL: 1
- P_SHARED: 1

| id | 名称 | kind | 原型 | 批次 | 缺陷 | 说明 |
|---|---|---|---|---|---|---|
| `tq_furan` | 复燃 | Hex | 投射召唤 | B4 | P_STAGE | stages 4 段无实现 |
| `tq_liaoren` | 燎刃 | Melee | 武器斩击 | B1 | P_STAGE | stages 4 段无实现 |
| `tq_liushi` | 流矢 | Ranged | 投射召唤 | B2 | P_STAGE | stages 4 段无实现 |
| `tq_tuihuo` | 退火 | Mobility | 投射召唤 | B2 | P_STAGE | stages 4 段无实现 |
| `tq_yinran` | 引燃 | Field | 领域光环 | B2 | P_DUR,P_FRAME,P_STAGE | 时长 1.60s≠1.50s；帧数 48≠45；stages 4 段无实现 |
| `tq_yuwen` | 余温护体 | Boon | 领域光环 | B4 | P_STAGE | stages 4 段无实现 |
| `tq_huozhong` | 火种 | Ranged | 投射召唤 | B2 | P_NOFX | roster 无 fxDesign |
| `tq_wenyang` | 温养 | Boon | 领域光环 | B4 | P_NOFX | roster 无 fxDesign |
| `tq_liuwen` | 留温 | Field | 腿脚 | B4 | P_NOFX | roster 无 fxDesign |
| `tq_yanghuo` | 养火环 | Field | 拳掌指 | B4 | P_STAGE | stages 4 段无实现 |
| `tq_tianxin` | 添薪 | Boon | 腿脚 | B4 | P_NOFX | roster 无 fxDesign |
| `tq_shouxin` | 守薪 | Boon | 腿脚 | B4 | P_NOFX | roster 无 fxDesign |
| `tq_yaxin` | 压薪 | Melee | 拳掌指 | B1 | P_NOFX | roster 无 fxDesign |
| `tq_zhuohuan` | 灼环 | Field | 拳掌指 | B4 | P_STAGE | stages 4 段无实现 |
| `tq_chouxin` | 抽薪 | Hex | 腿脚 | B4 | P_NOFX | roster 无 fxDesign |
| `tq_xuxin` | 续薪 | Field | 腿脚 | B4 | P_NOFX | roster 无 fxDesign |
| `tq_fenfeng` | 焚风卷 | Ranged | 拳掌指 | B1 | P_STAGE | stages 4 段无实现 |
| `tq_fengren` | 焚风刃 | Ranged | 投射召唤 | B2 | P_DUR,P_FRAME,P_STAGE | 时长 1.00s≠0.90s；帧数 30≠27；stages 4 段无实现 |
| `tq_fengyin` | 风引 | Ranged | 投射召唤 | B2 | P_NOFX | roster 无 fxDesign |
| `tq_fengkou` | 风口 | Field | 领域光环 | B4 | P_NOFX | roster 无 fxDesign |
| `tq_huibu` | 灰步 | Mobility | 投射召唤 | B2 | P_STAGE | stages 4 段无实现 |
| `tq_fenglie` | 风裂 | Hex | 投射召唤 | B4 | P_NOFX | roster 无 fxDesign |
| `tq_nifeng` | 逆风 | Mobility | 投射召唤 | B4 | P_NOFX | roster 无 fxDesign |
| `tq_jiaofeng` | 焦风 | Field | 腿脚 | B4 | P_NOFX | roster 无 fxDesign |
| `tq_ronggu` | 熔骨穿 | Melee | 武器斩击 | B1 | P_STAGE | stages 4 段无实现 |
| `tq_cuigu` | 淬骨 | Boon | 领域光环 | B4 | P_NOFX | roster 无 fxDesign |
| `tq_hengsao` | 熔骨横扫 | Melee | 武器斩击 | B1 | P_DUR,P_FRAME,P_STAGE | 时长 1.20s≠1.50s；帧数 36≠45；stages 4 段无实现 |
| `tq_tieshui` | 铁水 | Ranged | 投射召唤 | B2 | P_NOFX | roster 无 fxDesign |
| `tq_xiaogu` | 销骨 | Hex | 投射召唤 | B4 | P_NOFX | roster 无 fxDesign |
| `tq_rongku` | 熔窟 | Field | 领域光环 | B4 | P_NOFX | roster 无 fxDesign |
| `tq_liaoyuan` | 燎原 | Field | 领域光环 | B4 | P_STAGE | stages 4 段无实现 |
| `tq_bohuo` | 播火 | Ranged | 投射召唤 | B2 | P_NOFX | roster 无 fxDesign |
| `tq_yanshao` | 延烧 | Field | 拳掌指 | B2 | P_NOFX | roster 无 fxDesign |
| `tq_shaohuang` | 烧荒 | Field | 领域光环 | B4 | P_NOFX | roster 无 fxDesign |
| `tq_yehuo` | 野火 | Field | 领域光环 | B4 | P_NOFX | roster 无 fxDesign |
| `tq_yuanhuo` | 原火 | Field | 拳掌指 | B4 | P_NOFX | roster 无 fxDesign |
| `tq_xinhuo` | 心火燃血 | Boon | 领域光环 | B4 | P_STAGE | stages 4 段无实现 |
| `tq_xinyan` | 心焰 | Melee | 拳掌指 | B1 | P_NOFX | roster 无 fxDesign |
| `tq_xuefei` | 血沸 | Boon | 领域光环 | B4 | P_NOFX | roster 无 fxDesign |
| `tq_pingxin` | 平心 | Boon | 领域光环 | B4 | P_NOFX | roster 无 fxDesign |
| `tq_fennian` | 焚念 | Hex | 投射召唤 | B4 | P_NOFX | roster 无 fxDesign |
| `tq_xinlu` | 心炉 | Field | 领域光环 | B4 | P_NOFX | roster 无 fxDesign |
| `tq_fentian` | 焚天落 | Ranged | 拳掌指 | B1 | P_STAGE | stages 4 段无实现 |
| `tq_huozhao` | 焚天火沼 | Field | 腿脚 | B4 | P_STAGE | stages 4 段无实现 |
| `tq_rizhuo` | 日灼 | Ranged | 投射召唤 | B2 | P_NOFX | roster 无 fxDesign |
| `tq_yunfen` | 云焚 | Field | 领域光环 | B4 | P_NOFX | roster 无 fxDesign |
| `tq_tianfen` | 天焚 | Field | 拳掌指 | B4 | P_NOFX | roster 无 fxDesign |
| `tq_yujin` | 余烬折壳 | Boon | 领域光环 | B4 | P_STAGE | stages 4 段无实现 |
| `tq_maihui` | 埋灰 | Boon | 领域光环 | B4 | P_NOFX | roster 无 fxDesign |
| `tq_bohui` | 拨灰 | Melee | 武器斩击 | B1 | P_NOFX | roster 无 fxDesign |
| `tq_shijin` | 拾烬 | Boon | 领域光环 | B4 | P_NOFX | roster 无 fxDesign |
| `tq_buxi` | 不熄 | Field | 领域光环 | B4 | P_NOFX | roster 无 fxDesign |
| `tq_niepan` | 涅槃归位 | Boon | 领域光环 | B4 | P_STAGE | stages 4 段无实现 |
| `tq_huisheng` | 灰生 | Boon | 领域光环 | B4 | P_NOFX | roster 无 fxDesign |
| `tq_fenshen` | 焚身 | Boon | 领域光环 | B4 | P_NOFX | roster 无 fxDesign |
| `tq_guiwei` | 归位 | Field | 腿脚 | B4 | P_NOFX | roster 无 fxDesign |
| `tq_dengxin_dianzhang` | 灯芯·点掌 | Ranged | 拳掌指 | B2 | - |  |
| `tq_dengxin_pingzhang` | 灯芯·掌灯 | Boon | 拳掌指 | B3 | - |  |
| `tq_changming_yinran` | 长明·引燃 | Ranged | 投射召唤 | B2 | - |  |
| `tq_changming_shouguang` | 长明·守光 | Field | 领域光环 | B3 | - |  |
| `tq_canjin_zhuoyin` | 残烬·灼痕 | Melee | 武器斩击 | B1 | - |  |
| `tq_canjin_buxiao` | 残烬·余印 | Hex | 投射召唤 | B4 | - |  |
| `tq_suishi_jianxing` | 燧石·溅星 | Ranged | 拳掌指 | B2 | - |  |
| `tq_suishi_zuansheng` | 燧石·钻缝 | Ranged | 投射召唤 | B2 | - |  |
| `tq_yinxin_chuandao` | 引薪·传道 | Ranged | 投射召唤 | B2 | - |  |
| `tq_yinxin_lianchuan` | 引薪·连烧 | Field | 领域光环 | B3 | - |  |
| `tq_liaoxin_huolu` | 燎薪·火路 | Ranged | 腿脚 | B1 | - |  |
| `tq_liaoxin_caiwang` | 燎薪·踩旺 | Field | 腿脚 | B3 | - |  |
| `tq_rongdi_tanzhuo` | 熔滴·弹灼 | Ranged | 拳掌指 | B2 | - |  |
| `tq_rongdi_chenjia` | 熔滴·沉甲 | Ranged | 投射召唤 | B4 | - |  |
| `tq_rongdi_ruanjia` | 熔滴·蚀甲 | Hex | 投射召唤 | B2 | - |  |
| `tq_liuhuo_xixian` | 流火·走线 | Ranged | 投射召唤 | B2 | - |  |
| `tq_liuhuo_songjian` | 流火·游缝 | Ranged | 投射召唤 | B2 | - |  |
| `tq_liuhuo_cuirou` | 流火·催软 | Hex | 投射召唤 | B2 | - |  |
| `tq_ronghe_tangkai` | 熔河·淌开 | Ranged | 投射召唤 | B2 | - |  |
| `tq_ronghe_diechang` | 熔河·叠场 | Field | 腿脚 | B3 | - |  |
| `tq_ronghe_xuanwo` | 熔河·陷涡 | Hex | 腿脚 | B3 | - |  |
| `tq_xiaogu_shuanshu` | 销骨熔流·贯束 | Ranged | 投射召唤 | B2 | - |  |
| `tq_xiaogu_guanchuan` | 销骨熔流·穿骨 | Ranged | 投射召唤 | B2 | - |  |
| `tq_xiaogu_cuijia` | 销骨熔流·脆甲 | Hex | 腿脚 | B4 | - |  |
| `tq_yuhuo_yaqi` | 狱火·压气 | Melee | 拳掌指 | B1 | - |  |
| `tq_yuhuo_danduan` | 狱火·挫胆 | Hex | 拳掌指 | B4 | - |  |
| `tq_yuhuo_zhenshe` | 狱火·慑神 | Hex | 投射召唤 | B4 | - |  |
| `tq_jiaxian_huanquan` | 枷焰·火环 | Ranged | 腿脚 | B1 | - |  |
| `tq_jiaxian_shousuo` | 枷焰·收枷 | Field | 领域光环 | B3 | - |  |
| `tq_jiaxian_manbu` | 枷焰·滞步 | Hex | 腿脚 | B2 | - |  |
| `tq_yanlao_humu` | 炎牢·火幕 | Ranged | 投射召唤 | B4 | - |  |
| `tq_yanlao_hewei` | 炎牢·合围 | Field | 领域光环 | B3 | - |  |
| `tq_yanlao_suolian` | 炎牢·锁链 | Hex | 投射召唤 | B2 | - |  |
| `tq_yumen_kailang` | 狱门·开张 | Ranged | 投射召唤 | B4 | - |  |
| `tq_yumen_repu` | 狱门·热扑 | Field | 腿脚 | B3 | - |  |
| `tq_yumen_zhenshe` | 狱门·震骇 | Hex | 投射召唤 | B2 | - |  |
| `tq_yanyu_daoguan` | 炎狱降临·倒扣 | Field | 领域光环 | B3 | - |  |
| `tq_yanyu_zhongyun` | 炎狱降临·三重晕 | Field | 领域光环 | B3 | - |  |
| `tq_yanyu_soulong` | 炎狱降临·锁困 | Hex | 投射召唤 | B2 | - |  |
| `tq_douyan_tanpi` | 豆焰·弹皮 | Ranged | 拳掌指 | B2 | - |  |
| `tq_douyan_zhahen` | 豆焰·沾痕 | Hex | 投射召唤 | B4 | - |  |
| `tq_douyan_chanshen` | 豆焰·缠身 | Hex | 投射召唤 | B2 | - |  |
| `tq_douyan_zheke` | 豆焰·薄壳 | Boon | 领域光环 | B3 | - |  |
| `tq_youyan_raoxing` | 游焰·绕行 | Ranged | 投射召唤 | B2 | - |  |
| `tq_youyan_gundao` | 游焰·轨道 | Ranged | 投射召唤 | B2 | - |  |
| `tq_youyan_chanrao` | 游焰·缠扰 | Hex | 腿脚 | B2 | - |  |
| `tq_youyan_huishen` | 游焰·护身 | Boon | 领域光环 | B3 | - |  |
| `tq_dieyan_lvehuo` | 叠焰·掠火 | Ranged | 拳掌指 | B2 | - |  |
| `tq_dieyan_diehuochi` | 叠焰·叠层火池 | Field | 腿脚 | B3 | - |  |
| `tq_dieyan_jiaozuosuo` | 叠焰·焦足锁 | Hex | 腿脚 | B3 | - |  |
| `tq_dieyan_sandiefenchang` | 叠焰·三叠焚场 | Field | 领域光环 | B3 | - |  |
| `tq_xuanyan_xuanren` | 旋焰·旋刃 | Melee | 武器斩击 | B1 | - |  |
| `tq_xuanyan_woxin` | 旋焰·涡心火 | Ranged | 投射召唤 | B2 | - |  |
| `tq_xuanyan_juanchan` | 旋焰·卷缠 | Hex | 腿脚 | B2 | - |  |
| `tq_xuanyan_zhuanshenbu` | 旋焰·转身步 | Mobility | 投射召唤 | B2 | - |  |
| `tq_chimu_lvemu` | 炽幕·掠幕 | Ranged | 投射召唤 | B2 | - |  |
| `tq_chimu_hengyanmu` | 炽幕·横焰幕 | Field | 领域光环 | B3 | - |  |
| `tq_chimu_fengmenqiang` | 炽幕·封门墙 | Hex | 腿脚 | B3 | - |  |
| `tq_chimu_zhanghuopifeng` | 炽幕·障火披风 | Boon | 领域光环 | B3 | - |  |
| `tq_chiyanguan_zhuoji` | 炽焰冠·灼击 | Melee | 武器斩击 | B1 | - |  |
| `tq_chiyanguan_jiaguan` | 炽焰冠·加冠怒 | Boon | 领域光环 | B3 | - |  |
| `tq_chiyanguan_weiya` | 炽焰冠·威压 | Hex | 投射召唤 | B4 | - |  |
| `tq_chiyanguan_mianguanghu` | 炽焰冠·冕光护 | Boon | 领域光环 | B3 | - |  |
| `tq_huozhong_tanhui` | 火种·弹灰 | Ranged | 拳掌指 | B2 | - |  |
| `tq_huozhong_maihuifuran` | 火种·埋灰复燃 | Field | 领域光环 | B3 | - |  |
| `tq_huozhong_yinrong` | 火种·引绒 | Hex | 投射召唤 | B4 | - |  |
| `tq_huozhong_liaanyidian` | 火种·燎原一点 | Ranged | 投射召唤 | B4 | - |  |
| `tq_randian_baomang` | 燃点·爆芒 | Ranged | 投射召唤 | B2 | - |  |
| `tq_randian_jizhao` | 燃点·即着 | Ranged | 投射召唤 | B4 | - |  |
| `tq_randian_jingzhuo` | 燃点·惊灼 | Hex | 投射召唤 | B4 | - |  |
| `tq_randian_mandianbao` | 燃点·满点爆 | Ranged | 投射召唤 | B4 | - |  |
| `tq_huituran_tuihuo` | 回燃·推火 | Ranged | 拳掌指 | B1 | - |  |
| `tq_huituran_fanshaolu` | 回燃·反烧退路 | Field | 领域光环 | B3 | - |  |
| `tq_huituran_ceishen` | 回燃·侧身回火 | Mobility | 投射召唤 | B4 | - |  |
| `tq_huituran_qianhoujiashao` | 回燃·前后夹烧 | Ranged | 投射召唤 | B2 | - |  |
| `tq_yanlun_fusao` | 焰轮·辐扫 | Melee | 武器斩击 | B1 | - |  |
| `tq_yanlun_nianhuolun` | 焰轮·碾火轮 | Ranged | 拳掌指 | B1 | - |  |
| `tq_yanlun_juanfu` | 焰轮·卷辐 | Hex | 投射召唤 | B2 | - |  |
| `tq_yanlun_qiannian` | 焰轮·千碾 | Field | 领域光环 | B3 | - |  |
| `tq_fenquan_quanmang` | 焚圈·圈芒 | Ranged | 投射召唤 | B2 | - |  |
| `tq_fenquan_heihuquan` | 焚圈·合围火圈 | Field | 腿脚 | B3 | - |  |
| `tq_fenquan_suodi` | 焚圈·缩地 | Hex | 投射召唤 | B3 | - |  |
| `tq_fenquan_quanbifenjin` | 焚圈·圈闭焚尽 | Field | 领域光环 | B3 | - |  |
| `tq_lunyan_lunren` | 轮焰·轮刃 | Melee | 武器斩击 | B1 | - |  |
| `tq_lunyan_huanneizhuan` | 轮焰·环内转 | Field | 领域光环 | B3 | - |  |
| `tq_lunyan_jiao` | 轮焰·绞 | Hex | 腿脚 | B2 | - |  |
| `tq_lunyan_neiwai_tongchi` | 轮焰·内外同炽 | Ranged | 投射召唤 | B2 | - |  |
| `tq_jinran_yujinzhi` | 尽燃·余烬掷 | Ranged | 投射召唤 | B2 | - |  |
| `tq_jinran_ranshenhuozhu` | 尽燃·燃身火柱 | Field | 领域光环 | B3 | - |  |
| `tq_jinran_bailangre` | 尽燃·白热浪 | Hex | 投射召唤 | B4 | - |  |
| `tq_jinran_yunuchenghui` | 尽燃·一怒成灰 | Field | 领域光环 | B3 | - |  |
| `tq_luxing_xingzhao` | 炉星·星照 | Ranged | 投射召唤 | B2 | - |  |
| `tq_luxing_jiafeng` | 炉星·钻缝 | Ranged | 投射召唤 | B4 | - |  |
| `tq_luxing_chanshi` | 炉星·缠滞 | Hex | 腿脚 | B2 | - |  |
| `tq_luxing_canying` | 炉星·残影 | Mobility | 投射召唤 | B2 | - |  |
| `tq_luxing_jinbao` | 炉星·烬爆 | Ranged | 拳掌指 | B1 | - |  |
| `tq_lubi_tuibi` | 炉壁·推壁 | Melee | 拳掌指 | B1 | - |  |
| `tq_lubi_hongbi` | 炉壁·红壁 | Boon | 领域光环 | B3 | - |  |
| `tq_lubi_jialu` | 炉壁·夹路 | Hex | 投射召唤 | B3 | - |  |
| `tq_lubi_linjia` | 炉壁·鳞甲 | Boon | 领域光环 | B3 | - |  |
| `tq_lubi_hewei` | 炉壁·合围 | Field | 领域光环 | B3 | - |  |
| `tq_luhou_xisu` | 炉喉·细吐 | Ranged | 投射召唤 | B2 | - |  |
| `tq_luhou_jianpen` | 炉喉·喷喉 | Ranged | 投射召唤 | B2 | - |  |
| `tq_luhou_xili` | 炉喉·吸力 | Hex | 腿脚 | B2 | - |  |
| `tq_luhou_shanxian` | 炉喉·闪现 | Mobility | 投射召唤 | B2 | - |  |
| `tq_luhou_hongliu` | 炉喉·洪流 | Ranged | 投射召唤 | B2 | - |  |
| `tq_luchao_yuebo` | 炉潮·月波 | Ranged | 拳掌指 | B1 | - |  |
| `tq_luchao_sanyong` | 炉潮·三涌 | Field | 拳掌指 | B2 | - |  |
| `tq_luchao_zhoushui` | 炉潮·滞水 | Hex | 腿脚 | B2 | - |  |
| `tq_luchao_pifeng` | 炉潮·披风 | Boon | 领域光环 | B3 | - |  |
| `tq_luchao_julang` | 炉潮·巨浪 | Field | 领域光环 | B2 | - |  |
| `tq_luxin_xinzhan` | 炉心·心斩 | Melee | 拳掌指 | B1 | - |  |
| `tq_luxin_anlu` | 炉心·安炉 | Boon | 领域光环 | B3 | - |  |
| `tq_luxin_zhendong` | 炉心·震脉 | Hex | 投射召唤 | B2 | - |  |
| `tq_luxin_xuanhuan` | 炉心·旋环 | Boon | 领域光环 | B3 | - |  |
| `tq_luxin_liepan` | 炉心·烈盘 | Field | 领域光环 | B3 | - |  |
| `tq_luming_diming` | 炉鸣·低鸣 | Melee | 拳掌指 | B1 | - |  |
| `tq_luming_zhongming` | 炉鸣·钟鸣 | Hex | 投射召唤 | B4 | - |  |
| `tq_luming_duanli` | 炉鸣·断力 | Hex | 投射召唤 | B4 | - |  |
| `tq_luming_xinmai` | 炉鸣·心脉 | Boon | 拳掌指 | B3 | - |  |
| `tq_luming_zhendi` | 炉鸣·震地 | Field | 领域光环 | B4 | - |  |
| `tq_luqing_cengre` | 炉倾·侧热 | Ranged | 投射召唤 | B2 | - |  |
| `tq_luqing_xiefu` | 炉倾·泻釜 | Field | 领域光环 | B3 | - |  |
| `tq_luqing_suolian` | 炉倾·锁链 | Hex | 投射召唤 | B3 | - |  |
| `tq_luqing_xiebu` | 炉倾·斜步 | Mobility | 投射召唤 | B2 | - |  |
| `tq_luqing_daoguan` | 炉倾·倒灌 | Field | 领域光环 | B3 | - |  |
| `tq_tianlujiangshi_luoguang` | 天炉降世·炉光 | Ranged | 投射召唤 | B2 | - |  |
| `tq_tianlujiangshi_koujie` | 天炉降世·扣界 | Field | 领域光环 | B3 | - |  |
| `tq_tianlujiangshi_fenglu` | 天炉降世·封路 | Hex | 投射召唤 | B3 | - |  |
| `tq_tianlujiangshi_shuangceng` | 天炉降世·双层 | Boon | 领域光环 | B3 | - |  |
| `tq_tianlujiangshi_weiwei` | 天炉降世·为薪 | Field | 领域光环 | B4 | - |  |
| `tq_zaohuo_dianhong` | 灶火·点红 | Ranged | 投射召唤 | B2 | - |  |
| `tq_zaohuo_wennuan` | 灶火·温暖 | Boon | 拳掌指 | B4 | - |  |
| `tq_zhulei_danlei` | 烛泪·弹泪 | Ranged | 投射召唤 | B2 | - |  |
| `tq_zhulei_zhanjiao` | 烛泪·粘着 | Hex | 投射召唤 | B4 | - |  |
| `tq_tanxing_douxing` | 炭星·抖星 | Ranged | 腿脚 | B2 | - |  |
| `tq_tanxing_xinghuo` | 炭星·落火 | Field | 领域光环 | B3 | - |  |
| `tq_huolian_yicuo` | 火镰·相错 | Melee | 拳掌指 | B1 | - |  |
| `tq_huolian_refeng` | 火镰·热锋 | Melee | 武器斩击 | B1 | - |  |
| `tq_songming_juzhao` | 松明·举照 | Ranged | 投射召唤 | B2 | - |  |
| `tq_songming_sanzhao` | 松明·环照 | Field | 拳掌指 | B3 | - |  |
| `tq_zhijin_yanghui` | 纸烬·扬灰 | Ranged | 投射召唤 | B2 | - |  |
| `tq_zhijin_miyan` | 纸烬·迷眼 | Hex | 投射召唤 | B4 | - |  |
| `tq_denghua_jiehua` | 灯花·结花 | Boon | 拳掌指 | B3 | - |  |
| `tq_denghua_tiemei` | 灯花·贴眉 | Boon | 领域光环 | B3 | - |  |
| `tq_nuanlu_tiebi` | 暖炉·贴壁 | Boon | 拳掌指 | B3 | - |  |
| `tq_nuanlu_lubi` | 暖炉·炉壁 | Boon | 领域光环 | B3 | - |  |
| `tq_huozhe_kaiyan` | 火折·开焰 | Ranged | 投射召唤 | B2 | - |  |
| `tq_huozhe_danchui` | 火折·短吹 | Ranged | 投射召唤 | B2 | - |  |
| `tq_xiangtou_anyan` | 香头·暗按 | Hex | 投射召唤 | B4 | - |  |
| `tq_xiangtou_toudong` | 香头·透洞 | Hex | 投射召唤 | B4 | - |  |
| `tq_luzha_sazha` | 炉渣·撒渣 | Hex | 拳掌指 | B2 | - |  |
| `tq_luzha_tuobu` | 炉渣·拖步 | Hex | 腿脚 | B3 | - |  |
| `tq_huorong_tierou` | 火绒·贴肉 | Boon | 拳掌指 | B3 | - |  |
| `tq_huorong_cuixue` | 火绒·催血 | Boon | 领域光环 | B3 | - |  |
| `tq_xinxie_zuanxing` | 薪屑·攥星 | Ranged | 拳掌指 | B1 | - |  |
| `tq_xinxie_zhashen` | 薪屑·扎身 | Melee | 拳掌指 | B1 | - |  |
| `tq_yanmei_heiyan` | 烟煤·黑烟 | Hex | 投射召唤 | B4 | - |  |
| `tq_yanmei_qiangren` | 烟煤·呛人 | Hex | 投射召唤 | B3 | - |  |
| `tq_jiaohen_anxia` | 焦痕·摁痕 | Hex | 投射召唤 | B4 | - |  |
| `tq_jiaohen_jiuchuang` | 焦痕·旧创 | Hex | 投射召唤 | B4 | - |  |
| `tq_xinghuo_cuocuan` | 星火·搓窜 | Ranged | 拳掌指 | B2 | - |  |
| `tq_xinghuo_luoduo` | 星火·落垛 | Field | 领域光环 | B3 | - |  |
| `tq_rehui_yanghui` | 热灰·扬灰 | Ranged | 投射召唤 | B2 | - |  |
| `tq_rehui_mentang` | 热灰·闷烫 | Field | 领域光环 | B3 | - |  |
| `tq_fengla_roula` | 蜂蜡·软蜡 | Boon | 拳掌指 | B3 | - |  |
| `tq_fengla_difeng` | 蜂蜡·避风 | Boon | 领域光环 | B3 | - |  |
| `tq_laju_litu` | 蜡炬·立炬 | Boon | 腿脚 | B3 | - |  |
| `tq_laju_wengxin` | 蜡炬·稳心 | Boon | 领域光环 | B3 | - |  |
| `tq_maitan_yincang` | 埋炭·藏红 | Hex | 投射召唤 | B4 | - |  |
| `tq_maitan_tangjiao` | 埋炭·烫脚 | Field | 腿脚 | B3 | - |  |
| `tq_mentan_mengai` | 闷炭·压盖 | Hex | 投射召唤 | B3 | - |  |
| `tq_mentan_relang` | 闷炭·热浪 | Ranged | 投射召唤 | B2 | - |  |
| `tq_huoyin_tanlian` | 火引·弹捻 | Ranged | 投射召唤 | B2 | - |  |
| `tq_huoyin_sandian` | 火引·散点 | Ranged | 投射召唤 | B2 | - |  |
| `tq_yinzhi_zhifei` | 引纸·纸飞 | Ranged | 投射召唤 | B2 | - |  |
| `tq_yinzhi_lianpian` | 引纸·连片 | Hex | 投射召唤 | B2 | - |  |
| `tq_zaoxin_taohong` | 灶心·掏红 | Melee | 拳掌指 | B1 | - |  |
| `tq_zaoxin_paichu` | 灶心·拍出 | Melee | 拳掌指 | B1 | - |  |
| `tq_zhaotang_tangmen` | 灶膛·膛门 | Ranged | 投射召唤 | B3 | - |  |
| `tq_zhaotang_huoshe` | 灶膛·火舌 | Field | 领域光环 | B3 | - |  |
| `tq_dengyou_di` | 灯油·滴线 | Ranged | 拳掌指 | B2 | - |  |
| `tq_dengyou_huoxian` | 灯油·走线 | Ranged | 投射召唤 | B2 | - |  |
| `tq_youdeng_boyan` | 油灯·拨焰 | Ranged | 投射召唤 | B2 | - |  |
| `tq_youdeng_tianyan` | 油灯·添焰 | Boon | 领域光环 | B3 | - |  |
| `tq_huopen_pen` | 火盆·搁盆 | Field | 领域光环 | B3 | - |  |
| `tq_huopen_wei` | 火盆·围暖 | Field | 领域光环 | B3 | - |  |
| `tq_pentan_sa` | 盆炭·撒炭 | Field | 腿脚 | B3 | - |  |
| `tq_pentan_tan` | 盆炭·踏炭 | Field | 腿脚 | B3 | - |  |
| `tq_fengyan_chong` | 烽烟·起烟 | Hex | 投射召唤 | B4 | - |  |
| `tq_fengyan_shen` | 烽烟·直烟 | Hex | 投射召唤 | B3 | - |  |
| `tq_langyan_juan` | 狼烟·卷地 | Hex | 腿脚 | B3 | - |  |
| `tq_langyan_man` | 狼烟·裹身 | Hex | 投射召唤 | B3 | - |  |
| `tq_yuwen_long` | 余温·拢温 | Boon | 拳掌指 | B4 | - |  |
| `tq_yuwen_anshang` | 余温·按伤 | Boon | 拳掌指 | B4 | - |  |
| `tq_qingyan_song` | 轻烟·送烟 | Hex | 拳掌指 | B2 | - |  |
| `tq_qingyan_xunmian` | 轻烟·熏面 | Hex | 投射召唤 | B4 | - |  |
| `tq_yanmu_pu` | 烟幕·铺幕 | Hex | 投射召唤 | B3 | - |  |
| `tq_yanmu_zhang` | 烟幕·障眼 | Hex | 拳掌指 | B3 | - |  |
| `tq_yanluo_qian` | 烟罗·牵网 | Ranged | 拳掌指 | B1 | - |  |
| `tq_yanluo_shou` | 烟罗·缠网 | Hex | 投射召唤 | B2 | - |  |
| `tq_yinghuo_dian` | 萤火·点萤 | Ranged | 投射召唤 | B2 | - |  |
| `tq_yinghuo_zuanxi` | 萤火·钻隙 | Ranged | 拳掌指 | B1 | - |  |
| `tq_huoying_san` | 火萤·撒群 | Ranged | 拳掌指 | B1 | - |  |
| `tq_huoying_rao` | 火萤·围旋 | Summon | 拳掌指 | B2 | - |  |
| `tq_huoyu_luo` | 火雨·落雨 | Field | 领域光环 | B3 | - |  |
| `tq_huoyu_pang` | 火雨·滂落 | Field | 领域光环 | B3 | - |  |
| `tq_tanhuo_an` | 炭火·按烙 | Melee | 武器斩击 | B1 | - |  |
| `tq_tanhuo_lao` | 炭火·焦印 | Hex | 拳掌指 | B4 | - |  |
| `tq_tanhong_ba` | 炭红·摆圈 | Field | 腿脚 | B3 | - |  |
| `tq_tanhong_huan` | 炭红·环烤 | Field | 腿脚 | B3 | - |  |
| `tq_tanbao_cai` | 炭爆·踩裂 | Ranged | 腿脚 | P0 | - |  |
| `tq_tanbao_shen` | 炭爆·碎喷 | Field | 领域光环 | B4 | - |  |
| `tq_fuzhi_fei` | 符纸·飞符 | Ranged | 投射召唤 | B2 | - |  |
| `tq_fuzhi_ran` | 符纸·自燃 | Ranged | 投射召唤 | B2 | - |  |
| `tq_ranfu_zhui` | 燃符·追迹 | Ranged | 腿脚 | B1 | - |  |
| `tq_ranfu_tie` | 燃符·贴襟 | Hex | 投射召唤 | B4 | - |  |
| `tq_fuyan_tui` | 符焰·推轮 | Ranged | 拳掌指 | B1 | - |  |
| `tq_fuyan_bo` | 符焰·圆推 | Field | 拳掌指 | B2 | - |  |
| `tq_canyan_pu` | 残焰·扑出 | Ranged | 拳掌指 | B1 | - |  |
| `tq_canyan_cu` | 残焰·余扑 | Ranged | 投射召唤 | B4 | - |  |
| `tq_huoyi_mo` | 火衣·浮膜 | Boon | 领域光环 | B4 | - |  |
| `tq_huoyi_pi` | 火衣·贴身 | Boon | 领域光环 | B3 | - |  |
| `tq_huoyi_liao` | 火衣·撩边 | Hex | 投射召唤 | B4 | - |  |
| `tq_zhiyan_zhi` | 织焰·走线 | Boon | 领域光环 | B3 | - |  |
| `tq_zhiyan_cheng` | 织焰·成幅 | Boon | 领域光环 | B3 | - |  |
| `tq_zhiyan_jin` | 织焰·织韧 | Hex | 投射召唤 | B2 | - |  |
| `tq_piyan_tiaopao` | 披炎·挑袍 | Melee | 拳掌指 | B1 | - |  |
| `tq_piyan_zhaopao` | 披炎·着袍 | Boon | 领域光环 | B3 | - |  |
| `tq_piyan_liaojin` | 披炎·燎近 | Hex | 投射召唤 | B4 | - |  |
| `tq_huohuanyi_saojin` | 火浣衣·扫襟 | Melee | 武器斩击 | B1 | - |  |
| `tq_huohuanyi_guoshen` | 火浣衣·裹身 | Boon | 拳掌指 | B3 | - |  |
| `tq_huohuanyi_zhuojin` | 火浣衣·灼襟 | Hex | 投射召唤 | B4 | - |  |
| `tq_duanhuo_tiezhang` | 锻火·贴掌 | Melee | 拳掌指 | B1 | - |  |
| `tq_duanhuo_guanxian` | 锻火·贯线 | Ranged | 拳掌指 | B1 | - |  |
| `tq_duanhuo_shijia` | 锻火·蚀甲 | Hex | 投射召唤 | B4 | - |  |
| `tq_cuihuo_zhuangqi` | 淬火·撞汽 | Melee | 拳掌指 | B1 | - |  |
| `tq_cuihuo_bengxing` | 淬火·迸星 | Ranged | 投射召唤 | B4 | - |  |
| `tq_cuihuo_maimu` | 淬火·迷雾 | Hex | 腿脚 | B3 | - |  |
| `tq_cuiyan_pafeng` | 淬焰·爬缝 | Ranged | 投射召唤 | B2 | - |  |
| `tq_cuiyan_chanyou` | 淬焰·缠游 | Ranged | 投射召唤 | B2 | - |  |
| `tq_cuiyan_cuijia` | 淬焰·脆甲 | Hex | 投射召唤 | B4 | - |  |
| `tq_zhutieyan_menchui` | 铸铁焰·闷锤 | Melee | 拳掌指 | B1 | - |  |
| `tq_zhutieyan_guanliu` | 铸铁焰·贯流 | Ranged | 拳掌指 | B1 | - |  |
| `tq_zhutieyan_dingshen` | 铸铁焰·钉身 | Hex | 腿脚 | B3 | - |  |
| `tq_ranfu_cengliao` | 燃肤·蹭燎 | Melee | 武器斩击 | B1 | - |  |
| `tq_ranfu_shenyou` | 燃肤·渗油 | Ranged | 投射召唤 | B4 | - |  |
| `tq_ranfu_liujiao` | 燃肤·留焦 | Hex | 投射召唤 | B4 | - |  |
| `tq_rangu_bizhi` | 燃骨·逼指 | Melee | 拳掌指 | B1 | - |  |
| `tq_rangu_zuanfeng` | 燃骨·钻缝 | Ranged | 腿脚 | B1 | - |  |
| `tq_rangu_suanruan` | 燃骨·酸软 | Hex | 拳掌指 | B4 | - |  |
| `tq_ranqu_juanfeng` | 燃躯·卷风 | Ranged | 投射召唤 | B2 | - |  |
| `tq_ranqu_tatu` | 燃躯·踏土 | Field | 腿脚 | B3 | - |  |
| `tq_ranqu_bitui` | 燃躯·逼退 | Hex | 腿脚 | B2 | - |  |
| `tq_huoshe_cuanyao` | 火蛇·蹿咬 | Ranged | 投射召唤 | B2 | - |  |
| `tq_huoshe_youwen` | 火蛇·游纹 | Ranged | 拳掌指 | B1 | - |  |
| `tq_huoshe_chanban` | 火蛇·缠绊 | Hex | 腿脚 | B2 | - |  |
| `tq_chilian_shuaibian` | 赤练·甩鞭 | Ranged | 拳掌指 | B1 | - |  |
| `tq_chilian_raochuan` | 赤练·绕缠 | Ranged | 拳掌指 | B1 | - |  |
| `tq_chilian_lezhi` | 赤练·勒滞 | Hex | 投射召唤 | B4 | - |  |
| `tq_yanmang_puzhuang` | 炎蟒·扑撞 | Ranged | 腿脚 | B1 | - |  |
| `tq_yanmang_juanshen` | 炎蟒·卷身 | Ranged | 拳掌指 | B1 | - |  |
| `tq_yanmang_yazheng` | 炎蟒·压挣 | Hex | 腿脚 | B3 | - |  |
| `tq_chimang_zhinian` | 炽蟒·直碾 | Ranged | 投射召唤 | B2 | - |  |
| `tq_chimang_zhalie` | 炽蟒·炸裂 | Field | 领域光环 | B2 | - |  |
| `tq_chimang_xianfan` | 炽蟒·掀翻 | Hex | 腿脚 | B3 | - |  |
| `tq_mangtun_zhangkou` | 蟒吞·张口 | Ranged | 投射召唤 | B2 | - |  |
| `tq_mangtun_fulong` | 蟒吞·腹笼 | Field | 领域光环 | B3 | - |  |
| `tq_mangtun_kunsuo` | 蟒吞·困锁 | Hex | 腿脚 | B3 | - |  |
| `tq_yanshao_dunxiao` | 焰啸·顿啸 | Ranged | 拳掌指 | B1 | - |  |
| `tq_yanshao_huanxiao` | 焰啸·环啸 | Hex | 腿脚 | B2 | - |  |
| `tq_yanshao_chanjiao` | 焰啸·缠脚 | Hex | 腿脚 | B2 | - |  |
| `tq_yanxiao_cuixiao` | 炎啸·催啸 | Ranged | 拳掌指 | B1 | - |  |
| `tq_yanxiao_huanbo` | 炎啸·还波 | Ranged | 投射召唤 | B2 | - |  |
| `tq_yanxiao_duanchuan` | 炎啸·断喘 | Hex | 腿脚 | B2 | - |  |
| `tq_xiaotianyan_xiaoyu` | 啸天炎·啸雨 | Ranged | 投射召唤 | B3 | - |  |
| `tq_xiaotianyan_xuanchang` | 啸天炎·旋场 | Field | 领域光环 | B3 | - |  |
| `tq_xiaotianyan_zhangbi` | 啸天炎·障壁 | Hex | 投射召唤 | B3 | - |  |
| `tq_lieyang_rizhu` | 烈阳·直射 | Ranged | 腿脚 | B1 | - |  |
| `tq_lieyang_ripan` | 烈阳·日盘 | Field | 领域光环 | B3 | - |  |
| `tq_lieyang_guangya` | 烈阳·光压 | Hex | 投射召唤 | B3 | - |  |
| `tq_chuyu_zhanyu` | 雏羽·沾羽 | Ranged | 拳掌指 | B2 | - |  |
| `tq_chuyu_rongguang` | 雏羽·绒光 | Boon | 拳掌指 | B3 | - |  |
| `tq_chuyu_qibu` | 雏羽·轻步 | Mobility | 投射召唤 | B2 | - |  |
| `tq_chuyu_nuanzhao` | 雏羽·暖罩 | Boon | 领域光环 | B3 | - |  |
| `tq_zhenyu_fengshan` | 振羽·风扇 | Ranged | 拳掌指 | B1 | - |  |
| `tq_zhenyu_shuangzhen` | 振羽·双振 | Boon | 拳掌指 | B2 | - |  |
| `tq_zhenyu_xiebux` | 振羽·斜步 | Mobility | 投射召唤 | B2 | - |  |
| `tq_zhenyu_huanzhang` | 振羽·环障 | Boon | 领域光环 | B3 | - |  |
| `tq_chiyu_chizhan` | 赤羽·赤斩 | Melee | 武器斩击 | B1 | - |  |
| `tq_chiyu_tiebei` | 赤羽·贴背 | Boon | 领域光环 | B3 | - |  |
| `tq_chiyu_yubian` | 赤羽·羽鞭 | Hex | 投射召唤 | B2 | - |  |
| `tq_chiyu_linpi` | 赤羽·鳞披 | Boon | 拳掌指 | B3 | - |  |
| `tq_yanchi_chilve` | 焰翅·翅掠 | Melee | 武器斩击 | B1 | - |  |
| `tq_yanchi_reyue` | 焰翅·掠跃 | Mobility | 投射召唤 | B4 | - |  |
| `tq_yanchi_zhexian` | 焰翅·折线 | Mobility | 投射召唤 | B2 | - |  |
| `tq_yanchi_yiguang` | 焰翅·翼光 | Boon | 领域光环 | B3 | - |  |
| `tq_fengming_dianming` | 凤鸣·点鸣 | Ranged | 拳掌指 | B1 | - |  |
| `tq_fengming_huansheng` | 凤鸣·环声 | Hex | 投射召唤 | B4 | - |  |
| `tq_fengming_xianchan` | 凤鸣·弦缠 | Hex | 投射召唤 | B2 | - |  |
| `tq_fengming_xinmai` | 凤鸣·心脉 | Boon | 拳掌指 | B3 | - |  |
| `tq_huofenglin_yilve` | 火凤临·翼掠 | Ranged | 投射召唤 | B2 | - |  |
| `tq_huofenglin_fengyi` | 火凤临·凤翼 | Field | 领域光环 | B4 | - |  |
| `tq_huofenglin_fengzhu` | 火凤临·封柱 | Hex | 投射召唤 | B3 | - |  |
| `tq_huofenglin_fengfu` | 火凤临·凤俯 | Field | 领域光环 | B3 | - |  |
| `tq_tianchi_riyan` | 天炽·日焰 | Ranged | 腿脚 | B1 | - |  |
| `tq_tianchi_chonghuan` | 天炽·重环 | Field | 领域光环 | B3 | - |  |
| `tq_tianchi_rewo` | 天炽·热涡 | Hex | 腿脚 | B3 | - |  |
| `tq_tianchi_dingbai` | 天炽·顶白 | Field | 领域光环 | B3 | - |  |
| `tq_longlin_linchong` | 龙鳞·鳞撞 | Melee | 武器斩击 | B1 | - |  |
| `tq_longlin_linpu` | 龙鳞·鳞铺 | Boon | 领域光环 | B3 | - |  |
| `tq_longlin_chanbi` | 龙鳞·缠臂 | Hex | 投射召唤 | B2 | - |  |
| `tq_longlin_shuangke` | 龙鳞·双壳 | Boon | 领域光环 | B3 | - |  |
| `tq_longxi_chuxi` | 龙息·初息 | Ranged | 投射召唤 | B2 | - |  |
| `tq_longxi_xixi` | 龙息·息雾 | Field | 领域光环 | B3 | - |  |
| `tq_longxi_rezhang` | 龙息·热障 | Hex | 腿脚 | B3 | - |  |
| `tq_longxi_linwen` | 龙息·鳞纹 | Boon | 领域光环 | B3 | - |  |
| `tq_longyin_zhenxiong` | 龙吟·震胸 | Ranged | 腿脚 | B1 | - |  |
| `tq_longyin_huanyin` | 龙吟·环吟 | Hex | 投射召唤 | B2 | - |  |
| `tq_longyin_zhenzu` | 龙吟·镇足 | Hex | 腿脚 | B3 | - |  |
| `tq_longyin_linhu` | 龙吟·鳞护 | Boon | 领域光环 | B3 | - |  |
| `tq_longnu_weisao` | 龙怒·尾扫 | Melee | 武器斩击 | B1 | - |  |
| `tq_longnu_dilie` | 龙怒·地裂 | Melee | 腿脚 | B1 | - |  |
| `tq_longnu_fengfeng` | 龙怒·封锋 | Hex | 投射召唤 | B3 | - |  |
| `tq_longnu_guanjuan` | 龙怒·贯卷 | Ranged | 投射召唤 | B3 | - |  |
| `tq_yanlongjiang_zhuiying` | 炎龙降·坠影 | Ranged | 投射召唤 | B2 | - |  |
| `tq_yanlongjiang_tianzhu` | 炎龙降·天柱 | Field | 领域光环 | B3 | - |  |
| `tq_yanlongjiang_suoqiong` | 炎龙降·锁穹 | Hex | 投射召唤 | B3 | - |  |
| `tq_yanlongjiang_longkou` | 炎龙降·龙口 | Summon | 投射召唤 | P0 | P_PAL,P_SHARED | 无专属色板（纯借共享素材）；借共享帧书 longkou_flight,longkou_blast |
| `tq_jiehui_piaohui` | 劫灰·飘灰 | Field | 领域光环 | B3 | - |  |
| `tq_jiehui_diechang` | 劫灰·叠场 | Field | 领域光环 | B3 | - |  |
| `tq_jiehui_longding` | 劫灰·笼顶 | Hex | 投射召唤 | B3 | - |  |
| `tq_jiehui_huahui` | 劫灰·化灰 | Mobility | 腿脚 | B4 | - |  |
| `tq_jiehui_liewang` | 劫灰·裂网 | Field | 领域光环 | B4 | - |  |
| `tq_jieyan_shiyan` | 劫焰·矢焰 | Ranged | 投射召唤 | B2 | - |  |
| `tq_jieyan_huohuo` | 劫焰·环火 | Field | 领域光环 | B3 | - |  |
| `tq_jieyan_chanshi` | 劫焰·缠时 | Hex | 投射召唤 | B2 | - |  |
| `tq_jieyan_pifeng` | 劫焰·披风 | Boon | 领域光环 | B3 | - |  |
| `tq_jieyan_baipan` | 劫焰·白盘 | Field | 领域光环 | B3 | - |  |
| `tq_jieyanlinshi_xishu` | 劫炎临世·细束 | Ranged | 投射召唤 | B2 | - |  |
| `tq_jieyanlinshi_sanhuan` | 劫炎临世·三环 | Field | 拳掌指 | B3 | - |  |
| `tq_jieyanlinshi_chendian` | 劫炎临世·沉点 | Hex | 投射召唤 | B3 | - |  |
| `tq_jieyanlinshi_baqi` | 劫炎临世·拔起 | Mobility | 投射召唤 | B4 | - |  |
| `tq_jieyanlinshi_tianlu` | 劫炎临世·天炉 | Field | 领域光环 | B3 | - |  |
| `tq_yanpei_danpei` | 焰胚·弹胚 | Ranged | 投射召唤 | B2 | - |  |
| `tq_yanpei_jujin` | 焰胚·聚烬 | Boon | 领域光环 | B4 | - |  |
| `tq_yanpei_chanpei` | 焰胚·缠胚 | Hex | 投射召唤 | B2 | - |  |
| `tq_yanpei_paozhao` | 焰胚·泡罩 | Boon | 领域光环 | B3 | - |  |
| `tq_yanpei_kongbao` | 焰胚·空爆 | Melee | 武器斩击 | B1 | - |  |
| `tq_chuyan_kuaishi` | 初炎·快矢 | Ranged | 拳掌指 | P0 | - |  |
| `tq_chuyan_huochi` | 初炎·火池 | Field | 领域光环 | B3 | - |  |
| `tq_chuyan_suohe` | 初炎·锁核 | Hex | 投射召唤 | B4 | - |  |
| `tq_chuyan_xuanzhang` | 初炎·旋障 | Boon | 领域光环 | B3 | - |  |
| `tq_chuyan_jinguang` | 初炎·金冠 | Ranged | 拳掌指 | B1 | - |  |
| `tq_liaoyu_bowen` | 燎宇·波纹 | Ranged | 投射召唤 | B2 | - |  |
| `tq_liaoyu_penkou` | 燎宇·喷口 | Field | 领域光环 | B3 | - |  |
| `tq_liaoyu_huoqiang` | 燎宇·火墙 | Hex | 投射召唤 | B3 | - |  |
| `tq_liaoyu_gaoyue` | 燎宇·高跃 | Mobility | 腿脚 | B4 | - |  |
| `tq_liaoyu_yuwa` | 燎宇·雨瓦 | Field | 腿脚 | B3 | - |  |
| `tq_yanhe_yueya` | 焰河·月牙 | Ranged | 拳掌指 | B1 | - |  |
| `tq_yanhe_gunlun` | 焰河·滚轮 | Field | 领域光环 | B3 | - |  |
| `tq_yanhe_chanmai` | 焰河·缠脉 | Hex | 投射召唤 | B2 | - |  |
| `tq_yanhe_nuansheng` | 焰河·暖生 | Boon | 领域光环 | B4 | - |  |
| `tq_yanhe_langyong` | 焰河·浪涌 | Field | 领域光环 | B2 | - |  |
| `tq_yanlun_tuilun` | 炎轮·推轮 | Ranged | 拳掌指 | B1 | - |  |
| `tq_yanlun_huanzhuan` | 炎轮·环转 | Field | 领域光环 | B3 | - |  |
| `tq_yanlun_suolun` | 炎轮·锁轮 | Hex | 投射召唤 | B3 | - |  |
| `tq_yanlun_hulun` | 炎轮·护轮 | Boon | 领域光环 | B3 | - |  |
| `tq_yanlun_huori` | 炎轮·火日 | Field | 领域光环 | B3 | - |  |
| `tq_fenjie_dianhuo` | 焚界·点火 | Ranged | 投射召唤 | B2 | - |  |
| `tq_fenjie_huojie` | 焚界·火界 | Field | 领域光环 | B3 | - |  |
| `tq_fenjie_fengjie` | 焚界·封界 | Hex | 投射召唤 | B3 | - |  |
| `tq_fenjie_yijie` | 焚界·移界 | Mobility | 投射召唤 | B2 | - |  |
| `tq_fenjie_shaojie` | 焚界·烧界 | Ranged | 投射召唤 | B3 | - |  |
| `tq_yanhuang_yuhuo` | 炎皇·御火 | Boon | 领域光环 | B3 | - |  |
| `tq_yanhuang_huangqi` | 炎皇·皇气 | Boon | 领域光环 | B3 | - |  |
| `tq_yanhuang_yahuo` | 炎皇·压火 | Hex | 投射召唤 | B4 | - |  |
| `tq_yanhuang_diping` | 炎皇·帝屏 | Boon | 领域光环 | B3 | - |  |
| `tq_yanhuang_wanfu` | 炎皇·万火俯首 | Field | 领域光环 | B3 | - |  |
| `tq_wanyan_sanxing` | 万炎·散星 | Ranged | 投射召唤 | B2 | - |  |
| `tq_wanyan_guiyu` | 万炎·归雨 | Field | 领域光环 | B3 | - |  |
| `tq_wanyan_chanxing` | 万炎·缠星 | Hex | 投射召唤 | B2 | - |  |
| `tq_wanyan_huanwei` | 万炎·换位 | Mobility | 投射召唤 | B2 | - |  |
| `tq_wanyan_guizong` | 万炎·归宗 | Ranged | 投射召唤 | B3 | - |  |
| `tq_zhongyan_yubai` | 终炎·余白 | Ranged | 投射召唤 | B2 | - |  |
| `tq_zhongyan_jinlu` | 终炎·尽路 | Field | 领域光环 | B3 | - |  |
| `tq_zhongyan_fengbu` | 终炎·封步 | Hex | 投射召唤 | B3 | - |  |
| `tq_zhongyan_yuke` | 终炎·余壳 | Boon | 领域光环 | B3 | - |  |
| `tq_zhongyan_huojin` | 终炎·火尽 | Field | 领域光环 | B3 | - |  |
| `tq_fenshi_yuhuo` | 焚世·余火 | Ranged | 投射召唤 | B2 | - |  |
| `tq_fenshi_jiaotu` | 焚世·劫余焦土 | Field | 腿脚 | B3 | - |  |
| `tq_fenshi_jinlong` | 焚世·烬笼 | Hex | 投射召唤 | B3 | - |  |
| `tq_fenshi_canwen` | 焚世·残温护世 | Boon | 领域光环 | B3 | - |  |
| `tq_fenshi_guijin` | 焚世·一世归烬 | Ranged | 投射召唤 | B4 | - |  |
