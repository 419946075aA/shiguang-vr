# 《拾光集》Unity 工程打包提示词（交给另一个 AI 执行）

> 本文件是**打包任务说明书**。你（执行方 AI）的唯一目标是：把已经验收完毕的《拾光集》工程打成一个可交付压缩包，并写清包内清单与未验证项。
> 你**不是**来改玩法、改美术、重建 APK 的。任何玩法/美术/工程配置改动都属越界。

---

## 0. 任务与交付物

1. 在**暂存目录**（staging，工程副本）里整理交付内容，产出一个新的压缩包，建议文件名 `ShiguangVR-package-20261212.zip`，放在 `T:\Deliver\`（若该目录不可写，改用工程同级目录并在报告里说明）。
2. 在包内新增 `Build/PACKAGE-MANIFEST.md`（包内清单 + 校验值 + 证据 + 未验证项）。
3. 更新包内 `README.md`（原文件已过期，见第 5 节）。
4. 向用户输出一份打包报告（见第 9 节）。

**不要只给建议或方案，必须真正产出压缩包。**

---

## 1. 工程身份（已核对，可直接引用）

| 项 | 值 |
| --- | --- |
| 工程根目录 | `F:\深蓝计划\拾光集\ShiguangVR-Fixed`；同一内容有 ASCII 映射盘 `T:\` |
| Unity 版本 | 2022.3.62f3c1（revision 1623fc0bbb97），Built-in 渲染管线 |
| 目标平台 | PICO B3110，Android，OpenGLES3，ARM64，IL2CPP，MultiPass |
| 应用包名 | `com.shiguang.vr`，Activity `com.unity3d.player.UnityPlayerActivity` |
| XR SDK | PICO XR 6.2.0，本地嵌入包 `Packages/com.bytedance.pico.xr`（293.0 MB） |
| 其它嵌入包 | `Packages/jp.keijiro.noiseshader`（被 `Assets/ThirdParty/Hologram`、`Assets/ThirdParty/HoloShield` 的着色器 `#include`） |
| 其它依赖 | `com.unity.xr.interaction.toolkit` 3.5.0 等，来自 registry `https://packages.unity.cn`（见 `Packages/packages-lock.json`） |
| 完全离线 | 工程与 APK 不含任何联网服务；打包过程也不要联网、不要上传到任何公开位置 |

**路径注意**：脚本里一律用 `T:\` 或其它纯 ASCII 路径。Windows PowerShell 5.1 会把脚本中的中文路径按 ANSI 解析成乱码，导致 `DirectoryNotFoundException`。

### 1.1 场景（`ProjectSettings/EditorBuildSettings.asset`，9 个全部 enabled）

`Shell`、`Ch01_Echo`、`Ch02_Radio`、`Ch03_Friday`、`Ch04_SeventhVersion`、`Ch07_SeventeenthObservation`、`Ch10_OldPhone`、`HtmlDemo`、`HoloDemo`

### 1.2 章节目录（`Assets/Resources/chapters.json`，12 个槽位）

| 章节 | id | 标题 | released | 场景 | 结局数 |
| --- | --- | --- | --- | --- | --- |
| CH.01 | ch01 | 回声客服 | **false（目录隐藏）** | Ch01_Echo | 5 |
| CH.02 | ch02 | 外婆的收音机 | **false（目录隐藏）** | Ch02_Radio | 3 |
| CH.03 | ch03 | 周五 17:55 | true | Ch03_Friday | 3 |
| CH.04 | ch04 | 第七版 | **false（目录隐藏）** | Ch04_SeventhVersion | 3 |
| CH.07 | ch07 | 第十七号观测 | true | Ch07_SeventeenthObservation | 3 |
| CH.10 | ch10 | 旧手机 | true | Ch10_OldPhone | 6 |
| CH.11 | ch11 | 今夜字成精 | true | **HoloDemo** | 4 |
| CH.05/06/08/09/12 | — | 空槽位 | false | 空 | 0 |

目录厅只显示四个入口，顺序固定为 **CH.10 → CH.03 → CH.11 → CH.07**。CH.01、CH.02、CH.04 只是隐藏，场景、源码、存档都必须保留在包里。

### 1.3 Assets 体积（实测）

| 目录 | 体积 |
| --- | ---: |
| `Assets/models` | 541.8 MB |
| `Assets/Fonts` | 141.2 MB |
| `Assets/Audio` | 124.9 MB |
| `Assets/Resources` | 116.3 MB |
| `Assets/Design` | 16.9 MB |
| `Assets/Art` | 16.4 MB |
| `Assets/ThirdParty` | 6.7 MB |
| `Assets/Scenes` | 4.2 MB |
| `Assets/TextMesh Pro` | 3.4 MB |
| `Assets/Scripts` | 0.7 MB |
| `Assets/Materials` | 0.4 MB |
| `Assets/Editor` | 0.2 MB |
| `Packages`（含 PICO XR） | 293.0 MB |

### 1.4 本轮新增/改动的关键文件（必须原样保留）

- 着色器：`Assets/Shaders/HallDome.shader`、`LightShaft.shader`、`GlowAdditive.shader`、`ParticleGlow.shader`
- 编辑器脚本：`Assets/Editor/ShellArt.cs`、`ShellValidate.cs`、`ShiguangSetup.cs`、`ShellSmoke.cs` 等
- 运行时脚本：`Assets/Scripts/Shell/ShellEnvironment.cs`、`ShellAmbientMotion.cs`、`ShellController.cs`、`ChapterCatalog.cs`
- 程序化生成的美术资源 `Assets/Art/Shell/Generated/`（**连同 .meta 一起保留**）：`shell_cone.asset`、`shell_dome.asset`、`shell_floor.png`、`shell_galaxy.asset`、`shell_orbit.asset`、`shell_trim.asset`
- Android 插件：`Assets/Plugins/Android/ShiguangHtml.aar`，其源码在 `plugin-src/html-android/`（构建方式见 `Assets/Design/HtmlPanel/README.md`）

### 1.5 已验收的 APK（唯一权威版本）

| 项 | 值 |
| --- | --- |
| 路径 | `T:\Build\ShiguangVR.apk` |
| 大小 | 252,780,680 字节 |
| 时间 | 2026-12-12 19:17:19 |
| MD5 | `CFEF07A256B806FC7F3F9D084DB552B6` |
| 状态 | 已 `adb install -r` 安装到 PICO B3110（序列号 `PB321XJGL2030102G`）并通过实机验收 |

**不要重新构建 APK，不要覆盖这一版。** 包内 APK 必须与上表 MD5 完全一致。

---

## 2. 红线（违反即任务失败）

1. 不得修改任何玩法、美术、场景、脚本、资源、`ProjectSettings`、`Packages`、`chapters.json`。
2. 不得运行 `ShellArt`、`ShellValidate`、`ShiguangSetup` 等编辑器脚本（它们会重写资源/场景）。
3. 不得重新构建或替换 APK；不得改 APK 的任何字节。
4. 不得删除工程内任何文件。打包一律在**暂存副本**里做，原工程保持只读。
5. 不得覆盖、改名或删除旧包 `T:\ShiguangVR-source.zip`（942,116,683 字节，2026-12-09）。新包必须是另一个文件名。
6. 不得把 `chapters.json` 的 `released` 改掉，不得启用 CH.01/CH.02/CH.04，不得改入口顺序。
7. 不得把 Unity 编辑器渲染图写成"实机截图"。
8. 不得联网、不得上传到任何公开地址、不得部署网站。
9. 不得编造验收结论；包里必须写明第 8 节列出的全部"未做/未验证"项。

---

## 3. 打包范围

### 3.1 必须包含

- `Assets/`（全部，含 `.meta`）
- `Packages/`（全部：`manifest.json`、`packages-lock.json`、`com.bytedance.pico.xr/`、`jp.keijiro.noiseshader/`）
- `ProjectSettings/`（全部）
- `Tests/`（**只要源码**：`Core/`、`Story/`、`Input/`、`Holo/` 下的 `.csproj`、`*.cs`、`Results.txt`）
- `plugin-src/`（`html-android` 插件源码）
- 根目录文档：`.gitignore`、`.vsconfig`、`Font-Licenses.txt`、`Changes.txt`、`README.md`（更新后）、`给下一位AI的提示词.md`、本文件 `给下一位AI的提示词-打包.md`
- `Build/` 白名单（见 3.3）

### 3.2 必须排除

- `Library/`、`Logs/`、`UserSettings/`、`Temp/`、`Obj/`、`.vs/`、`.vscode/`
- `Tests/*/bin/`、`Tests/*/obj/`（含 net7.0/net8.0 编译产物）
- 根目录 Unity 自动生成的 `*.csproj`、`*.sln`（`Assembly-CSharp*.csproj`、`ByteDance.PICO.*.csproj`、`ShiguangVR.sln`、`.sln` 等）
- 根目录历史日志：`build-capture.log`、`build-capture-utf8.log`、`device-capture.log`
- `ShiguangVR-source.zip`（旧包，绝不入新包）
- `Build/` 中除白名单以外的全部历史日志、截图、备份（`ch01-*`、`ch02-*`、`ch03-*`、`ch04-*`、`ch07_*`、`ch10_*`、`holo-*`、`html-*`、`archive-*`、`clean-device.log`、`isolation-device.log`、`original-control-device.log`、`boot-marker-*`、`level0-current-crash.log`、`startup*`、`view-*.jpeg`、`backup-before-fixed.json`、`pre-*` 目录等）

### 3.3 `Build/` 白名单（包内 `Build/` 只放这些）

| 文件 | 说明 |
| --- | --- |
| `ShiguangVR.apk` | 已验收安装包，252,780,680 字节，MD5 `CFEF07A256B806FC7F3F9D084DB552B6` |
| `final-shellray-device.log` | 实机射线验收日志（19:18） |
| `final-shellclick-device.log` | 实机点击进入 CH.10 验收日志（19:19） |
| `final-none-device.log` | 实机停在目录页日志（19:20） |
| `tests-run-art.txt` | 四组 .NET 测试结果（437 项断言） |
| `shell_archive_wide.png` / `shell_archive_left.png` / `shell_archive_right.png` / `shell_archive_up.png` / `shell_archive_back.png` / `shell_archive_editor.png` | 目录厅六视角**编辑器渲染**（非实机截图） |
| `shell_art_compare.png` | 美术升级前后对比图（编辑器渲染） |
| `shell_before.png` | 升级前目录厅（编辑器渲染） |
| `PACKAGE-MANIFEST.md` | 你新建的包内清单 |

### 3.4 建议的包内结构

```
ShiguangVR/
  Assets/
  Packages/
  ProjectSettings/
  Tests/
  plugin-src/
  Build/            (仅 3.3 白名单)
  README.md         (已更新)
  Font-Licenses.txt
  Changes.txt
  .gitignore
  .vsconfig
  给下一位AI的提示词.md
  给下一位AI的提示词-打包.md
  PACKAGE-MANIFEST.md  (可选：与 Build/PACKAGE-MANIFEST.md 同内容，便于先看)
```

压缩包内根目录名统一为 `ShiguangVR/`，不要出现多层嵌套目录。

---

## 4. 校验值与必须保持一致的事实

打包方必须自己重新计算并核对以下内容，不一致就停下报告，不要"修正"：

1. `Build/ShiguangVR.apk` 的 MD5 = `CFEF07A256B806FC7F3F9D084DB552B6`，大小 252,780,680 字节。
2. `Assets/Resources/chapters.json` 中 `ch03`/`ch07`/`ch10`/`ch11` 的 `released` 为 `true`，`ch01`/`ch02`/`ch04` 为 `false`，`slots` 为 12。
3. `ProjectSettings/ProjectVersion.txt` 中 `m_EditorVersion: 2022.3.62f3c1`。
4. `Packages/manifest.json` 保留 `com.bytedance.pico.xr: file:com.bytedance.pico.xr`；`Packages/packages-lock.json` 同时记录 `jp.keijiro.noiseshader` 为 embedded。**不要因为 manifest 里没写就去"清理" `Packages/jp.keijiro.noiseshader`，着色器会编译失败。**
5. 四个测试工程 `Tests/*/*.csproj` 的 `TargetFramework` 为 `net8.0`（已还原状态，不要改成 net7.0）。

---

## 5. 允许的唯一修改：更新 `README.md`

现有 `README.md`（2026-12-12 12:15 写入）是**过期**的，以下表述与现状矛盾，必须改：

- "本次未生成新版 APK" / "原 A 包的 Build/ShiguangVR.apk 仍为旧版" → 已构建并安装 2026-12-12 19:17 版 APK（MD5 见上）。
- "当前环境没有 Unity 编辑器，本次未完成 Unity 资源导入、Android IL2CPP 打包、PICO 安装或实际帧率测量" → 已完成打包、安装与实机帧率测量。
- "合计通过 410 项断言" → 现为 **437 项**（Core 36、Story 301、Input 35、Holo 65），结果见 `Build/tests-run-art.txt`。
- 第 3 行"本次覆盖原有 7 个已开放章节" → 现状是目录厅开放 4 个入口（CH.10、CH.03、CH.11、CH.07），CH.01/CH.02/CH.04 隐藏但保留。

更新要求：

1. 只改**状态类**陈述（是否构建、是否安装、断言数、开放入口、验证范围）；保留原有的章节修复说明表与存档/打包注意事项，不要删减历史信息。
2. 新增一节说明目录厅美术升级（穹顶、光束、辉光、中央星系、环带光尘）与新增文件位置。
3. 明确写出"实机证据是设备日志与帧率；目录厅图片为编辑器渲染，不是实机截图"。
4. 把第 8 节的"未做/未验证"项搬进 README，不要美化。
5. 不要写任何未经验证的结论（例如"稳定 90 FPS 全程"）。

除 `README.md` 与新建的 `Build/PACKAGE-MANIFEST.md` 外，**不得改动包内任何其它文件**。

---

## 6. `Build/PACKAGE-MANIFEST.md` 必须包含

1. 包内目录树（顶层 + `Assets` 二级 + `Build` 全部文件），每层给文件数与体积。
2. APK 校验：路径、大小、修改时间、MD5。
3. 工程事实：Unity 版本、渲染管线、目标平台、SDK 版本、包名、场景列表、章节开放状态与入口顺序。
4. 构建与复验命令（照抄第 7 节，注明"打包任务不需要重新构建"）。
5. 验收证据清单：每个证据文件对应哪条结论。
6. 未做/未验证项（照抄第 8 节）。
7. 已知禁区（照抄第 10 节）。
8. 打包时间、打包工具、压缩包自身的大小与 MD5（可留占位，由打包方填实测值）。

---

## 7. 构建与复验命令（仅供需要复验时使用，打包本身不需要执行）

```powershell
# Unity 批处理构建（脚本改动后首次启动会因域重载丢掉 -executeMethod，需跑两次）
$env:GRADLE_USER_HOME='R:\.tools\gradle-home'; $env:TEMP='E:\dshwenjian\tmp'; $env:TMP='E:\dshwenjian\tmp'
& 'R:\.tools\UnityEditors\2022.3.62f3c1\Editor\Unity.exe' -batchmode -quit -projectPath 'T:/' `
  -executeMethod Shiguang.Editor.ShiguangSetup.BuildAll -logFile 'E:/dshwenjian/tmp/shiguang-build.log'

# 只重建目录厅并渲染六视角 / 仅按当前场景渲染
... -executeMethod Shiguang.Editor.ShellValidate.ShellOnly -logFile 'E:/dshwenjian/tmp/shell-art-N.log'
... -executeMethod Shiguang.Editor.ShellValidate.Capture   -logFile 'E:/dshwenjian/tmp/shell-art-9.log'

# 测试（本机仅 .NET 7 时需临时把四个 csproj 的 net8.0 改成 net7.0，跑完还原）
dotnet run --project Tests/Core
dotnet run --project Tests/Story
dotnet run --project Tests/Input
dotnet run --project Tests/Holo

# 实机单模式运行（ASCII 路径）
powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'E:\dshwenjian\tmp\run-mode.ps1' -Mode shellray   -Seconds 45
powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'E:\dshwenjian\tmp\run-mode.ps1' -Mode shellclick -Seconds 75
powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'E:\dshwenjian\tmp\run-mode.ps1' -Mode none       -Seconds 30

# adb（必须设置 TEMP/TMP，否则报 cannot open ...\adb.log: Permission denied）
$env:TEMP='E:\dshwenjian\tmp'; $env:TMP='E:\dshwenjian\tmp'
$adb='E:\dshwenjian\toolchain\android-sdk\platform-tools\adb.exe'
& $adb devices
& $adb shell input keyevent 224
& $adb shell am force-stop com.blendi.smallmagic.pico
& $adb install -r 'T:\Build\ShiguangVR.apk'
& $adb shell am start -S -W -f 0x10008000 -n com.shiguang.vr/com.unity3d.player.UnityPlayerActivity --es shiguang_autoplay shellray
```

辅助脚本（工程外，可能不在你的机器上）：`run-unity.ps1`、`run-mode.ps1`、`run-tests.ps1`、`make-art-compare.ps1`。

---

## 8. 验收结论与"未做/未验证"（必须原样写进包内文档）

### 8.1 已在最终构建（19:17 APK）上实机验证

`final-shellray-device.log`（模式 shellray）：

```
SHIGUANG_CATALOG_OK 12
SHIGUANG_RUNTIME_START 拾光集 1.0
SHIGUANG_SHELL_RAY CH.10 hit=True listeners=1
SHIGUANG_SHELL_RAY CH.03 hit=True listeners=1
SHIGUANG_SHELL_RAY CH.11 hit=True listeners=1
SHIGUANG_SHELL_RAY CH.07 hit=True listeners=1
SHIGUANG_SHELL_HIDDEN CH.01 True
SHIGUANG_SHELL_HIDDEN CH.02 True
SHIGUANG_SHELL_HIDDEN CH.04 True
SHIGUANG_SHELL_ORDER CH.10,CH.03,CH.11,CH.07
SHIGUANG_DEBUG_COMPLETE shellray
SHIGUANG_FPS 77.9 SCENE Shell   (首个采样)
SHIGUANG_FPS 90.0 SCENE Shell   (其后各采样)
```

`final-shellclick-device.log`（模式 shellclick）：

```
SHIGUANG_CLICK Exhibit CH.10 RightHand
SHIGUANG_ENTER ch10
CH10_MUSIC music_open xfade=3
SHIGUANG_FPS 72.5 SCENE Ch10_OldPhone   (进入后首个采样)
SHIGUANG_SHELL_CLICK_CH10 True
SHIGUANG_DEBUG_COMPLETE shellclick
SHIGUANG_FPS 90.0 / 90.1 SCENE Ch10_OldPhone   (其后各采样)
```

`final-none-device.log`（模式 none）：设备停在目录页，`SHIGUANG_CATALOG_OK 12`，`SHIGUANG_FPS 78.1` 后转 `90.0`。

测试：`Build/tests-run-art.txt`，四组全部 PASS，合计 **437 项断言**（Core 36、Story 301、Input 35、Holo 65）。

### 8.2 未做 / 未验证（不得省略、不得美化）

1. **没有任何实机截图。** 设备 `adb shell screencap` 对 VR 应用报 `Failed to take screenshot. Capturing failed.`。`shell_archive_*.png`、`shell_art_compare.png`、`shell_before.png` 均为 Unity 编辑器渲染（`ShellValidate`），不代表实机画面。
2. **最终构建的实机验证范围有限**：只验证了目录厅四展台射线命中与监听器、三章隐藏、入口顺序、点击 CH.10 进入并播放 `music_open`（`xfade=3`）、目录厅与 CH.10 帧率。CH.03、CH.11、CH.07 未在最终构建上做完整通关；CH.01、CH.02、CH.04（隐藏）未在最终构建上实机验证。
3. **帧率**：目录厅首个采样 77.9、CH.10 首个采样 72.5，其后稳定 90.0。启动头几秒低于 90；未做长时间连续统计，也未逐章复测帧率。
4. **测试运行环境**：437 项断言是在本机 .NET 7 下跑的（临时把四个 csproj 的 `TargetFramework` 从 `net8.0` 改为 `net7.0`，跑完已还原）；未在 .NET 8 SDK 上复跑。
5. **未做干净环境首次导入验证**：没有在全新机器或删除 `Library` 后验证 Unity 首次导入能否一次成功。
6. **未在最终构建上复测存档兼容性**：旧存档升级、跨版本读档未复验。
7. **日志中的系统侧报错来自设备系统进程，不是本应用**：`com.picovr.updatesystem` 的 `CustomException`、`SpatialPack` 的 `IllegalStateException`、`com.picoxr.worldspace.ext.space.SpaceSDK` 的 `ClassNotFoundException`。Unity 侧无报错（此前每帧刷新的 `Particle Velocity curves must all be in the same mode` 已修复，最终日志中不再出现）。

---

## 9. 打包后自检清单（必须逐项执行并在报告里给出结果）

1. 压缩包可完整解压（`7z t` 或等价校验），无损坏、无超长路径问题。
2. 包内**不含** `Library`、`Logs`、`UserSettings`、`Temp`、`obj`、`bin`、根目录 `*.csproj`/`*.sln`、旧包 `ShiguangVR-source.zip`。
3. `Assets`、`Packages`、`ProjectSettings`、`Tests`、`plugin-src` 五个目录齐全；`Assets` 下 `.meta` 与资源文件成对（抽查若干目录，统计缺失数）。
4. 包内 `Build/ShiguangVR.apk` 的 MD5 与 `CFEF07A256B806FC7F3F9D084DB552B6` 一致、大小 252,780,680 字节。
5. 包内 `chapters.json` 的 12 槽位与 released 状态未被改动；`ProjectVersion.txt` 为 2022.3.62f3c1。
6. 四个 `Tests/*/*.csproj` 仍为 `net8.0`。
7. `Build/` 内只有 3.3 白名单文件（外加新建的 `PACKAGE-MANIFEST.md`）。
8. 原工程 `T:\` 未被修改（除允许的 `README.md`），旧包 `ShiguangVR-source.zip` 仍在且未被触碰。
9. 记录压缩包大小、文件总数、MD5。

### 报告格式（向用户输出）

- 压缩包路径、大小、MD5、文件总数
- 包含/排除摘要（各目录体积与文件数）
- `README.md` 改了什么（要点列表，不要贴全文）
- 自检清单逐项结果（通过/不通过 + 证据）
- 未做/未验证项（与第 8.2 节一致）
- 若有任何一步没做成或做了取舍，明确写出，不要含糊

---

## 10. 已知禁区（写进包内文档，防止后续有人踩坑）

1. 不要重新启用 KinoBloom（XR 2DArray 下会白屏）。
2. 不要调用 `PXR_Enterprise.Recenter()`。
3. World Space Canvas 文字不得镜像或躺倒。
4. 不要用单张编辑器截图替代实机验收。
5. 点击事件必须用 `UnityEditor.Events.UnityEventTools.AddPersistentListener(target.onClick, enter)` 并置于 `#if UNITY_EDITOR` 内，禁止回退为 `target.onClick.AddListener`（运行时监听器在场景重载后会丢失）。
6. 技术边界：禁用 HDRP、URP/VFX Graph、Compute Shader、实时 GI、重型全屏后处理；优先共享材质、静态批处理、轻量粒子；目标稳定 90 FPS、最低 72 FPS。
7. 穹顶、光束、辉光三个着色器关闭雾效（`Fog { Mode Off }`），不要随手打开，会被目录厅雾吞掉。
8. 中央星系体量保持在半径 0.3 m、y=1.06：基座距相机仅 0.72 m，更大的体量会横穿展板。
9. 粒子 `velocityOverLifetime` 的 x/y/z 三轴曲线必须同模式，否则每帧刷 `Particle Velocity curves must all be in the same mode`。
10. 打包口径沿用工程既有约定：排除 Library、缓存与中间产物，保留重新构建所需的全部源文件与资源。

---

## 11. 一句话总结

把 `Assets` + `Packages` + `ProjectSettings` + `Tests`（源码）+ `plugin-src` + 根目录文档 + `Build` 白名单（含 19:17 版 APK 与三份实机日志、测试结果、目录厅渲染图）打成 `ShiguangVR-package-20261212.zip`；更新过期的 `README.md`；新建 `Build/PACKAGE-MANIFEST.md`；如实写明未验证项；不要碰原工程、不要重建 APK、不要覆盖旧包。
