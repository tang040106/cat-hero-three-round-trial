# AI 工作流说明

## 工具与分工

- **Codex / AI 助手**：核心规则与 UI 脚本、模拟与回归测试、WebGL 构建脚本、预制体生成器、部署脚本与文档整理。
- **Dreamina 4.7（即梦官方 CLI）**：日系二次元角色、Boss、背景、卡框和费用底图生成。
- **用户手工**：画风方向确认、角色/卡框透明通道处理、桌面 `BattleUI.prefab` 手动布局调整、验收反馈与最终确认。
- **Unity 2022.3.62f3c1**：WebGL 工程、场景、组件绑定与最终构建。
- **Playwright + Edge**：公网页面加载、拖拽/触摸、横竖屏切换、截图与录制验证。
- **Python fontTools**：按项目实际用字做 Noto Sans SC 子集化。
- **ffmpeg（剪映自带）**：将浏览器录制视频转码为 H.264 MP4。

## 项目时间与净投入

- 开发跨度：2026-12-21 16:39 至 2026-12-22，约 27 小时。
- 净投入：未逐分钟精确计时；按会话、构建与文件时间戳估算约 20 小时。
- 提交前可由提交者按自己的真实记录补充最终净投入。

## 关键提示词（摘录）

完整原文与提交 ID 见 `docs/art-preview/`。

1. 日系赛璐璐风格板（Dreamina 4.7，text2image）：  
   > 日系二次元卡牌游戏角色设定稿，赛璐璐上色，清晰干净的线稿，统一的日系奇幻卡牌美术风格，高质量游戏卡牌插画。画面包含三位猫英雄和一位机械鼠王Boss……无文字，无水印，不要像素风，不要中式民俗，不要3D写实，不要低分辨率。

2. 极简卡框 Pass 2（Dreamina 4.7，text2image）：  
   > 3:4竖版日系二次元卡牌游戏卡牌边框，极简设计。只包含一圈很细的浅金色与蓝白色细边框，顶部中央一颗单一宝石镶嵌，中央大面积深色空白区域用于叠加文字……不要浮夸，不要华丽，不要复杂边框。

3. 费用能量底图（Dreamina 4.7，text2image）：  
   > 日系二次元卡牌游戏能量费用图标底图，一个简洁的蓝金色宝石水晶徽章，正面居中，扁平赛璐璐上色，清晰干净线稿，高对比，正方形构图，纯深蓝背景，无数字，无文字，无水印。

4. 机械鼠王 Boss 卡面（Dreamina 4.7，image2image）：  
   > 仅提取并重绘参考图中的机械化鼠王Boss，制作独立1:1角色头像卡面。正面半身构图，机械鼠王、金属装甲、红色能量眼、金色机械构件、威压感，日系二次元卡牌游戏插画……不要文字，不要水印，不要像素风，不要中式民俗，不要3D写实。

## 模块清单与归属

| 模块 | 文件 | 归属 |
| --- | --- | --- |
| 核心数据与战斗规则 | `Assets/Scripts/Core/GameTypes.cs`、`GameDatabase.cs`、`BattleEngine.cs` | AI 协助自写 |
| 20 局模拟与平衡回归 | `Assets/Scripts/Core/BattleSimulation.cs`、`Assets/Editor/ProjectValidation.cs` | AI 协助自写 |
| 游戏 UI 与拖拽/动画 | `Assets/Scripts/UI/*.cs` | AI 协助自写 |
| 桌面/移动预制体 | `Assets/Prefabs/BattleUI.prefab`、`BattleUI_Mobile.prefab`，编辑器生成器 | 生成器 AI 自写；桌面手动布局由用户调整 |
| WebGL 构建与部署 | `WebGLProjectSetup.cs`、`tools/serve-webgl.js`、`tools/deploy-github-pages.ps1` | AI 协助自写 |
| 正式美术 | `Assets/Resources/Art/` | Dreamina 4.7 生成；用户透明通道处理与确认 |
| 字体子集 | `tools/subset-font.py`、`Assets/Resources/Fonts/NotoSansSC-VF.ttf` | AI 协助生成；Noto OFL 字体 |

## 真实失败案例与修复

1. **Codixel 颜色参数误用**：`P.col()` 传入 `#RRGGBB` 导致预览纯黑。通过像素统计定位，改用 RGB 适配器后修复。
2. **WebGL 本地打开失败**：`file://` 触发了 `Unable to parse Build/WebGL.framework.js`；改为本地 HTTP 服务器，并最终切换到 Brotli + Decompression Fallback + GitHub Pages/jsDelivr。
3. **纯攻击必胜**：旧数值下纯攻击 20/20、1000/1000 胜；通过 Boss/牌库/盾奶重调，并增加 `RunAttackOnly` 回归，纯攻击降为 20 局 2 胜，默认种子失败。
4. **Boss 意图与伤害播报错位**：重击播报时意图面板提前显示下一回合普攻，造成“显示打最高生命却打到黑猫/白猫”的假象；改为播报结束后再刷新下一回合意图，并直接显示目标猫名。
5. **移动端短屏裁切/旋转残留**：固定 390×844 布局在短屏裁切分页按钮，运行中旋转不换预制体；改为 Expand + ContentRoot，并增加运行时预制体切换。
6. **ResultPanel 父节点遮挡卡牌**：早期可点击区域被不可见面板遮挡；通过 CDP 点击扫描定位并修正层级。

## 验收证据

- 20 局混合模拟与逐局记录：`docs/simulation-results.md`
- 纯攻击失败截图：`docs/screenshots/balance-attack-only-defeat.png`
- 手机短屏与横竖屏验证记录：见 README 与长期验收记录
- 公网演示视频：[播放页](https://tang040106.github.io/cat-hero-three-round-trial/demo.html) / [MP4 直链](https://cdn.jsdelivr.net/gh/tang040106/cat-hero-three-round-trial@f75b5d357e551de804abac89444c4a8f63fd63fe/docs/demo/cathero-demo.mp4)（3 分 45 秒，960×540，H.264）