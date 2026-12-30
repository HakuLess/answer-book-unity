# 答案之书 · The Book of Answers（Unity / PICO Spatial）

在 PICO 空间中翻开一本发光的 3D 魔法书，把此刻最想知道的问题交给它，收下一句属于你的答案。

- 仓库：https://github.com/HakuLess/answer-book-unity
- 分支：`feature/unity-v1`
- 飞书项目文档：https://bytedance.larkoffice.com/docx/SGdkdYB71og7QnxHbnScxHZOnoc

本项目使用 **Unity 6000.3.31f1 + PICO Spatial 模式 + URP** 实现，面向 PICO VibeLab 上架。

![closed](docs/images/preview_closed.png)
![open](docs/images/preview_open.png)

## 答案数据来源与版权

- 全部 **100 条中文答案均为本项目原创撰写**（最早在安卓原型 `answer-book` 的 `AnswerData.kt` 中编写，Unity 版迁移到 `tools/gen_art.py` 的 `ANSWERS` 列表与 `Assets/Resources/AnswerBook/answers.json`）。
- 内容由 `tools/gen_art.py` 在构建前**离线烘焙**为答案页 JPG 与 `answers.json`，随 APK 打包；**运行时不发起任何网络请求**，不依赖账号、服务器或第三方接口。
- 网上确实存在“答案之书”相关开源仓库，例如 `tbdavid2019/answerbook-api`（Cloudflare Workers API，内含“原版 350 条解答”）和 `kztera/the_book_of_answers_flutter`（注明基于 Carol Bolt 的 *The Book of Answers*）。这些项目大多是原版图书文案的整理/复刻，未见明确的商用授权；上架商店存在版权风险，因此**未采用**，本项目答案保持原创。
- 如需扩充答案库，请继续在 `tools/gen_art.py` 的 `ANSWERS` 中追加原创文案并同步 `AnswerBookGame.AnswerCount`，不要直接复制第三方书籍或数据集。

## 核心体验

- **3D 魔法书**：合书悬浮、星空封面、金色边框、翻书展开动画、动态翻页卡片；整体舞台按 1.2× 放大，Spatial 窗口尺寸提升到 1.6m，存在感更强
- **女巫引导者**：右侧悬浮的星灵女巫（尖帽、发光双眼、星图斗篷、月牙法杖），随呼吸漂浮；翻开/揭晓时法杖光球爆闪并射出一道咒语光束命中答案页
- **炫丽动效**：双层旋转魔法阵、地面法阵、环绕水晶球、星尘粒子、揭晓光爆、冲击波光环与光效呼吸
- **100 条中文答案**：覆盖内心、感情、成长、勇气、希望、事业、疗愈、缘分、选择、行动、释放等主题
- **不重复提问**：抽题时自动避开最近 20 条历史答案，保证每次翻开都有新鲜感
- **每一条答案专属页面**：程序化排版与纹理烘焙，带提示语、幸运色、幸运数字与页码
- **轻交互**：轻点任意处或单次捏合即可翻开 / 再问一次；无手柄按键、无复杂手势
- **本地记录**：最近 20 条答案、累计翻书次数保存在 PlayerPrefs
- 性能：页面贴图 LRU 缓存（最多 6 张，自动预加载下一张并释放淘汰贴图）、关闭 UI 贴图 mipmap、真机稳定 72 FPS
- **程序化资源**：答案页面、封面、女巫形象、魔法阵、粒子贴图与 4 个提示音全部本地生成，无外部版权素材

## 目录结构

```
Assets/
  Editor/
    BuildTools.cs              # 构建入口（场景 + 预览 + APK）
    AnswerBookSceneBuilder.cs  # 程序化搭建 3D 场景与材质
    SpatialAdapterExporterSettings.asset  # PICO SpatialAdapter 导出设置
  Scripts/
    AnswerBookGame.cs          # 游戏状态机、输入、动画、音效、存档
  Resources/AnswerBook/
    cover.jpg / page_left.jpg  # 封面与左页
    pages/page_00..99.jpg      # 100 条答案页面
    magic_circle.png / spark.png / hint_*.png
    witch_main.png / witch_aura.png   # 星灵女巫与光环
    orb_glow.png / spell_beam.png / shockwave.png  # 法杖光球、咒语光束、冲击波
    answers.json
  Scenes/Game.unity            # 主场景（由场景构建器生成）
  Art/icon.png                 # 应用图标
Packages/
  com.plattar.unitygltf/       # PICO SpatialAdapter 导出依赖（本地内嵌）
  com.unity.formats.usd/       # PICO SpatialAdapter 导出依赖（本地内嵌）
  manifest.json
ProjectSettings/
tools/
  gen_art.py                   # 程序化生成视觉与音频素材（PIL + 本机中文字体）
docs/
  images/
  verification.md
```

## 构建与运行

环境要求：

- macOS + Unity **6000.3.31f1**（含 Android Build Support、OpenJDK、NDK、CMake、Android SDK）
- 本机 Unity Hub 已登录并激活 **Unity Personal** 许可证
- PICO 设备（Swan / B3110）开启 ADB

构建 Debug APK：

```bash
"/Applications/Unity/Hub/Editor/6000.3.31f1/Unity.app/Contents/MacOS/Unity" \
  -batchmode -quit \
  -projectPath "$PWD" \
  -executeMethod AnswerBook.Editor.BuildTools.BuildGame \
  -logFile /tmp/unity_build_game.log
```

产物：`Builds/answerbook.apk`

安装与启动：

```bash
adb -s 10.69.42.43:37100 install -r -d Builds/answerbook.apk
adb -s 10.69.42.43:37100 shell am start \
  -n com.hakuless.answerbook/com.unity3d.player.SpatialAdapterPlayerActivity
```

自动演示模式（用于日志 / 录屏验证）：

```bash
adb -s 10.69.42.43:37100 shell am start \
  -n com.hakuless.answerbook/com.unity3d.player.SpatialAdapterPlayerActivity \
  --ez autodemo true
adb -s 10.69.42.43:37100 logcat -s 'Unity:*' | grep AB_
```

## 重新生成美术素材

```bash
python3 tools/gen_art.py
```

依赖 macOS 自带中文字体（STHeiti / Hiragino Sans GB）与 Pillow。生成后由 Unity 自动导入。

## 验证状态

- 场景构建、材质导出、SpatialAdapter 场景导出、APK 构建通过
- 真机运行：72 FPS，无崩溃，自动演示完整走通翻开 → 揭晓 → 翻页 → 再揭晓；第二轮优化（女巫 / 舞台放大 / 贴图缓存）已构建并真机回归
- 已验证：`AB_BOOT / AB_SCENE / AB_AUDIO / AB_INPUT / AB_STATE / AB_REVEAL / AB_PRELOAD / AB_PERF` 日志
- 真机 FOV 视觉验收待头显处于无遮挡环境 / 佩戴时补采（头显放在桌面会触发“距离障碍物过近”，虚拟画面被系统隐藏）
- 真实手势（轻点 / 捏合）与听感需真人佩戴验收

详细记录见 [docs/verification.md](docs/verification.md) 与飞书项目文档。