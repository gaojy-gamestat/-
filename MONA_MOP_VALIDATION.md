# Mona 拖地动画接入验证

基线：先从 GitHub main 拉取到 `5cbb689`（含 4 个新提交），再增加本次动画资产。

- 引擎：2022.3.62f3c1；在当前项目实际编译和加载通过。
- 12 张 1024×1024 RGBA；每帧 125ms，循环 1.5 秒。
- 12 张 PNG 的 SHA256 与指定桌面修订成品一致。
- 37 次时序采样通过，覆盖每帧开始/中间/结束及循环边界。
- Sprite 支点、PPU、透明导入、循环片段、Controller 和 Prefab 引用通过。
- 未添加位移曲线或 Root Motion。

资源入口：`Assets/MonaMop/MonaMop.prefab`，状态 `MopLeft`。
可编辑分层稿：`ArtSources/MonaMop/MonaMop.ora`。

本次为动画资产交付，尚未将拖地行为安排到第一关巡逻或联网行为中。
正式场景、Duke 行为和现有 Mona 行走资产不因本次交付改变。

复查入口：`MonaMopValidation.Run` 或菜单 Tools > Mona > Validate Mop Animation。
