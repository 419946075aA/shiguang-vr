# 《拾光集》3D 模型交付说明

- 生成时间：2026-12-09 00:37:50
- 建模工具：**Blender 4.5.17 LTS**（脚本化程序建模，源文件可编辑）
- 预制体：29 个；合计三角面：26932；共享材质：119 个

## 1. 每个预制体的交付内容

| 文件 | 用途 |
|---|---|
| `<名称>.blend` | 可编辑源文件（米制，缩放/旋转已应用，层级与集合命名清晰） |
| `<名称>.fbx` | Unity 直接导入；含完整父子层级、空节点、独立活动件与 `COL_` 碰撞体 |
| `<名称>.glb` | 快速预览与核对材质；不含碰撞体 |
| `<名称>_preview_*.png` | 预览渲染图 |
| `textures/` | 新增模型所需 PBR 贴图（不覆盖项目已有贴图） |
| `manifest.json` | 每个预制体的尺寸、面数、材质、层级、活动件、轴心、碰撞体、贴图路径 |

## 2. 坐标与朝向约定

- **units**：米（1 Unity 单位 = 1 米）
- **up_axis**：Y（Unity）/ Z（Blender 源文件）
- **front_axis**：-Z（Unity）/ +Y（Blender 源文件）
- **left_right**：规格中的「左/右」= 玩家面对道具正面时的左/右；管线默认 Blender 中玩家左手边为 +X。**CH.04 例外**：林可工位组与绘图仪／建筑模型组按「玩家在 −Y 侧、左手边 = −X」建模，合摆时用实例级绕 Z 旋转摆正朝向（详见 README §5）。
- **root_pivot**：桌面道具根轴心在底面中心；墙面物根轴心在背面中心
- **transforms**：所有对象缩放 = 1、旋转 = 0；活动件保留局部坐标，轴心即真实转轴
- **colliders**：COL_ 前缀的独立低模，仅在 FBX 中导出，不渲染；GLB 不含碰撞体
- **empties**：Grab_ / Socket_ / Pivot_ / Axis_ / Audio_ / Tip（空节点，Unity 侧作交互点）
- **axis_convention**：manifest 里活动件（moving_parts）的 axis 用的是 Blender 源文件坐标：Blender X → Unity X，Blender Y → Unity -Z，Blender Z → Unity Y。例如「绕正面法线旋转」在 Blender 里是 Y，在 Unity 里是 -Z。
- **display_uv**：对象名含 Panel / Screen / Page / Card / Sheet / Label / Display / TopUI / Dial / TapeDoor / Status 的网格，UV 已按 0..1 铺满自身包围盒，可直接贴对应设计稿（CH.04 的显示器屏面 Panel 即属此类）；其余网格为按米平铺的材质贴图。
- **uv_direction**：fit 模式下 u 朝观察者的右手方向递增、v 朝上（竖直面）或朝 +Y（水平面），贴图不会左右镜像。水平纸面若与玩家坐向相反，可给对象写 _uv_rot=180（UV 会绕自身中心转 180°）；CH.04 本批次没有对象使用该属性。
- **uv_rect**：对象可带 _uv_rect=[u0, v0, u1, v1]：把该对象的 0..1 映射到整张设计稿的对应子矩形，用于让多个对象对齐同一张图。CH.04 本批次没有对象使用该属性。
- **blank_back**：薄纸为单材质薄盒，正反两面都会显示所贴内容；需要翻面留白时另加一片 0.2 mm 的空白背面（作为该纸页的子节点）。CH.04 本批次没有带空白背面的对象。
- **hierarchy**：所有零件都挂在 prefab 根空节点下（未显式指定父级的零件自动挂根），导入 Unity 后是一个整体 prefab。
- **textures**：BaseColor(sRGB) / Normal(OpenGL +Y) / Roughness / Metallic / AO / Emission；另附 Unity 打包贴图 MetallicSmoothness(R=金属度, A=光滑度) 与 ORM(R=AO,G=粗糙,B=金属)

> 换算关系：Blender (x, y, z) → Unity (x, z, -y)。因此 Blender 源文件里道具正面朝 +Y、玩家左手边是 +X；导入 Unity 后正面朝 -Z。

## 3. 贴图与材质

所有材质共享同一套贴图库，材质名与 `models/materials.json` 一一对应。

| 材质 | 说明 | 贴图前缀 | 平铺尺度 | 源 |
|---|---|---|---|---|
| `wood_radio` | 收音机木壳；源 texture_wood.jpg 调色到 wood #4A3222 | `textures/wood_radio_*` | 0.06 m | texture_wood.jpg |
| `wood_table` | 第二章桌面 | `textures/wood_table_*` | 0.06 m | texture_wood.jpg |
| `wood_dark` | 抽屉内部、房间暗部 | `textures/wood_dark_*` | 0.06 m | texture_wood.jpg |
| `wood_frame` | 案件板木框、窗框 | `textures/wood_frame_*` | 0.06 m | texture_wood.jpg |
| `wood_floor` | 第二章木地板 | `textures/wood_floor_*` | 0.06 m | texture_wood.jpg |
| `wood_pencil` | 铅笔杆 | `textures/wood_pencil_*` | 0.2 m | 程序生成 |
| `brass` | 旋钮、刻度盘边框、磁带仓 | `textures/brass_*` | 0.05 m | 程序生成 |
| `brass_aged` | 内部机构、旧黄铜件 | `textures/brass_aged_*` | 0.05 m | 程序生成 |
| `steel` | 螺丝、螺丝刀杆、镊子 | `textures/steel_*` | 0.05 m | 程序生成 |
| `steel_dark` | 弹簧、接触片、滑轨 | `textures/steel_dark_*` | 0.05 m | 程序生成 |
| `copper` | 触点、引脚 | `textures/copper_*` | 0.05 m | 程序生成 |
| `tin_painted` | 铁皮饼干盒（哑光漆面，无品牌） | `textures/tin_painted_*` | 0.06 m | 程序生成 |
| `tin_inner` | 铁皮盒内壁 | `textures/tin_inner_*` | 0.05 m | 程序生成 |
| `metal_black` | 黑色喷漆金属（屏框、支架） | `textures/metal_black_*` | 0.06 m | 程序生成 |
| `gold_metal` | 外壳金色细线、刻度 | `textures/gold_metal_*` | 0.05 m | 程序生成 |
| `plastic_black` | 黑色塑料 | `textures/plastic_black_*` | 0.06 m | 程序生成 |
| `plastic_cream` | 米白塑料（面板衬底） | `textures/plastic_cream_*` | 0.06 m | 程序生成 |
| `plastic_grey` | 灰色塑料 | `textures/plastic_grey_*` | 0.06 m | 程序生成 |
| `plastic_white` | 白色塑料（棉签杆、电池盖） | `textures/plastic_white_*` | 0.06 m | 程序生成 |
| `rubber_black` | 电话线、脚垫 | `textures/rubber_black_*` | 0.06 m | 程序生成 |
| `lead_red` | 实体录音键——本章红色规则唯一例外 | `textures/lead_red_*` | 0.06 m | 程序生成 |
| `ink_dark` | 墨色指针、刻度指针 | `textures/ink_dark_*` | 0.06 m | 程序生成 |
| `capacitor_blue` | 电解电容套管 | `textures/capacitor_blue_*` | 0.06 m | 程序生成 |
| `battery_wrap` | 一号电池外皮（无品牌文字） | `textures/battery_wrap_*` | 0.06 m | 程序生成 |
| `tape_shell` | 磁带外壳（不透明） | `textures/tape_shell_*` | 0.06 m | 程序生成 |
| `tape_magnetic` | 磁带带基 | `textures/tape_magnetic_*` | 0.06 m | 程序生成 |
| `bottle_hdpe` | 酒精瓶（无品牌） | `textures/bottle_hdpe_*` | 0.06 m | 程序生成 |
| `screen_glass` | 空白屏幕（文字由 Unity 显示） | `textures/screen_glass_*` | 0.25 m | 程序生成 |
| `fabric_speaker` | 喇叭网布 | `textures/fabric_speaker_*` | 0.08 m | 程序生成 |
| `fabric_chair` | 办公椅面料 | `textures/fabric_chair_*` | 0.12 m | 程序生成 |
| `carpet_dark` | 第一章吸光地毯 | `textures/carpet_dark_*` | 0.2 m | 程序生成 |
| `paper_white` | 纸面（空白载体） | `textures/paper_white_*` | 0.12 m | 程序生成 |
| `paper_cream` | 旧纸、便签 | `textures/paper_cream_*` | 0.12 m | 程序生成 |
| `kraft_cover` | 牛皮纸封面 | `textures/kraft_cover_*` | 0.12 m | 程序生成 |
| `cardboard` | 背板 | `textures/cardboard_*` | 0.12 m | 程序生成 |
| `cork` | 软木案件板面（规范深棕 #3A2E24） | `textures/cork_*` | 0.4 m | 程序生成 |
| `cotton_white` | 棉签头 | `textures/cotton_white_*` | 0.05 m | 程序生成 |
| `plaster_warm` | 第二章暖灰泥墙（源 texture_wall.jpg 调色到 wall #6A5C4E） | `textures/plaster_warm_*` | 0.06 m | texture_wall.jpg |
| `ceiling_warm` | 第二章顶面 | `textures/ceiling_warm_*` | 2.0 m | 程序生成 |
| `wall_dark` | 第一章哑光深灰蓝墙（源 texture_wall.png 调色到 room-wall） | `textures/wall_dark_*` | 0.06 m | texture_wall.png |
| `floor_dark` | 第一章地面（源 texture_floor.png 调色到 room-dark） | `textures/floor_dark_*` | 0.06 m | texture_floor.png |
| `desk_dark` | 第一章哑光深色桌面（源 texture_desk.png 调色到 desk） | `textures/desk_dark_*` | 0.06 m | texture_desk.png |
| `glass_window` | 窗玻璃（唯一使用透明材质的地方） | `textures/glass_window_*` | 0.25 m | 程序生成 |
| `amber_backlight` | 刻度盘琥珀背光（发光由 Unity 控制） | `textures/amber_backlight_*` | 0.25 m | 程序生成 |
| `led_green` | 指示灯（是否发光由 Unity 控制） | `textures/led_green_*` | 0.1 m | 程序生成 |
| `glow_gold` | 外壳金色自发光（地面刻度、头顶标识） | `textures/glow_gold_*` | 0.25 m | 程序生成 |
| `lamp_shade` | 台灯灯罩（暖色；实际光照由 Unity 灯光实现） | `textures/lamp_shade_*` | 0.25 m | 程序生成 |
| `hall_floor` | 目录厅地面：源 floor_ring.png，0..1 铺满半径 6.5 m 地面 | `textures/hall_floor_*` | 0.06 m | floor_ring.png |
| `hall_dark` | 目录厅远处边界、暗部 | `textures/hall_dark_*` | 2.0 m | 程序生成 |
| `stone_dark` | 目录台、磨光石材 | `textures/stone_dark_*` | 1.2 m | 程序生成 |
| `pillar_body` | 章节光柱书脊本体 | `textures/pillar_body_*` | 0.25 m | 程序生成 |
| `office_wall` | 办公室暖灰白墙面（03 §2.1 office-wall） | `textures/office_wall_*` | 2.0 m | 程序生成 |
| `office_ceiling` | 办公室天花（03 §2.1 office-ceiling） | `textures/office_ceiling_*` | 2.0 m | 程序生成 |
| `office_carpet` | 灰蓝地毯，吸光（03 §2.1 carpet） | `textures/office_carpet_*` | 0.25 m | 程序生成 |
| `office_desk` | 浅色哑光桌面（03 §2.1 desk-top） | `textures/office_desk_*` | 0.06 m | 程序生成 |
| `office_desk_edge` | 桌沿与桌腿（03 §2.1 desk-edge） | `textures/office_desk_edge_*` | 0.06 m | 程序生成 |
| `office_partition` | 工位隔板织物面（03 §2.1 partition） | `textures/office_partition_*` | 0.15 m | 程序生成 |
| `office_partition_frame` | 隔板金属框（03 §2.1 partition-fabric） | `textures/office_partition_frame_*` | 0.06 m | 程序生成 |
| `office_chair` | 办公椅面料（03 §2.1 chair） | `textures/office_chair_*` | 0.12 m | 程序生成 |
| `office_chair_plastic` | 办公椅塑料件（五星脚、扶手） | `textures/office_chair_plastic_*` | 0.06 m | 程序生成 |
| `office_cabinet` | 侧柜 / 打印机 / 茶水台浅灰外壳 | `textures/office_cabinet_*` | 0.06 m | 程序生成 |
| `office_cabinet_dark` | 打印机深色部件、饮水机机身 | `textures/office_cabinet_dark_*` | 0.06 m | 程序生成 |
| `office_bezel` | 显示器边框与支架（03 §2.1 monitor-bezel） | `textures/office_bezel_*` | 0.06 m | 程序生成 |
| `office_mullion` | 落地窗竖梃与窗框（深灰金属） | `textures/office_mullion_*` | 0.05 m | 程序生成 |
| `office_screen` | 屏幕面留白载体（03 §2.3 surface-0）；UI 由 Unity 贴图叠加 | `textures/office_screen_*` | 0.25 m | 程序生成 |
| `office_backdrop` | 窗外城市背景板；Unity 贴四态天色（17:38 / 17:50 / 18:00 / 18:10） | `textures/office_backdrop_*` | 0.25 m | 程序生成 |
| `office_keycap` | 键帽（深灰） | `textures/office_keycap_*` | 0.06 m | 程序生成 |
| `office_ceramic` | 马克杯（白瓷） | `textures/office_ceramic_*` | 0.06 m | 程序生成 |
| `office_badge` | 工牌卡面留白；姓名与工号由 Unity 叠加 | `textures/office_badge_*` | 0.12 m | 程序生成 |
| `office_lanyard` | 工牌挂绳——本章唯一的章节色实体物件 | `textures/office_lanyard_*` | 0.05 m | 程序生成 |
| `office_sticky` | 便签纸面留白 | `textures/office_sticky_*` | 0.12 m | 程序生成 |
| `office_plant_leaf` | 绿植叶片 | `textures/office_plant_leaf_*` | 0.06 m | 程序生成 |
| `office_plant_pot` | 绿植花盆 | `textures/office_plant_pot_*` | 0.06 m | 程序生成 |
| `office_light` | 顶灯发光面（实际光照与 18:00 熄灯由 Unity 控制） | `textures/office_light_*` | 0.25 m | 程序生成 |
| `office_light_frame` | 顶灯边框与吊顶龙骨 | `textures/office_light_frame_*` | 0.05 m | 程序生成 |
| `office_water_jug` | 饮水机水桶（不透明浅蓝，遵守「透明只用于玻璃」规则） | `textures/office_water_jug_*` | 0.25 m | 程序生成 |
| `glow_chapter` | 章节光柱底部光带：白色自发光，由 Unity 按章节色着色（CH.01 echo-cyan #45C4D6 / CH.02 radio-amber #E08A4B） | `textures/glow_chapter_*` | 0.25 m | 程序生成 |
| `ch04_wall` | 办公室墙面（夜间由 Unity 压暗） | `textures/ch04_wall_*` | 2.0 m | 程序生成 |
| `ch04_ceiling` | 办公室天花 | `textures/ch04_ceiling_*` | 2.0 m | 程序生成 |
| `ch04_carpet` | 深灰蓝地毯，吸光 | `textures/ch04_carpet_*` | 0.25 m | 程序生成 |
| `ch04_mullion` | 落地窗竖梃、窗框、玻璃隔断框（深灰金属） | `textures/ch04_mullion_*` | 0.05 m | 程序生成 |
| `ch04_door` | 绘图室门扇与门套 | `textures/ch04_door_*` | 0.06 m | 程序生成 |
| `ch04_backdrop` | 窗外雨夜城市背景板；Unity 贴雨夜街景并叠加航空障碍灯闪烁 | `textures/ch04_backdrop_*` | 0.25 m | 程序生成 |
| `ch04_desk` | 白色防火板桌面（剧本 §1.3「1.6 米长的白色防火板桌」） | `textures/ch04_desk_*` | 0.06 m | 程序生成 |
| `ch04_desk_edge` | 桌沿与桌腿 | `textures/ch04_desk_edge_*` | 0.06 m | 程序生成 |
| `ch04_partition` | 工位隔板织物面 | `textures/ch04_partition_*` | 0.15 m | 程序生成 |
| `ch04_partition_frame` | 隔板金属框、玻璃隔断框 | `textures/ch04_partition_frame_*` | 0.06 m | 程序生成 |
| `ch04_chair` | 办公椅面料 | `textures/ch04_chair_*` | 0.12 m | 程序生成 |
| `ch04_chair_plastic` | 办公椅塑料件（五星脚、扶手） | `textures/ch04_chair_plastic_*` | 0.06 m | 程序生成 |
| `ch04_cabinet` | 侧柜 / 茶水台 / 绘图仪浅灰外壳 | `textures/ch04_cabinet_*` | 0.06 m | 程序生成 |
| `ch04_cabinet_dark` | 抽屉面板、绘图仪深色部件 | `textures/ch04_cabinet_dark_*` | 0.06 m | 程序生成 |
| `ch04_stool_wood` | 周启明工位的旧木凳（坐面磨亮、猫抓痕由 Unity 贴图叠加） | `textures/ch04_stool_wood_*` | 0.4 m | 程序生成 |
| `ch04_bezel` | 显示器边框与支架、主机箱 | `textures/ch04_bezel_*` | 0.06 m | 程序生成 |
| `ch04_screen` | 屏幕面留白载体；CAD / 邮件 / 平台 UI 由 Unity 贴图叠加 | `textures/ch04_screen_*` | 0.25 m | 程序生成 |
| `ch04_keycap` | 机械键盘键帽（磨损由 Unity 贴图叠加） | `textures/ch04_keycap_*` | 0.06 m | 程序生成 |
| `ch04_phone` | 手机机身 | `textures/ch04_phone_*` | 0.06 m | 程序生成 |
| `ch04_ca_lock` | CA 锁（U 盘状电子投标证书） | `textures/ch04_ca_lock_*` | 0.06 m | 程序生成 |
| `ch04_ceramic` | 马克杯 / 招财猫（白瓷） | `textures/ch04_ceramic_*` | 0.06 m | 程序生成 |
| `ch04_red_pen` | 红笔与被咬扁的笔帽——本章唯一实体红色物件 | `textures/ch04_red_pen_*` | 0.06 m | 程序生成 |
| `ch04_ruler` | 比例尺（刻度由 Unity 叠加） | `textures/ch04_ruler_*` | 0.06 m | 程序生成 |
| `ch04_penholder` | 笔筒 | `textures/ch04_penholder_*` | 0.06 m | 程序生成 |
| `ch04_tin` | 润喉糖铁盒 | `textures/ch04_tin_*` | 0.05 m | 程序生成 |
| `ch04_badge` | 2022 年工位牌卡面留白 | `textures/ch04_badge_*` | 0.12 m | 程序生成 |
| `ch04_sticky` | 便利贴纸面留白 | `textures/ch04_sticky_*` | 0.12 m | 程序生成 |
| `ch04_paper` | 图纸 / A3 校样 / 值日表纸面留白 | `textures/ch04_paper_*` | 0.12 m | 程序生成 |
| `ch04_tracing` | 泛黄描图纸 / 1998 年手绘图纸载体 | `textures/ch04_tracing_*` | 0.12 m | 程序生成 |
| `ch04_card` | 1:50 白色卡纸模型（图书馆主体、院墙、石铺地） | `textures/ch04_card_*` | 0.12 m | 程序生成 |
| `ch04_card_tree` | 纸做的朴树（模型） | `textures/ch04_card_tree_*` | 0.1 m | 程序生成 |
| `ch04_book` | 《外部空间设计》书皮 | `textures/ch04_book_*` | 0.06 m | 程序生成 |
| `ch04_dry_leaf` | 干枯的朴树叶子 | `textures/ch04_dry_leaf_*` | 0.06 m | 程序生成 |
| `ch04_suit` | 罗敏的深灰西装外套 | `textures/ch04_suit_*` | 0.08 m | 程序生成 |
| `ch04_hoodie` | 林可椅背上的灰色连帽衫 | `textures/ch04_hoodie_*` | 0.08 m | 程序生成 |
| `ch04_fridge` | 茶水间冰箱 | `textures/ch04_fridge_*` | 0.06 m | 程序生成 |
| `ch04_pillbox` | 胃药盒 | `textures/ch04_pillbox_*` | 0.06 m | 程序生成 |
| `ch04_desk_lamp` | 工位台灯发光面（暖黄主光，实际强度由 Unity 控制） | `textures/ch04_desk_lamp_*` | 0.25 m | 程序生成 |
| `ch04_lamp_body` | 台灯灯臂与灯罩外壳 | `textures/ch04_lamp_body_*` | 0.06 m | 程序生成 |
| `ch04_emergency` | 开放办公区应急灯（低亮度绿色） | `textures/ch04_emergency_*` | 0.25 m | 程序生成 |
| `ch04_cold_light` | 绘图室冷白灯（门缝漏光） | `textures/ch04_cold_light_*` | 0.25 m | 程序生成 |
| `ch04_plotter_lamp` | 绘图仪黄灯（卡纸时闪烁，由 Unity 控制） | `textures/ch04_plotter_lamp_*` | 0.25 m | 程序生成 |

Unity 侧建议：BaseColor → Albedo；Normal → Normal Map（OpenGL）；`_MetallicSmoothness` → Metallic（Standard/URP 直接可用，R=金属度、A=光滑度）；`_AO` → Occlusion；`_Emission` → Emission。

## 4. 预制体清单

### ch04_office　CH.04《第七版》办公室场景与道具

| 预制体 | 尺寸 (X×Y×Z, m) | 三角面 | 材质 | 实例 | 活动件 | 空节点 | 碰撞体 | 校验 |
|---|---|---|---|---|---|---|---|---|
| `CH04_AcrylicBox` | 0.240 × 0.200 × 0.063 | 1020 | 1 | 1 | 0 | 0 | 1 | 通过 |
| `CH04_ArchModel` | 0.620 × 0.460 × 0.144 | 4028 | 2 | 1 | 0 | 3 | 2 | 通过 |
| `CH04_CALock` | 0.055 × 0.018 × 0.009 | 124 | 3 | 1 | 0 | 0 | 0 | 通过 |
| `CH04_CeilingLightOff` | 0.600 × 0.600 × 0.040 | 60 | 2 | 8 | 0 | 0 | 0 | 通过 |
| `CH04_Chair` | 0.646 × 0.774 × 1.175 | 1584 | 3 | 1 | 1 | 0 | 0 | 通过 |
| `CH04_CityBackdrop` | 1.884 × 16.009 × 6.500 | 36 | 1 | 1 | 0 | 0 | 0 | 通过 |
| `CH04_DeskLamp` | 0.160 × 0.287 × 0.468 | 780 | 2 | 1 | 3 | 1 | 0 | 通过 |
| `CH04_DeskSmallItems` | 0.358 × 0.205 × 0.165 | 964 | 7 | 1 | 0 | 0 | 0 | 通过 |
| `CH04_EmergencyLight` | 0.280 × 0.064 × 0.120 | 24 | 2 | 2 | 0 | 1 | 0 | 通过 |
| `CH04_EmptyWorkstation` | 1.400 × 0.872 × 1.178 | 1628 | 7 | 8 | 0 | 1 | 2 | 通过 |
| `CH04_Keyboard` | 0.360 × 0.130 × 0.035 | 3872 | 2 | 1 | 0 | 0 | 0 | 通过 |
| `CH04_LinDesk` | 1.600 × 0.800 × 0.740 | 712 | 3 | 1 | 0 | 1 | 0 | 通过 |
| `CH04_LuckyCat` | 0.110 × 0.085 × 0.144 | 1288 | 2 | 1 | 0 | 0 | 0 | 通过 |
| `CH04_LuoOffice` | 3.200 × 3.000 × 2.600 | 3280 | 12 | 1 | 1 | 2 | 8 | 通过 |
| `CH04_Monitor` | 0.613 × 0.200 × 0.504 | 284 | 2 | 1 | 0 | 0 | 0 | 通过 |
| `CH04_Mouse` | 0.065 × 0.115 × 0.038 | 238 | 2 | 1 | 0 | 0 | 0 | 通过 |
| `CH04_Mug` | 0.101 × 0.082 × 0.095 | 564 | 1 | 1 | 0 | 0 | 0 | 通过 |
| `CH04_OfficeShell` | 12.800 × 16.800 × 3.240 | 1656 | 7 | 1 | 1 | 21 | 6 | 通过 |
| `CH04_PC` | 0.200 × 0.493 × 0.420 | 352 | 5 | 1 | 0 | 0 | 0 | 通过 |
| `CH04_Pantry` | 1.860 × 0.655 × 1.750 | 960 | 6 | 1 | 0 | 2 | 1 | 通过 |
| `CH04_PhoneOnCharger` | 0.160 × 0.100 × 0.021 | 164 | 3 | 1 | 0 | 1 | 0 | 通过 |
| `CH04_PlotRoomInterior` | 2.600 × 2.400 × 2.840 | 144 | 5 | 1 | 0 | 2 | 0 | 通过 |
| `CH04_PlotRoomProps` | 1.400 × 0.800 × 0.920 | 476 | 5 | 1 | 0 | 0 | 1 | 通过 |
| `CH04_Plotter` | 1.300 × 0.853 × 1.102 | 704 | 5 | 1 | 0 | 3 | 1 | 通过 |
| `CH04_StickyNote` | 0.076 × 0.076 × 0.009 | 192 | 1 | 1 | 0 | 0 | 0 | 通过 |
| `CH04_Stool` | 0.340 × 0.416 × 0.460 | 866 | 3 | 1 | 0 | 0 | 1 | 通过 |
| `CH04_WindowWall` | 0.350 × 14.030 × 3.200 | 204 | 5 | 1 | 0 | 3 | 0 | 通过 |
| `CH04_WorkBadge` | 0.086 × 0.056 × 0.007 | 100 | 2 | 1 | 0 | 0 | 0 | 通过 |
| `CH04_ZhouDesk` | 1.600 × 0.800 × 0.823 | 628 | 6 | 1 | 0 | 1 | 2 | 通过 |

## 5. 实现方需注意

- **坐标轴换算**：manifest 里活动件的 axis 用的是 Blender 源文件坐标——Blender X → Unity X，Blender Y → Unity -Z，Blender Z → Unity Y。例如「绕正面法线旋转」在 Blender 里写 Y，在 Unity 里就是 -Z。
- **显示面 UV**：对象名含 Panel / Screen / Page / Card / Sheet / Label / Display / TopUI / Dial / TapeDoor / Status 的网格，UV 已按 0..1 铺满自身包围盒，可直接贴对应设计稿（CH.04 的显示器屏面 `Panel` 即属此类）；其余网格是按米平铺的材质贴图。
- **CH.04 的朝向约定与本管线默认相反**：林可工位组（CH04_LinDesk 等）与绘图仪/建筑模型组按「玩家在 −Y 侧、左手边 = −X」建模，与 §2 的默认（正面 +Y、左手 +X）相反。剧本未规定划痕侧与招财猫缺耳侧，因此不重建，**合摆时用实例级绕 Z 旋转摆正朝向**。
- **显示器**：CH04_Monitor 的屏幕对象名为 `Panel`，屏幕法线朝 −Y；左屏（CAD）与右屏（邮件 / 投标平台）各用一个实例。
- **绘图室门扇**：`Pivot_PlotRoomDoor` 的 12° 微开已烘进网格，对象本身的旋转仍为 0。
- **材质数**：CH04_LuoOffice 用 12 个材质，超出任务书的 ≤6，原因是任务书自身点名了 12 种材质；详见该 prefab 的 `budget_note`。
- **建筑模型与亚克力盒**：CH04_AcrylicBox 罩在 CH04_ArchModel 的 `Socket_Courtyard` 上，重叠关系只在几何上成立，**未在 Unity 中做穿模验证**。
- **玻璃材质**：`glass_window` 在 EEVEE 预览里偏乳白，Unity 侧需自行调透明度 / 反射。

## 6. 未验证 / 需真机确认

- 本目录的校验为：尺寸、面数、材质、层级、节点名、缩放/旋转、碰撞体数量，以及 FBX / GLB 往返导入一致性。
- **未在 Unity 中实际导入验证**（本机未安装 Unity）；法线朝向、材质球在 Unity 中的最终表现需实现方导入后确认。
- 预览图为 EEVEE 渲染，用于核对造型与配色，不代表实机光照。
