# 离线预览 vs 实机管线逐像素对照（v1.5.28）

同一 `t`、同一世界取景（640×480，1 格 = 32px）、同一 `dark` 底图；
两侧共用 `PxStageClock` / `PxRenderPipeline` / `PxPlacement` / `PxWorldComposer`。

- **yanlong_longkou** — `px-tech-yanlongjiang_longkou`，t=2.50s，参数 `--aim-tiles 5.5 --mirror --anchor self`：不同像素 **0**，最大通道差 **0**；并排图 `yanlong_longkou_compare.png`
- **liuwen_field** — `px-tech-liuwen`，t=2.50s，参数 `--fit-radius 5.0 --anchor self`：不同像素 **0**，最大通道差 **0**；并排图 `liuwen_field_compare.png`
- **bohui_tech** — `px-tech-bohui`，t=0.50s，参数 `--anchor target`：不同像素 **0**，最大通道差 **0**；并排图 `bohui_tech_compare.png`

差异说明：两侧走同一条管线（同一时钟细分、同一 EdgeFade=8、同一两层合成公式、同一 pivot/缩放/镜像），
因此预期逐像素一致（diff=0）；若不为 0 即说明预览与实机分叉，需回查共用方法。
