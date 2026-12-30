# 验证记录

## 2026-12-30 · Unity 版《答案之书》首版

### 环境

- Unity **6000.3.31f1**（macOS，已登录 `hakuless@gmail.com` / Unity Personal 许可证）
- PICO XR SDK 6.3.2 + PICO SpatialAdapter 6.3.0
- Android Build Support / OpenJDK 17 / NDK r27c / CMake 3.22.1 / Vulkan / IL2CPP / ARM64
- 设备：PICO Swan（B3110），`10.69.42.43:37100`

### 构建验证

- `AnswerBook.Editor.BuildTools.BuildGame`：**成功**
- 场景构建：`AB_SCENE built path=Assets/Scenes/Game.unity`
- SpatialAdapter 导出：`Exporting scene Assets/Scenes/Game.unity ... Game.unity.glb`、`Export finished. Re-exported 19 assets.`
- APK：`Builds/answerbook.apk`，约 **68 MB**
- 签名包名：`com.hakuless.answerbook`，版本 1.0.0

### 编辑器视觉预览

- 使用 `BuildSceneAndPreviews` 渲染 1280×720 预览
- 合书态：`docs/images/preview_closed.png`
- 展开态：`docs/images/preview_open.png`
- 确认内容：星空魔法书封面、金色边框、魔法阵双层光环、环绕水晶、提示牌、双页排版与中文答案页

### 真机自动化验证

启动命令：

```bash
adb -s 10.69.42.43:37100 shell am start \
  -n com.hakuless.answerbook/com.unity3d.player.SpatialAdapterPlayerActivity \
  --ez autodemo true
```

运行日志摘要：

```
AB_SCENE refs book=True cover=True open=True right=True hint=True key=True orbs=8
AB_AUDIO ready clips=4
AB_INPUT enhanced_touch_enabled
AB_SAVE load last=45 count=1 historyLen=2
AB_BOOT unity=6000.3.31f1 gfx=Vulkan autoDemo=True
AB_PERF fps=55.3 frames=111 state=Closed t=1.6
AB_STATE opening id=22 coverTex=True
AB_REVEAL id=22 count=2 history=22,45
AB_STATE open id=22 count=2
AB_PERF fps=72.0 frames=256 state=Open t=3.6
AB_STATE flipping from=22 to=45
AB_REVEAL id=45 count=3 history=45,22,45
AB_STATE open id=45 count=3
AB_PERF fps=72.0 frames=401 state=Open t=5.6
AB_STATE flipping from=45 to=8
AB_REVEAL id=8 count=4 history=8,45,22,45
AB_STATE flipping from=8 to=13
AB_REVEAL id=13 count=5 history=13,8,45,22,45
```

验证结果：

| 项目 | 结果 |
|---|---|
| 启动 / 场景引用解析 | 通过，无异常 |
| SpatialCamera.OpenWindow | 通过（无 NullReference） |
| 应用帧率 | 稳定 **72 FPS**（启动首秒 55 FPS） |
| 翻开 → 揭晓 | 通过 |
| 翻页 → 再揭晓 | 通过（修复 `_revealed` 未重置） |
| 连续自动演示 | 通过（2.0 / 4.6 / 8.2 / 11.8 / 15.4s） |
| 本地存档 | 通过，重启后 `last=45 count=1` 保留并累计到 5 |
| 崩溃 / 异常 | 无 |

### 已知限制 / 待真人验收

1. **FOV 视觉截图待补**：头显当前放在桌面，系统持续提示“距离障碍物过近”，虚拟内容被隐藏，无法作为视觉验收证据；需在空旷环境或佩戴状态下采集。
2. **真实手势**：设备侧已验证 SpatialInput 支持初始化成功、自动触发状态机；轻点 / 捏合仍建议佩戴实测一次。
3. **动态贴图显示**：运行时日志已确认 `coverTex=True` 且材质贴图切换执行；最终 Spatial Engine 画面需 FOV 补证。
4. **音频听感**：4 个运行时合成音效已加载并触发；听感需佩戴确认。
5. **VibeLab 提交**：Unity 转换指南要求的 Android Gradle 工程 + IL2CPP 预编译导出，将在 GUI 验收后补充。

### 修复记录

- 修复 Standalone 脚本宏 `ENABLE_PICO_XR_SDK + PICO_MS_SDK` 冲突导致的 CS0122。
- 补齐 `libPxrPlatform.so`，解决 `DllNotFoundException: PxrPlatform`。
- 内嵌 `com.plattar.unitygltf` 与 `com.unity.formats.usd` 依赖，修复 Exporter 不编译与 `SpatialCamera.OpenWindow` 空引用。
- 关闭 `m_exportShaderGraphs`，满足 SpatialAdapter 导出前置条件。
- 修复 `BeginFlip()` 未重置 `_revealed` 导致第二次翻页不触发揭晓/存档的问题。
- 调整封面与灯光方案，解决封面过曝/遮挡问题。

## 2026-12-30 · 第一轮优化（题库扩充 + 视觉 / 交互打磨）

### 变更

- 答案库 79 → 100 条（新增 21 条原创答案），`AnswerBookGame.AnswerCount = 100`，`tools/gen_art.py` 重新烘焙 100 张答案页、`answers.json` 与页码
- 抽题去重：`PickNextId()` 读取本地 `ab_history`，自动避开最近 20 条历史答案（跨会话生效）
- 封面提亮：`cover.jpg` 渐变由 (22,10,48)→(58,22,86) 提升至 (32,15,66)→(78,32,116)
- 提示牌文案统一：展开态提示改为“轻点 或 捏合 · 再问一次”
- 环绕水晶轨道半径 0.62 → 0.74，减少对展开页文字的遮挡
- 编辑器预览补充粒子模拟与展开态提示贴图；移除调试方法 `RenderIsolationTests()`

### 真机自动化验证（`Builds/answerbook.apk`，约 74.4 MB）

```
AB_SAVE load last=43 count=6 historyLen=16
AB_STATE opening id=3 coverTex=True
AB_REVEAL id=3 count=7 history=3,43,13,8,45,22,45
AB_STATE flipping from=3 to=53
AB_REVEAL id=53 count=8 ...
AB_STATE flipping from=53 to=96
AB_REVEAL id=96 count=9 ...
AB_STATE flipping from=96 to=9
AB_REVEAL id=9 count=10 ...
AB_STATE flipping from=9 to=34
AB_REVEAL id=34 count=11 ...
```

| 项目 | 结果 |
|---|---|
| 构建 / 安装 | 通过，APK 约 74.4 MB，`AB_BUILD result=Succeeded errors=0` |
| 启动 / 引用解析 | 通过，无异常 |
| 100 题库加载 | 通过，抽到 `id=96`（新页面）正常显示 |
| 抽题去重 | 通过，5 次揭晓 `3/53/96/9/34` 与历史 `3,43,13,8,45,22,45` 无重复 |
| 帧率 | 稳定 **72 FPS** |
| 存档累计 | 通过，`count` 6 → 11，`history` 递增并截断 20 条 |
| 崩溃 / 异常 | 无（无 NullReference / FATAL / PxrPlatform 错误） |
| FOV 视觉验收 | 仍待补采：头显在桌面，系统提示“距离障碍物过近”并隐藏虚拟内容；本轮视觉效果以同进程编辑器预览（`docs/images`）为准 |
