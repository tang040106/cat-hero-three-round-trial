# 猫咪英雄 · 三回合试炼

Unity WebGL 单局回合制卡牌 Demo。本项目按 `HR-REC-CAT-2026-DEMO-01 v1.0` 的必要条件推进，当前画风变更：用户已选择日系卡牌插画 / 赛璐璐，并明确仅卡牌边框过于浮夸、需要简约化；极简卡框已接入，三猫、鼠王与背景保持当前版本。现有“中式民俗志怪”像素美术保留为历史原型。核心玩法与 WebGL 桌面/手机交互验证继续有效。

## 1. 在线体验

- 在线体验：https://tang040106.github.io/cat-hero-three-round-trial/
- 源码仓库：https://github.com/tang040106/cat-hero-three-round-trial
- 构建产物：`Builds/WebGL/`

公网入口由 GitHub Pages 承载轻量 HTML，WebGL/CSS 重资源从 jsDelivr CDN 加载；Unity 构建使用 **Brotli + Decompression Fallback**，不依赖服务器自定义 `Content-Encoding` 响应头。正式字体已按项目用字做子集化（约 249KB），当前 WebGL 构建总大小约 7.67MB。

## 2. 本地运行

### 打开 Unity 工程

- 编辑器：Unity `2022.3.62f3c1`
- WebGL Build Support：已安装
- 主场景：`Assets/Scenes/Main.unity`
- 当前活动构建目标：`WebGL`

### 运行 WebGL 构建

由于构建使用 Gzip，`WebGL.data.gz`、`WebGL.framework.js.gz`、`WebGL.wasm.gz` 必须以 `Content-Encoding: gzip` 提供。项目自带本地静态服务器会自动设置正确响应头：

```powershell
node tools/serve-webgl.js 8080
```

然后打开：`http://127.0.0.1:8080/`

### 重新构建

Unity 菜单或批处理均可。当前编辑器脚本入口：

- 初始化项目/模板：`WebGLProjectSetup.Setup`
- WebGL 构建：`WebGLProjectSetup.BuildSmokeTest`
- 20 局模拟与核心不变量检查：`ProjectValidation.RunSimulation`

## 3. 玩法规则

- 队伍：橘猫战士（坦克，80 HP）、黑猫刺客（输出，60 HP）、白猫祭司（治疗，60 HP）对抗机关鼠王（风属性）。
- 回合：每回合 3 能量，不累积；起手 5 张，之后每回合抽 2；手牌上限 8，超出爆掉最右一张；最多 10 回合。
- 卡牌：费用 0–3，保留伤害、护盾、治疗、元素、抽牌/连击五类体验。
- 元素：火 → 风 → 水 → 火；克制 1.5×、逆克 0.75×、同属性 1.0×；倍率只作用于伤害牌。
- Boss 意图：普攻 → 蓄力 → 重击循环；玩家行动前可见，Boss 行动后刷新。意图面板会直接显示目标猫名；敌方攻击播报结束前保持本次意图，播报结束后才切到下一回合意图。
- 连击：同一回合从第 3 张伤害牌起，每张伤害牌 +5。
- 胜负：Boss 血量 ≤0 胜利；三猫全倒或第 10 回合结束 Boss 仍存活失败。
- 结算与重开：结算显示回合、剩余血量、造成/承受伤害与胜负；重开重置全部状态并沿用同一固定种子。

## 4. 数值表

当前实现采用以下经 20 局模拟调整后的平衡参数：

| 项目 | 当前值 | 文档基线 |
| --- | ---: | ---: |
| Boss 血量 | 280 | 260 |
| Boss 普攻 | 60 | 20 |
| Boss 蓄力后重击 | 75 | 45 |
| 我方总血 | 200 | 200 |
| 牌库 | 12 张 | 12 张 |

当前 12 张牌库：

| 卡牌 | 数量 | 费用 | 元素 | 效果 |
| --- | ---: | ---: | --- | --- |
| 爪击 | 4 | 1 | 物理 | 12 伤害 |
| 铁尾防御 | 2 | 1 | 物理 | 26 护盾，上限 30 |
| 火焰爪 | 2 | 2 | 火 | 18 伤害，燃烧 3×2 |
| 风刃 | 1 | 1 | 风 | 10 伤害，抽 1 |
| 水幕 | 1 | 1 | 水 | 22 护盾，清除目标燃烧 |
| 治愈呼噜 | 1 | 1 | 自然 | 治疗最低血猫 24，祭司存活 +2 |
| 喵神降临 | 1 | 3 | 火 | 30 伤害，目标燃烧时 +10 |

调整理由与逐局记录见 [docs/simulation-results.md](docs/simulation-results.md)。当前 20 局结果：12 胜、胜率 60.0%、平均 9.40 回合、平均剩余血量 26.60。纯攻击回归测试 2/20 胜（10.0%），默认种子下纯攻击第 6 回合失败。

## 5. 部署说明

1. 当前公网入口：https://tang040106.github.io/cat-hero-three-round-trial/
2. `gh-pages` 分支根目录存放 `.nojekyll` 与 WebGL 静态文件；其中 `index.html` 只承载入口页，`Build/` 与 `TemplateData/` 通过 jsDelivr 的不可变 commit 地址加载：
   `https://cdn.jsdelivr.net/gh/tang040106/cat-hero-three-round-trial@<gh-pages-build-commit>/`
3. 当前最终 WebGL 构建使用 Brotli 压缩 + Unity Decompression Fallback，输出为 `.unityweb` 文件，不要求 GitHub Pages 配置自定义响应头；本地 `tools/serve-webgl.js` 仍可直接预览 `Builds/WebGL/`。
4. 更新公网版本：
   ```powershell
   powershell -ExecutionPolicy Bypass -File tools\deploy-github-pages.ps1
   ```
   脚本会先推送构建提交，再用该提交的不可变哈希重写入口页，避免 jsDelivr 分支缓存延迟。
5. 修改界面文案后，如出现新汉字/符号，请先按 `tools/fonts/README.md` 重新生成字体子集，再构建 WebGL。
6. 7 天稳定性与真实手机 4G 现场验收仍需在提交前继续观察。
## 6. AI 工作流

最终提交前必须由提交者补充并确认真实的：

- 3–5 条关键提示词原文或脱敏截图；
- AI 生成 / 手改 / 自写模块清单；
- 一个真实失败案例（问题、发现方式、修复）；
- 工具、环节与总耗时。

当前可核实的开发记录：

- 核心规则、UI、自动化与美术整合在 AI 协助下完成；提交者必须能解释、修改并现场复现。
- 生图 skill 评估：`codixel` 仅适合像素美术；`imagegen` 能力上适配但当前缺少内置 `image_gen` 工具且无 `OPENAI_API_KEY`；最终切换为已安装并登录的 `dreamina-cli`。
- 美术生成记录：Dreamina 5.0 测试 1 张（3 积分），Dreamina 4.7 风格板 1 张（1 积分），Dreamina 4.7 角色/背景/卡框候选 6 张（6 积分）；用户自行处理透明通道后，项目完成缩放、导入与 UI 替换。所有任务记录与提示词保存在 `docs/art-preview/`。
- 真实问题 1：WebGL 模板缺少 `TemplateData/style.css` 且默认服务器未给 `.gz` 设置 `Content-Encoding: gzip`，产生 404/加载失败；已通过响应式模板与 `tools/serve-webgl.js` 修复。
- 真实问题 2：Codixel 的 `P.col()` 误传 `#RRGGBB` 导致预览纯黑；通过像素统计定位后改用 RGB 适配器。
- 真实问题 3：`ResultPanel` 父节点错误导致卡牌上半区被不可见面板遮挡；通过 CDP 点击扫描定位，修正后桌面/手机点击通过。
- 真实问题 4：旧数值下“只打攻击牌”在 20 局与 1000 局样本中都能近乎全胜，不符合 PDF 3.9 的攻守奶取舍要求；已重调 Boss/盾奶/牌库数值，并新增纯攻击策略 20 局及默认种子回归校验。\n- 当前自动化验收覆盖：核心不变量、重开归零、混合策略 20 局、纯攻击策略 20 局、默认种子纯攻击失败、桌面鼠标出牌/Boss/结束回合、手机触摸、无 4xx/5xx、无 JavaScript 异常。

## 7. 素材来源与授权

| 素材 | 用途 | 来源/工具 | 授权/说明 | 链接 |
| --- | --- | --- | --- | --- |
| Noto Sans SC Variable Font | 中文 UI 字体 | Google Noto Project | SIL Open Font License 1.1 | https://fonts.google.com/noto/specimen/Noto+Sans+SC |
| 日系二次元三猫、机械鼠王、背景、卡框（6 张正式图） | Unity 正式 UI 美术 | Dreamina 4.7（即梦官方 CLI）+ 用户透明通道处理 + 项目缩放导出 | 生成工具服务条款；项目原创生成，不含第三方 IP | https://dreamina.jianying.com/ |
| 旧中式民俗像素美术 | 历史原型，不再进入运行包 | Codixel（`mankidev/codixel`） | MIT；已从 `Assets/Resources/Art` 移除 | https://github.com/mankidev/codixel |

- 正式资源目录：`Assets/Resources/Art/`
  - `cat_guardian_anime.png` 256×256
  - `cat_shadow_anime.png` 256×256
  - `cat_priest_anime.png` 256×256
  - `boss_rat_king_anime.png` 256×256
  - `bg_anime_arena.jpg` 1280×720
  - `card_frame_anime.png` 512×683
- 日系总览：`docs/art-preview/dreamina-anime-v47-assets/contact-sheet.png`
- 日系生成记录：`docs/art-preview/dreamina-anime-v47-assets/records.md`、`docs/art-preview/dreamina-anime-v47-pass1/record.md`
- 日系整合截图：`docs/screenshots/anime-integrated-desktop.png`、`docs/screenshots/anime-integrated-mobile.png`
- 所有资源在 Unity 中使用 Sprite / Bilinear / Alpha Transparency；未使用项目未公开素材或第三方角色/IP。

## 8. 已知问题

- 布局已按 PDF 3.8 Figure 1 重构：顶部信息栏、左侧三猫、中央 Boss、右侧意图/日志、底部能量/手牌/结束回合；卡牌改为拖拽出牌，费用显示为左上角数字+能量底图，名称按元素染色，伤害飘字区分顺克/同属性/逆克/无克制。详见 `docs/art-direction.md` 与 `docs/screenshots/anime-38-*.png`。
- 已按反馈放大卡牌并全局加粗文字：桌面初始手牌约 180×240，手机约 174×232；新截图见 `docs/screenshots/anime-cards-scale-desktop.png`、`docs/screenshots/anime-cards-scale-mobile.png`。
- 已根据用户反馈增大字号、提亮文字并增加阴影；日系版使用深蓝底、亮金强调和高对比文字，桌面/手机交互通过。
- 卡牌文字已限制在极简卡框内部安全区，标题/类型/说明字号提升到约 20/12/15；新截图见 `docs/screenshots/anime-cardtext-fixed-desktop.png`、`docs/screenshots/anime-cardtext-fixed-mobile.png`。
- 极简卡框 Pass 2 已接入（512×683 RGBA，透明外边距 + 不透明中心）；新截图见 `docs/screenshots/anime-simple-frame-desktop.png`、`docs/screenshots/anime-simple-frame-mobile.png`。
- 当前尚未补齐日系二次元的元素/能量图标，旧像素图标已移除；卡片目前主要依赖文字说明元素与费用。
- 已完成公网 HTTPS 部署；7 天稳定性观察与真实手机 4G 现场检查仍需继续确认。
- 尚未录制 3–5 分钟演示视频、一页复盘与最终 AI 证据包。
- 当前尚无角色动画、战斗特效与音效。
- 当前混合策略平均 9.40 回合，高于文档 6–8 回合目标但未超过 10 回合上限；这是修复“纯攻击必胜”后的取舍结果，后续可在不恢复攻击单一解的前提下继续压缩节奏。
- 不做抽卡养成、存档、账号、多人、联网、排行榜、支付、广告与埋点，这是需求边界，不是遗漏。

## 预制体驱动 UI（2026-12-22）

- 运行时固定布局不再由 `BuildLayout()` 动态生成，而是实例化 `Assets/Prefabs/BattleUI.prefab`，浏览刷新结果与 Unity 手调预制体一致。
- 桌面预制体 `Assets/Prefabs/BattleUI.prefab` 是用户手动调整后的最终布局来源；不要运行 `Tools/CatHero/Rebuild BattleUI Prefab`，除非明确希望覆盖这些手动修改。
- 移动端使用独立 `Assets/Prefabs/BattleUI_Mobile.prefab`（设计基准 390×844，每页 2 张手牌，带上页/下页按钮），由 `Assets/Resources/BattleUiPrefabReference.asset` 引用；运行时只刷新预制体节点内容，不重建固定布局。\n- 移动预制体使用 `CanvasScaler Expand` + 居中 `ContentRoot`，短屏手机会整体等比缩放，不会把分页按钮和卡牌底部裁出屏幕；运行中横竖屏跨过断点时自动在桌面/移动预制体间切换。
- 桌面 1280×720 与 1920×1080、移动 390×844/390×700/360×640/360×800 的分页、卡牌边界与触摸拖拽均已验证，无 4xx/5xx 或 JS 异常。