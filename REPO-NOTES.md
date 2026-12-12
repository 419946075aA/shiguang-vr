# 拾光集 VR · 仓库说明

> PICO Space Program 2026 参赛作品《拾光集》的源码仓库。

## 这是什么

一款为 PICO 4 / PICO Space Pro 打造的**中文交互叙事合集**（Unity 2022.3 + PICO XR 6.2）。

玩家在一间「目录厅」里选择章节进入，每章是一段独立的互动故事（手机短信、电台、监控、全息投影等不同表现形式）。

## 仓库内容

本仓库包含**完整可构建工程**：

| 目录 | 内容 |
| --- | --- |
| `Assets/` | 全部资源：9 个场景、脚本、着色器、模型、字体、音频、UI（约 973 MB） |
| `Packages/` | 依赖：PICO XR 6.2.0（本地嵌入包，293 MB）、`jp.keijiro.noiseshader`、manifest/lock |
| `ProjectSettings/` | Unity 工程配置（9 个场景全部 enabled） |
| `Tests/` | 单元测试源码与结果 |
| `plugin-src/` | `ShiguangHtml.aar` 的 Android 插件源码 |

## 构建方式

1. 安装 **Unity 2022.3.62f3c1**
2. 用 Unity Hub 打开本仓库根目录（首次导入会重新生成 `Library/`，需要几分钟到十几分钟）
3. `Build Settings` → Android → 场景列表已配置好（`ProjectSettings/EditorBuildSettings.asset`）
4. 目标设备 PICO：`OpenGLES3`、`ARM64`、`IL2CPP`、`MultiPass`
5. `Build` 产出 APK

> 依赖的 PICO XR SDK 已随仓库提供（`Packages/com.bytedance.pico.xr`），**不要**删除或替换，否则着色器与 XR 初始化会失败。

## 安装包

已编译好的 APK（约 252 MB）通过 **Releases** 分发：

- 进入本仓库 **Releases** 页面下载 `ShiguangVR.apk`

## 已知说明

- 仓库中**未包含** `Packages/com.bytedance.pico.xr/Runtime/windows/x86_64/applogrs.pdb`（44 MB，Windows 平台调试符号，与 Android 构建无关）。
- `Library/`、`Logs/`、`UserSettings/`、`Temp/` 等 Unity 生成目录不入库。
- 工程完全离线，不含任何联网服务或分析 SDK。

## 章节状态

目录厅开放 4 个章节：**CH.10 旧手机 → CH.03 周五 17:55 → CH.11 今夜字成精 → CH.07 第十七号观测**。

`chapters.json` 中的 CH.01 / CH.02 / CH.04 为隐藏章节（`released: false`），场景与源码保留在仓库中，未从目录开放入口。

## 许可

见 `Font-Licenses.txt`（字体授权）与各第三方目录内的 `LICENSE.md`。
