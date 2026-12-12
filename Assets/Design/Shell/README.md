# 拾光集 · 软件外壳界面视觉稿

规范来源：`../01-软件外壳规范.md`（唯一来源，§8 文案逐字使用）
设计系统：`base.css`（未改动）+ `shell-extra.css`（本次新增的补充组件）

## 文件清单

| 文件 | 说明 | 画布 |
|---|---|---|
| `h01.html`…`h10.html` | H01 封面 / H02 大厅主面板 / H03 章节详情 / H04 章节库 / H05 收集 / H06 设置 / H07 章节内暂停 / H08 新手引导 / H09 左窄窗 / H10 右窄窗 | 1920×1080（H09 480×1080，H10 720×540） |
| `index.html` | 导航页：H01–H10 缩略图可点击跳转 | 1920×1080 |
| `overview.png` | H01–H08 的 4×2 联系表 | 1920×820 |
| `shots/h01.png`…`shots/h10.png` | 逐屏截图 | 同上 |
| `shots/hall-composite.png` | 三窗同屏：主面板 + 左窄窗 + 右窄窗 | 1920×1080 |
| `../art/hall_topdown.png` | 目录厅俯视布局（同心环 / 光柱 / 瞬移点 / 玩家 / 图例） | 1920×1080 |
| `../art/floor_ring.png` | 地面刻度环贴图（12 放射线 + 3 同心环 + 编号） | 2048×2048 |
| `../art/pillar_unreleased.png` `pillar_ch01.png` `pillar_ch02.png` `pillar_ch03.png` | 光柱书脊贴图 | 360×960 |
| `../tools/make_art.py` `contact_sheet.py` `hall_composite.py` | 美术与拼图脚本 | — |

## 截图命令

```powershell
$edge='C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe'
& $edge --headless=new --disable-gpu --hide-scrollbars --force-device-scale-factor=1 --window-size=1920,1080 --virtual-time-budget=4000 --screenshot="F:\深蓝计划\拾光集\shell\design\shots\h02.png" "file:///F:/深蓝计划/拾光集/shell/design/h02.html"
```

H09 用 `--window-size=480,1080`，H10 用 `--window-size=720,540`。重拍后画面若没变，换一个全新的 `--user-data-dir`（file:// 资源会被 Edge 缓存）。

## 已知问题

1. 封面图：已接入 `../art/cover_ch01.jpg` / `cover_ch02.jpg` / `cover_ch03.jpg`（对应 chapters.json）；若换成 .png 会自动回退，图片全缺时退回 `.cover` 线框占位（深色底 + mono 编号）。
2. 规范数据互相矛盾：§7 save.json 与 §8 H03 为「已解锁结局 2 / 5」，§8 H10 原为「结局 3 / 8」。H05 按 §7/§8 H03 呈现（CH.01 解锁 2 个，CH.02 与 CH.03 全未解锁）；H10 本轮改为「结局 2 / 11」（三章结局总数 5+3+3=11，解锁数与 H05 一致），§7 save.json 的示例未同步。
3. §8 H05 要求结局摘要「取自章节 02 文案」：CH.01 摘要取自 `chapters/01-回声客服/02-对话与页面文案.md` 的「淡出字幕」原文；CH.02 尚无章节目录，摘要无法取源。
4. H07 只画了「回到大厅」的二次确认浮层；「重新开始本章」浮层文案（§8）未同屏出现。
5. 轨道条（H02–H06）加了 `01–04` 的 mono 序号，属结构编号而非规范文案。
6. H05 已解锁槽沿用 `base.css` 的 `.ending.got`（ok 绿）描边；若要求外壳只用金色，需改这一处。
7. 调试残留已移入 `../art/_work/`（`_test.png`、`_debug_art.py`）；本机策略不允许删除文件。
8. H05 的 CH.02 与 CH.03 两组并排一行（`.end-cols`，各 3 列），否则第三组会把 1920×1080 画布撑出底边；CH.01 仍为整行 5 列。
9. H10 的「已点亮 3 / 12」按已上架章节数取值，不是玩家解锁数。
