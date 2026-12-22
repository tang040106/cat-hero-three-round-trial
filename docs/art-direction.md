# 《猫咪英雄·三回合试炼》美术方向

## 当前有效方向

- 已确认画风：**日系二次元 / 日系卡牌插画 / 赛璐璐上色**。
- 旧“中式民俗志怪像素风”已作为历史原型移出运行资源目录。
- 主生图工具：**Dreamina 4.7（即梦官方 CLI）**。
- 当前 UI 配色：深靛蓝、亮金、高对比浅色文字，以配合日系奇幻卡牌插画；文字保留深色阴影和较高对比度。

## 已接入正式资源

- `cat_guardian_anime.png`：橘猫重甲坦克，256×256，RGBA
- `cat_shadow_anime.png`：黑猫敏捷刺客，256×256，RGBA
- `cat_priest_anime.png`：白猫治疗祭司，256×256，RGBA
- `boss_rat_king_anime.png`：机械化鼠王 Boss，256×256，RGBA
- `bg_anime_arena.jpg`：日系奇幻战斗背景，1280×720，RGB
- `card_frame_anime.png`：日系卡牌空卡框，512×683，RGBA；中心透明，代码中增加深色不透明底板保证文字可读

Unity 导入：Sprite、Bilinear、Alpha Transparency、Uncompressed。角色与 Boss 由用户完成透明通道处理。

## 生成记录

- 风格板：`docs/art-preview/anime-cel-styleboard-dreamina47-pass1.png`
- 候选总览：`docs/art-preview/dreamina-anime-v47-assets/contact-sheet.png`
- 生成记录：`docs/art-preview/dreamina-anime-v47-assets/records.md`
- 4.7 风格板记录：`docs/art-preview/dreamina-anime-v47-pass1/record.md`
- 5.0 测试记录：`docs/art-preview/dreamina-anime-pass1/record.md`
- 当前账号剩余积分：95（累计已消耗 10 积分）

## 验证结果

- `docs/screenshots/anime-integrated-desktop.png`
- `docs/screenshots/anime-integrated-mobile.png`
- 桌面 `1280×720` 鼠标操作与手机 `390×844` 触摸操作均通过
- 无 4xx/5xx，无 JavaScript 异常
- 核心玩法与 20 局模拟仍通过：13 胜，胜率 65.0%，平均 8.70 回合

## 下一步

1. 补齐日系二次元的火、风、水、物理、治疗、能量图标。
2. 角色动画、受击/治疗/元素战斗特效与音效。
3. 公网部署后的 4G 手机、横竖屏人工视觉检查。
4. 如需继续提升角色精度，再以当前三猫与 Boss 为参考做定向细化。
## 卡牌放大与全局粗体（2026-12-21 用户反馈）

- 全局 UI 文字强制使用粗体（`FontStyle.Bold`），保留深色阴影与高对比配色。
- 卡牌区域重新分配垂直空间：桌面初始 5 张手牌约 180×240（原约 138×184），手机竖屏约 174×232（原约 122×162）。
- 卡面标题/类型行/说明文字字号提高到约 16/11/12 级别（按实际分辨率与 DPI 适配）。
- 桌面与手机触摸交互再次通过；新截图：`docs/screenshots/anime-cards-scale-desktop.png`、`docs/screenshots/anime-cards-scale-mobile.png`。
## 简约化方向（2026-12-21 用户反馈）

- 用户认为当前 `docs/art-preview/dreamina-anime-v47-assets` 的六张日系资产过于浮夸。
- 已用 Dreamina 4.7 重新生成 1 张简约版风格板：`docs/art-preview/anime-minimal-styleboard-dreamina47-pass1.png`
- 方向：低装饰、低饱和但清晰、干净赛璐璐线稿、大面积留白、柔和纯色/轻微渐变背景，减少光晕、金属花纹和夸张特效。
- 本次消耗 1 积分，当前剩余 94 积分。
- 状态：待用户确认简约方向；确认前不重新生成六张正式资产，也不替换现有游戏内资源。
## 更正：仅重做卡牌边框（2026-12-21）

- 用户澄清：要求简约化并重新出图的是**卡牌边框图**，不是整套角色画风。
- 之前生成的 `docs/art-preview/anime-minimal-styleboard-dreamina47-pass1.png` 四角色简约风格板属于误生成，不用于替换现有三猫、鼠王或背景。
- 已使用 Dreamina 4.7 的 `image2image`（参考当前卡框）生成简约卡框：`docs/art-preview/card-frame-minimal-dreamina47-pass1.png`
- 输出 1728×2304，3:4，2K；本次消耗 1 积分，当前剩余 93 积分。
- 状态：待用户确认简约卡框；确认后再处理透明通道并替换 Unity 当前卡框。
## 极简卡框 Pass 2（2026-12-21）

- 用户进一步明确：极简卡框只需要“一圈很细的边框 + 顶部中央一颗宝石镶嵌 + 深色空白中心”。
- 已忘掉上一版卡框提示词，改用 Dreamina 4.7 `text2image` 从零生成：`docs/art-preview/card-frame-simple-dreamina47-pass2.png`
- 尺寸 1728×2304，3:4，2K；本次消耗 1 积分，当前剩余 92 积分。
- 上一版 `card-frame-minimal-dreamina47-pass1.png` 仍不够简约，降级为历史。
- 状态：待用户确认；尚未替换当前 Unity 卡框。
## 极简卡框已接入（2026-12-21）

- 用户已对 `docs/art-preview/card-frame-simple-dreamina47-pass2.png` 完成透明通道处理：外部透明、中心不透明。
- 已缩放导出为 `Assets/Resources/Art/card_frame_anime.png`（512×683 RGBA，覆盖旧卡框）。
- 手牌逻辑已改为：透明点击底板 + 极简卡框子图层；不再用深色方块填满透明外边距，中心仍不透明保证文字可读。
- 当前游戏仍使用原三猫、机械鼠王、背景，仅替换卡框。
- 桌面/手机触摸验收通过，新截图：`docs/screenshots/anime-simple-frame-desktop.png`、`docs/screenshots/anime-simple-frame-mobile.png`。
## 卡牌文字安全区修正（2026-12-21）

- 用户反馈极简卡框接入后文字跑出边框且字号偏小。
- 实测卡框深蓝空白内部安全矩形约为 `x 19.2%–80.8%`、`y 11.2%–91.2%`。
- 卡牌文字布局改为内框安全区：左右约 20.5%–79.5%，上 12.5%，下 10%；标题、类型/目标、说明全部限制在内框内部。
- 卡面字号提升到约 20/12/15（标题/类型/说明），继续使用全局粗体与深色阴影。
- 桌面/手机触摸验收通过；新截图：`docs/screenshots/anime-cardtext-fixed-desktop.png`、`docs/screenshots/anime-cardtext-fixed-mobile.png`。
## 战场布局与出牌演出（2026-12-21）

- 桌面横屏：三只己方猫英雄在左侧居中成组，Boss 在右侧居中，手牌位于下方居中；日志夹在战场与手牌之间。
- 手机竖屏：左侧竖排三猫、右侧竖排 Boss，手牌仍居中位于下方。
- 出牌时，卡牌从手牌位置飞向战场中央，经过缩放/旋转/抛物线移动后淡出。
- 己方效果（护盾/治疗）在己方阵营前方生成绿色系飘字；敌方效果（伤害）在 Boss 阵营前方生成红色系飘字，并上浮淡出。
- 动画期间短暂锁定输入，防止重复出牌；动画结束后恢复正常操作。
- 桌面/手机交互通过，截图：`docs/screenshots/anime-arena-layout-desktop.png`、`docs/screenshots/anime-arena-enemy-effect.png`、`docs/screenshots/anime-arena-ally-effect.png`、`docs/screenshots/anime-arena-layout-mobile.png`。
## 3.8 布局与拖拽出牌（2026-12-22）

- 以 PDF 3.8 Figure 1 为准：顶部 Boss/回合信息栏；左侧三猫纵向列表；中央 Boss 主面板；右侧 Boss 意图区与战斗日志；底部左侧能量区、中央手牌、右侧结束回合。
- 手机竖屏适配：左侧三猫纵向排列，右侧为 Boss + Boss 意图 + 日志，底部手牌居中，能量/翻页/结束回合在底部控制条。
- 卡牌左上角显示费用数字，下面垫 `Assets/Resources/Art/energy_cost_base.png`（Dreamina 4.7 生成，128×128 圆角徽章）。
- 卡牌仅名称按元素染色：物理白色、火橙色、风青绿色、水蓝色、自然/治疗绿色；类型与描述保持中性色。
- 出牌改为拖拽：伤害/治疗牌拖到战场区域松手；护盾牌必须拖到具体猫英雄面板上松手；拖回或无效释放会取消。
- 出牌时卡牌从释放点飞向战场中央，再在己方/敌方阵前播放效果飘字。
- 伤害飘字明确显示：顺克 ×1.5、同属性 ×1.0、逆克 ×0.75、物理无克制 ×1.0，以及最终伤害数值。
- 回合制保持 PDF 3.2：玩家回合内可出多张牌，结束回合后 Boss 行动一次。
- 桌面/手机拖拽验收通过；截图：`docs/screenshots/anime-38-layout-desktop.png`、`anime-38-fire-effect.png`、`anime-38-heal-effect.png`、`anime-38-physical-effect.png`、`anime-38-layout-mobile.png`。
