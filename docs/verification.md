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

## 2026-12-31 · 第二轮优化（星灵女巫 + 舞台放大 + 性能）

### 变更

- 新增**星灵女巫**形象：`gen_art.py` 程序化生成 `witch_main.png` / `witch_aura.png`（900×1300），以及 `orb_glow.png`、`spell_beam.png`、`shockwave.png`；场景新增 `WitchRoot`（光环、女巫、法杖光球 Quad + 3D 发光球）、`SpellBeam`、`Shockwave`
- 女巫动画：呼吸漂浮 + 轻微摇摆；翻开/揭晓触发 `_cast`，法杖光球胀大高亮、咒语光束指向答案页、冲击波光环扩散、法杖处爆发粒子
- 舞台整体放大 1.2× 并居中（`AnswerBookWorld` scale 1.2 / x -0.225）；SpatialCamera `Dimensions` 由 1 提升到 1.6m
- 性能：答案页 LRU 缓存（最多 6 张）+ Open 态预加载下一张 + 淘汰时 `Resources.UnloadAsset`；关闭资源贴图 mipmap，PNG 开启 `alphaIsTransparency`；`AB_PERF` 增加 `memMb`
- 预览：相机后移适配新舞台，展开态预览展示法杖光束

### 构建与真机验证

构建：`AB_BUILD result=Succeeded errors=0`，APK 约 73.6 MB，`Export finished. Re-exported 25 assets.`，`AB_SCENE spatial dimensions=1.6`。

真机日志（autodemo）：

```
AB_SCENE refs book=True cover=True open=True right=True hint=True key=True orbs=8 witch=True beam=True shock=True
AB_PRELOAD next=2 cache=1 memMb=83
AB_STATE opening id=58 coverTex=True
AB_REVEAL id=58 count=12 history=58,34,9,96,53,3,43,13,8,45,22,45
AB_STATE open id=58 count=12
AB_PRELOAD next=2 cache=2 memMb=85
AB_STATE flipping from=58 to=2
AB_REVEAL id=2 count=13 ...
AB_PRELOAD next=46 cache=3 memMb=85
...
AB_PRELOAD next=95 cache=6 memMb=86
AB_PERF fps=72.0 frames=1263 state=Open t=17.6 memMb=85
```

| 项目 | 结果 |
|---|---|
| 构建 / 安装 | 通过，`AB_BUILD result=Succeeded errors=0`，APK 约 73.6 MB |
| 场景引用 | 通过，`witch=True beam=True shock=True`，无缺引用 |
| 贴图缓存 / 预加载 | 通过，`cache` 1→6 递增，`memMb` 稳定 83→86（无持续上涨） |
| 抽题去重 | 通过，`58/2/46/47/14` 与历史无重复 |
| 帧率 | 稳定 **72 FPS**（加入女巫与特效后无下降） |
| 崩溃 / 异常 | 应用侧无 NullReference / FATAL / AB_ERR |
| FOV 视觉验收 | 仍待补采：头显在桌面触发“距离障碍物过近”遮挡；新视觉以编辑器预览图（`docs/images`）为准 |

### 已知风险 / 待佩戴确认

- SpatialCamera `Dimensions` 由 1 调到 1.6 后的真实窗口物理尺寸与构图需佩戴 FOV 复核
- 女巫为双层全息投影 Quad 方案，侧面视角下厚度有限，需核查转动视角时的观感
- 法杖光束 / 冲击波为加色材质，需确认真机色彩与亮度是否过曝
