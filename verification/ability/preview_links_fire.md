# 火系技巧演出预览 · 在线地址

- 火系 8 条技巧（4 实兵 + 4 新设计）：https://rcnfjxv1x181.doubao.link/app/app_17kwv3yw05b
  - 本地同件：`verification/ability/preview_fire_techniques.html`（单文件自包含，3.05 MiB，离线可开）
  - 发布：lark-cli apps +deploy，返回 ok=true，status=finished
  - 合成口径：渲染器 `--bg none` 真实帧 → 最近邻缩放 → HSL 色相旋转 → 乘 alpha → screen 加色叠加；20fps；单层播完即消失，不钳末帧
