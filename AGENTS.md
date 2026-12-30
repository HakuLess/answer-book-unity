# AGENTS.md · 答案之书（Unity / PICO Spatial）

- 仓库：https://github.com/HakuLess/answer-book-unity
- 分支：`feature/unity-v1`
- 飞书项目文档：https://bytedance.larkoffice.com/docx/SGdkdYB71og7QnxHbnScxHZOnoc

## 项目目标

在 PICO VibeLab 上架一款以“炫丽动效 + 轻交互”为核心的《答案之书》Unity 空间作品。
用户只需轻点或单次捏合，即可翻开 3D 魔法书获得一条答案；不依赖手柄按键和复杂手势。

## 技术栈与关键路径

- Unity **6000.3.31f1**（`/Applications/Unity/Hub/Editor/6000.3.31f1/Unity.app`）
- 渲染模式：**PICO Spatial 模式**（com.bytedance.pico.xr 6.3.2 + com.bytedance.pico.spatialadapter 6.3.0）
- 渲染管线：URP 17.3.0；使用 URP/Lit、URP/Unlit、URP/Particles/Unlit，不使用自定义 ShaderGraph
- 包标识：`com.hakuless.answerbook`，产品名 `答案之书`，版本 `1.0.0`
- 平台：Android / ARM64 / IL2CPP / Vulkan / minSdk 29
- 设备：PICO Swan `10.69.42.43:37100`
- 工程根目录：本目录（`answer-book-unity`）

## 重要技术约定（踩坑记录）

1. **脚本宏**
   - `ProjectSettings/ProjectSettings.asset` 中 Android 使用：
     `PICO_SPATIALIZER;ENABLE_PICO_INTERACTION_PACK;PICO_MS_SDK`
   - Standalone 使用：
     `PICO_SPATIALIZER;ENABLE_PICO_INTERACTION_PACK;PICO_MS_SDK`
     不要同时加 `ENABLE_PICO_XR_SDK`，否则 `PXR_Manager.QuerySpatialMeshAnchor` 会因条件编译冲突报 CS0122。
2. **libPxrPlatform.so**
   - PICO XR 包的 `Runtime/Android/PxrPlatform.aar` 在 Unity 6 中没有被自动打进 APK，导致 `DllNotFoundException: PxrPlatform`。
   - 已从 AAR 解出 `libPxrPlatform.so` 放入 `Assets/Plugins/Android/arm64-v8a/libPxrPlatform.so`，必须保留。
3. **SpatialAdapter 导出依赖**
   - 官方模板依赖 `com.plattar.unitygltf` 与 `com.unity.formats.usd`，缺失时 Exporter 程序集不会编译，运行期 `SpatialCamera.OpenWindow()` 会抛 NullReference。
   - 本工程已将两者内嵌到 `Packages/`，**不要删除**；`Assets/Editor/SpatialAdapterExporterSettings.asset` 中 `m_exportShaderGraphs` 必须为 `0`（未使用 ShaderGraph 且无 BundleTool）。
4. **场景与材质生成**
   - `Game.unity` 由 `AnswerBookSceneBuilder.BuildScene()` 生成，**不要手改场景**，改布局请改构建脚本后重跑 `BuildGame`。
   - 材质由 `BuildScene()` 重新生成到 `Assets/Generated/Materials/`。编辑器批处理预览必须与场景构建在同一进程执行（`BuildSceneAndPreviews`）；单独新进程里直接 `RenderPreview` 可能出现 URP 材质/纹理未热加载的假象，不代表真机效果。
   - `AnswerBookGame` 运行时会克隆并替换 RightPage / FlipPage / HintPlaque / AuraCircle 的材质参数，动画依赖 Transform 与 Material 动态同步。
5. **舞台放大与女巫**
   - `AnswerBookWorld` 统一 `localScale = 1.2`、`localPosition.x = -0.225`，把书 + 女巫整体居中放大；SpatialCamera 的 `Dimensions` 在 `BuildScene()` 中通过 SerializedObject 设为 `(1.6, 1.6, 1.6)`（日志 `AB_SCENE spatial dimensions=1.6`）。
   - 女巫为“星灵投影”方案：`WitchRoot` 下用 `witch_aura.png`（加色）与 `witch_main.png`（Alpha 混合）两张 900×1300 烘焙贴图，叠加 `WitchOrbGlow` 光晕 Quad 与 3D 发光球 `WitchOrb`；`SpellBeam` 为女巫法杖到答案页的加色光束，`Shockwave` 为揭晓冲击波环。运行时通过克隆材质 `_BaseColor` 的 alpha 控制显隐与脉冲。
   - 女巫与特效纹理来自 `gen_art.py` 末尾的 “Witch spirit guide + spell FX” 段，改形象请改脚本重跑，不要手改 PNG。
6. **页面贴图缓存与导入设置**
   - `AnswerBookGame.LoadPage` 使用 LRU 缓存（`PageCacheSize = 6`），淘汰时 `Resources.UnloadAsset`；进入 Open 状态后调用 `PreloadNext()` 预选并预加载下一张答案页（日志 `AB_PRELOAD next=.. cache=.. memMb=..`），避免翻页中途 `Resources.Load` 卡顿。
   - `BuildTools.SetupProject()` 会调用 `TuneResourceTextures()`：关闭 `Assets/Resources/AnswerBook` 下所有贴图的 mipmap，并为 PNG 打开 `alphaIsTransparency`（首次构建会触发一次批量重导入）。
7. **答案页面动态贴图**
   - 100 张页面 JPG 放在 `Assets/Resources/AnswerBook/pages/`，按需 `Resources.Load<Texture2D>`，避免一次性常驻 100 张贴图内存。
   - 答案总数为 `AnswerBookGame.AnswerCount = 100`，必须与 `tools/gen_art.py` 的 `ANSWERS` 条目数及 `pages/` 页数一致；增大题库时三处同步。
   - 运行时通过 `material.SetTexture("_BaseMap", tex)` 切换页面。

## 构建 / 预览 / 真机验证

构建 APK（含场景重建、图标、SpatialAdapter 场景导出）：

```bash
"/Applications/Unity/Hub/Editor/6000.3.31f1/Unity.app/Contents/MacOS/Unity" \
  -batchmode -quit -projectPath "$PWD" \
  -executeMethod AnswerBook.Editor.BuildTools.BuildGame \
  -logFile /tmp/unity_build_game.log
```

构建并渲染编辑器预览图（`/tmp/ab_preview_closed.png`、`/tmp/ab_preview_open.png`）：

```bash
"/Applications/Unity/Hub/Editor/6000.3.31f1/Unity.app/Contents/MacOS/Unity" \
  -batchmode -quit -projectPath "$PWD" \
  -executeMethod AnswerBook.Editor.BuildTools.BuildSceneAndPreviews \
  -logFile /tmp/unity_preview.log
```

真机：

```bash
adb -s 10.69.42.43:37100 install -r -d Builds/answerbook.apk
adb -s 10.69.42.43:37100 shell am force-stop com.hakuless.answerbook
adb -s 10.69.42.43:37100 logcat -c
adb -s 10.69.42.43:37100 shell am start \
  -n com.hakuless.answerbook/com.unity3d.player.SpatialAdapterPlayerActivity \
  --ez autodemo true
adb -s 10.69.42.43:37100 logcat -s 'Unity:*' | grep AB_
```

关键日志标记：

- `AB_BOOT`：启动、Unity 版本、图形 API、autodemo
- `AB_SCENE`：引用检测（book / cover / open / right / hint / key / orbs）
- `AB_AUDIO`：音频初始化
- `AB_SAVE`：本地存档读取
- `AB_STATE opening|open|flipping`：状态机
- `AB_REVEAL id=.. count=..`：揭晓答案并落盘
- `AB_PERF fps=..`：性能（目标 ≥ 72 FPS）
- `AB_INPUT tap source=spatial|mouse|space|autodemo`：输入来源

FOV 截图（真机视野证据）：

```bash
python3 /Users/bytedance/.trae-cn/skills/pico-visual-automation/scripts/gui_visual_auto.py \
  view-capture --out /tmp/ab_fov/current.png
```

注意：头显放在桌面且距离障碍物过近时，系统会显示“距离障碍物过近”并隐藏虚拟内容。这种截图不能作为视觉验收证据，需等头显在空旷环境或佩戴状态补采。

## 代码结构

- `Assets/Scripts/AnswerBookGame.cs`
  - 状态机：`Closed → Opening → Open → Flipping → Open`
  - 输入：`SpatialInputSupport.GetInputState(Touch.activeTouches)`，任意 Touch / Pinch / IndirectPinch 的 `Began` 视为一次轻点；Editor 回退鼠标左键 / 空格
  - 动画：封面绕书脊翻转（`coverPivot` 绕 Y 轴 -172° 并沿 Z 后移避让左页）、翻页卡片、揭晓缩放回弹、魔法阵/水晶/灯光呼吸
  - 音效：运行时 `AudioClip.Create` 生成 4 个合成音频（open / flip / reveal / ui），`AudioSource.PlayOneShot`
  - 存档：`ab_last_id` / `ab_count` / `ab_history`（最多 20 条）
  - 自动演示：读取启动 Intent extra `autodemo`，按 2.0 / 4.6 / 8.2 / 11.8 / 15.4 秒自动触发 5 次轻点；正式启动不带该 extra 不会自动翻书
- `Assets/Editor/AnswerBookSceneBuilder.cs`
  - 程序化创建场景：Spatial Camera prefab、3D 书本（封面 Quad + 封面配重/书页块/书脊/外壳）、翻页枢轴、双层魔法阵、8 个环绕水晶、3 盏灯（1 平行光 + 2 点光）、环境/爆发粒子、提示牌、AudioListener/AudioSource
  - 视觉走暗紫 + 鎏金 + 极光青配色；答案本体为离线烘焙中文页面
- `tools/gen_art.py`
  - 用 Pillow 生成 100 张答案页、左页、封面、图标、魔法阵、粒子、提示牌与 `answers.json`
  - 中文使用 macOS 系统字体，不依赖外部素材

## 产品与视觉约束

- 第一版只上《答案之书》，无网络、无账号、无内购、无广告
- 交互刻意保持极简：单次轻点 / 捏合；不做拖拽、双手缩放、手柄按键
- 文案以简体中文为主，保留英文品牌副标题 `THE BOOK OF ANSWERS`
- 视觉要求：暗夜魔法书氛围、鎏金边框、星尘粒子、强烈揭晓反馈；避免低清、避免只像平面卡片
- 所有美术/音频均为程序化生成，不引入版权不明素材
- **答案数据来源**：100 条答案均为本项目原创文案，最早在安卓原型 `answer-book/.../AnswerData.kt` 撰写，Unity 版维护在 `tools/gen_art.py` 的 `ANSWERS` 与 `Assets/Resources/AnswerBook/answers.json`；离线烘焙、无网络请求、无第三方数据依赖。不要引入 Carol Bolt《The Book of Answers》或 GitHub 复刻仓库的文案（未获商用授权，上架有版权风险）

## 设备与协作规则

- 本机 TRAE 会话共享同一台 PICO 真机，设备占用人工协调；不要执行 device-manager 租约/排队逻辑
- 禁止 `adb root/unroot`、重启 adbd、切换 adbd 状态
- 禁止在 `main/master` 或共享基线分支直接提交、rebase、强推；本仓库独立功能分支开发
- 创建飞书文档默认我的文档库（My Library），除非明确指定其他位置
- 不要执行破坏性 Git 操作（删分支、强推主分支等）

## 当前状态与待办

- [x] Unity 6000.3.31f1 + Android 模块 + Personal 许可（已登录 `hakuless@gmail.com`）
- [x] PICO Spatial 工程跑通、SpatialAdapter 场景与材质导出、APK 构建成功
- [x] 真机运行：72 FPS、状态机与存档闭环（autodemo 全流程）
- [x] 视觉素材烘焙、场景编辑器预览
- [x] 第一轮优化：答案库 79→100、避开最近 20 条历史的抽题去重、封面提亮、提示牌文案统一、水晶轨道外扩避免遮挡答案、预览含粒子与展开态提示、移除调试隔离渲染代码
- [x] 第二轮优化：星灵女巫形象与法杖光束 / 冲击波揭晓特效、舞台 1.2× 放大与 Spatial 窗口 1.6m、贴图 LRU 缓存 + 预加载、关闭贴图 mipmap、性能日志增加内存指标
- [ ] 头显佩戴 / 空旷环境 FOV 视觉验收与上架截图（当前桌面障碍物遮挡）
- [ ] 真人手势（轻点/捏合）与音频听感验收
- [ ] 动态贴图在 Spatial Engine 端的实际显示确认（runtime 日志已确认 `coverTex=True`、材质已切换）
- [ ] VibeLab 提交（Unity 转换指南、Release Gradle 工程 + IL2CPP 预编译）

## 常用修复入口

- 场景太暗/太亮：`AnswerBookSceneBuilder` 的灯光强度与 `AnswerBookGame.UpdateAmbient`
- 封面/书页位置重叠：`AnswerBookGame.ApplyTransform` 的 `coverPivot` 旋转角度与 Z 偏移、`CoverClosedX`
- 翻页后不触发揭晓：检查 `BeginFlip()` 是否重置 `_revealed = false`
- 输入无响应：检查 `SpatialInputSupport` 是否可用，看 `AB_INPUT` 与 `AB_INPUT poll_error` 日志，同时保留鼠标/空格回退用于编辑器
- 构建报 `Export ShaderGraphs requires...`：确认 `SpatialAdapterExporterSettings.asset` 的 `m_exportShaderGraphs: 0`
- 构建报 `PxrPlatform` 缺失或运行期 `SpatialCamera.OpenWindow` NRE：确认 `Assets/Plugins/Android/arm64-v8a/libPxrPlatform.so` 存在且 `Packages/com.unity.formats.usd`、`Packages/com.plattar.unitygltf` 未被删除