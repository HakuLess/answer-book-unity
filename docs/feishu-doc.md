# 《答案之书》Unity 项目说明与验证记录

> 更新时间：2026-12-30

## 一、项目定位

《答案之书》是一款面向 PICO VibeLab 的空间轻交互作品：在暗夜魔法氛围中，一本悬浮的 3D 魔法书等待你默念问题，轻点或单次捏合即可翻开，获得一句专属答案。

- 场景：赛博 / 暗夜魔法书房
- 玩法：翻书 → 揭晓答案 → 再次提问
- 特点：**不依赖手柄按键、不做复杂手势**，以 3D 建模、魔法阵、星尘粒子和揭晓光效为主要卖点
- 内容：100 条中文答案，每条都有专属页面、提示语、幸运色与幸运数字

### 答案数据来源

- 100 条答案全部为本项目**原创撰写**：最早为安卓原型 `answer-book/.../AnswerData.kt` 编写，Unity 版迁移至 `tools/gen_art.py` 的 `ANSWERS` 与 `Assets/Resources/AnswerBook/answers.json`。
- 素材在构建前**离线烘焙**为页面 JPG，随 APK 打包；**运行时不发任何网络请求**，不依赖账号、服务端或公共开放数据。
- 网上确有同类开源项目（如 GitHub `tbdavid2019/answerbook-api` 的“原版 350 条解答”、`kztera/the_book_of_answers_flutter` 基于 Carol Bolt 原书），但多为原版图书文案的复刻且无明确商用授权，上架商店有版权风险，因此未采用。

## 二、技术方案

| 项目 | 选型 |
|---|---|
| 引擎 | Unity 6000.3.31f1（LTS） |
| 运行模式 | PICO Spatial 模式（SpatialAdapter 6.3.0 + PICO XR 6.3.2） |
| 渲染 | URP 17.3.0（Lit / Unlit / Particles Unlit） |
| 打包 | Android / ARM64 / IL2CPP / Vulkan / minSdk 29 |
| 包名 | com.hakuless.answerbook |
| 交互 | SpatialInputSupport（Touch / Pinch / Indirect Pinch），任意轻点/捏合触发一次翻书 |
| 存档 | PlayerPrefs 本地保存最近答案、累计次数与历史 |
| 音频 | 运行时合成 4 个提示音（翻开 / 翻页 / 揭晓 / UI） |

## 三、视觉与体验

- **3D 魔法书**：封面（星空暗紫 + 鎏金边框 + 星盘）、封面配重/书页块/书脊/外壳、翻页卡片枢轴
- **展开动画**：封面绕书脊翻转、书体居中、右页弹入
- **翻页动画**：页面卡片绕书脊翻转 172°，中途切换新答案页面
- **魔法动效**：竖向星盘光环、水平地面法阵、8 颗环绕发光水晶、环境星尘与揭晓爆发粒子、灯光呼吸与揭晓脉冲
- **页面美术**：100 张 720×960 答案页面（暗夜羊皮纸、鎏金边框、分类徽章、主答案、提示语、幸运色/数字、页码）
- **操作提示**：底部悬浮提示牌，合书态显示“轻点 或 捏合 · 翻开答案之书”，展开后切换为“轻点 或 捏合 · 再问一次”
- **抽题去重**：自动避开最近 20 条历史答案，避免连续翻到重复内容

![合书态](preview_closed)
![展开态](preview_open)

## 四、工程结构

- `Assets/Scripts/AnswerBookGame.cs`：状态机（Closed → Opening → Open → Flipping → Open）、输入、动画、粒子与灯光、音效、存档、自动演示
- `Assets/Editor/AnswerBookSceneBuilder.cs`：程序化搭建场景与材质（不手改 Game.unity）
- `Assets/Editor/BuildTools.cs`：一键构建 APK / 渲染预览
- `Assets/Resources/AnswerBook/`：封面、左页、100 张答案页、魔法阵、星尘、提示牌
- `tools/gen_art.py`：程序化生成全部视觉素材（Pillow + macOS 中文字体）
- `Packages/com.plattar.unitygltf`、`Packages/com.unity.formats.usd`：SpatialAdapter 导出依赖（已内嵌，避免依赖网络）
- `Assets/Plugins/Android/arm64-v8a/libPxrPlatform.so`：PICO 平台原生库
- `AGENTS.md`：工程约定、构建命令、踩坑与排障入口
- `README.md`：项目说明与运行方式

## 五、构建与真机验证

### 构建

Unity 批处理构建命令：

```bash
"/Applications/Unity/Hub/Editor/6000.3.31f1/Unity.app/Contents/MacOS/Unity" \
  -batchmode -quit -projectPath "$PWD" \
  -executeMethod AnswerBook.Editor.BuildTools.BuildGame \
  -logFile /tmp/unity_build_game.log
```

结果：**成功**，APK 约 68 MB，SpatialAdapter 场景导出成功（`Export finished. Re-exported 19 assets.`）。

### 真机自动演示

启动方式：`am start ... --ez autodemo true`

日志确认：

- `AB_SCENE refs book=True cover=True open=True right=True hint=True key=True orbs=8`
- `AB_AUDIO ready clips=4`，`AB_INPUT enhanced_touch_enabled`
- `AB_BOOT unity=6000.3.31f1 gfx=Vulkan autoDemo=True`
- 稳定 **72 FPS**（启动首秒 55 FPS）
- 完整状态链路：`opening → open → flipping → open → flipping → open ...`，连续 5 次揭晓
- 存档重启验证：上次 `last=45 count=1` 成功读取，新会话累计至 `count=5`
- 无崩溃、无 NullReference、无 PxrPlatform 缺失

## 六、关键问题与修复

1. **Unity Personal 许可证**：本机激活过期/未登录导致早期批处理失败；已通过 Google 账号登录并确认 Personal 许可有效。
2. **脚本宏冲突**：Standalone 同时启用 `ENABLE_PICO_XR_SDK` 与 `PICO_MS_SDK` 导致 CS0122；已统一为 Spatial 模式宏。
3. **PxrPlatform 缺失**：PICO XR 的 `PxrPlatform.aar` 未被打包；已提取 `libPxrPlatform.so` 到 `Assets/Plugins/Android/arm64-v8a/`。
4. **SpatialAdapter Exporter 未编译**：缺少 USD / UnityGLTF 依赖；已内嵌两个包到 `Packages/`。
5. **导出前置条件**：`m_exportShaderGraphs=1` 且未启用 AssetBundle 会阻止构建；已关闭 ShaderGraph 导出。
6. **二次翻页不揭晓**：`BeginFlip()` 未重置 `_revealed`；已修复并通过日志确认。
7. **封面显示问题**：调整灯光为平行光 + 低强度点光，并将封面改为 Unlit 贴图，解决过曝/遮挡。

## 七、当前限制与下一步

- **FOV 视野截图待补**：头显当前放置在桌面，系统提示“距离障碍物过近”，虚拟内容被隐藏，无法作为视觉验收证据；需在开阔环境或佩戴状态补采。
- **真实手势与听感**：已确认 SpatialInput 初始化、状态机与音效播放；建议佩戴实测轻点/捏合手感与音量。
- **动态页面贴图**：运行日志确认 `coverTex=True`、材质贴图切换执行；最终 Spatial Engine 显示效果待 FOV 补证。
- **VibeLab 提交**：下一步按 VibeLab Unity 转换指南导出 Android Gradle 工程与 IL2CPP 预编译产物并填写作品信息。

## 八、仓库与说明文件

- 飞书文档：https://bytedance.larkoffice.com/docx/SGdkdYB71og7QnxHbnScxHZOnoc

- 仓库地址：https://github.com/HakuLess/answer-book-unity
- 分支：`feature/unity-v1`
- 代码提交：`f1ab5f7`（首版：Unity 3D 魔法书 + 79 条答案页 + 轻交互）；后续优化见 `feature/unity-v1` 最新提交
- 仓库内文档：`README.md`、`AGENTS.md`、`docs/verification.md`

## 九、2026-12-30 第一轮优化与答案数据来源

### 本轮优化

- 答案库 79 → 100 条（新增 21 条原创答案，同步重新烘焙 100 张答案页与 `answers.json`）
- 抽题去重：自动避开最近 20 条历史答案，跨会话生效
- 封面提亮；环绕水晶轨道外扩，减少对答案页文字的遮挡
- 展开态提示牌统一为“轻点 或 捏合 · 再问一次”
- 编辑器预览补充环境粒子与展开态提示，更新 `docs/images` 预览图
- 移除调试隔离渲染方法，构建与运行日志零错误

### 真机验证（APK 约 74.4 MB）

- `AB_SAVE load last=43 count=6 historyLen=16`，连续 5 次揭晓 id=3/53/96/9/34（含新页 page_96），与历史无重复
- 稳定 72 FPS，存档 count 6 → 11，无崩溃/异常
- FOV 视野截屏仍受桌面“距离障碍物过近”遮挡，待佩戴/空旷环境补采

### 答案数据来源

- 100 条答案全部为本项目**原创撰写**，最早在安卓原型 `AnswerData.kt` 中编写，Unity 版迁移到 `tools/gen_art.py` 与 `Assets/Resources/AnswerBook/answers.json`
- 构建前**离线烘焙**为页面 JPG 并随 APK 打包，**运行时不发起网络请求**，不依赖账号、服务端或公共数据
- 网上开源项目（如 `tbdavid2019/answerbook-api` 的“原版 350 条解答”、`kztera/the_book_of_answers_flutter` 基于 Carol Bolt 原书）多为原版图书文案复刻且无明确商用授权，存在版权风险，未采用

## 十、2026-12-31 第二轮优化（星灵女巫 + 舞台放大 + 性能）

### 新增体验

- **星灵女巫**：右侧悬浮的女巫形象（尖帽、星图斗篷、发光双眼、月牙法杖），独立光环与漂浮呼吸动画
- **施法反馈**：翻开/揭晓瞬间法杖光球爆闪，射出一道咒语光束指向答案页，并伴随冲击波光环与法杖粒子爆发
- **更大舞台**：整体场景放大 1.2×，Spatial 窗口 `Dimensions` 提升到 1.6m，沉浸感与主体存在感更强
- **性能优化**：答案页贴图 LRU 缓存 + 自动预加载下一张 + 淘汰释放；关闭贴图 mipmap；性能日志增加内存指标

### 真机回归（APK 约 73.6 MB，提交见仓库 feature/unity-v1 最新）

- `AB_SCENE ... witch=True beam=True shock=True`，场景引用全部通过
- `AB_PRELOAD cache` 1→6，`memMb` 稳定 83→86；5 次揭晓 id=58/2/46/47/14 无重复
- 帧率稳定 **72 FPS**，应用侧无异常/崩溃
- FOV 视野截屏仍受桌面“距离障碍物过近”遮挡，女巫/放大后构图与窗口尺寸待佩戴验收

### 新增素材

- `witch_main.png` / `witch_aura.png`（900×1300 程序化绘制）、`orb_glow.png`、`spell_beam.png`、`shockwave.png`
- 优化后的合书态/展开态预览图见文末