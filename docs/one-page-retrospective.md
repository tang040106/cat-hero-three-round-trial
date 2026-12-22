# 《猫咪英雄·三回合试炼》一页复盘

## 项目结果

- 公网体验：https://tang040106.github.io/cat-hero-three-round-trial/
- 源码仓库：https://github.com/tang040106/cat-hero-three-round-trial
- 公网构建：Unity WebGL + Brotli / Decompression Fallback，约 7.67MB
- 20 局混合策略模拟：12 胜 / 60.0%，平均 9.40 回合，平均剩余血量 26.60
- 纯攻击回归：2/20 胜（10.0%）；默认种子下纯攻击第 6 回合失败
- 纯防守/治疗回归：0 胜，未形成另一条单一解
- 公网实测：桌面约 5.72 秒、手机约 7.48 秒进入游戏；桌面拖拽与手机触摸均通过

## 最难的点

1. **数值平衡与单一解排查**  
   旧版本虽然 20 局混合策略胜率是 65%，但补测发现纯攻击策略在 20 局和 1000 局样本中都能 100% 获胜，不符合 PDF 3.9“攻守奶要有取舍”。最终通过把 Boss 调为 280 血 / 60 普攻 / 75 重击，恢复 4 张防御/治疗牌并提高盾奶效率，把混合策略稳定在 60% 左右，同时让默认种子纯攻击在第 6 回合失败。  
   关键经验：只看一条预设策略的胜率不够，必须单独检验“只打攻击”“只防守”这类极端策略。

2. **手调预制体与运行时刷新的一致性**  
   最初运行时仍动态生成布局，浏览器刷新与 Unity 中的手调预制体不一致。最终改为实例化 `Assets/Prefabs/BattleUI.prefab`，运行时只刷新文本、图片、按钮和牌槽内容；桌面预制体保持为用户手动调整版本。移动端使用独立预制体，并新增 Expand + 居中 ContentRoot，解决短屏手机越界和横竖屏切换问题。

3. **Unity WebGL 公网部署**  
   直接双击 `index.html` 会被 `file://` 安全策略拦截；GitHub Pages 又不能自定义 `Content-Encoding`。最终采用 Brotli + Decompression Fallback、字体按用字子集化（17.77MB → 249KB）、GitHub Pages 轻入口页 + jsDelivr 不可变 commit 资源地址，解决了加载失败和国内访问慢的问题。

## 部署踩坑

- `file://` 打开 Unity WebGL 无法加载同级 `.data/.wasm` 文件，必须使用 HTTP/HTTPS。
- Gzip/GitHub Pages 响应头不匹配会导致 `framework.js` 解析失败；开启 Decompression Fallback 后不再依赖自定义响应头。
- GitHub Pages 直接承载大体积构建在部分网络下非常慢；入口页保留在 GitHub Pages，重资源走 jsDelivr CDN。
- jsDelivr 的 `@branch` 地址有缓存延迟；部署入口页改为固定到不可变 commit hash。
- 手机真实浏览器高度小于 390×844 时固定画布会裁切底部分页按钮；改为 `CanvasScaler Expand` + 居中 `ContentRoot`。
- 运行中旋转屏幕不会自动换预制体；现在跨过横竖屏断点会自动重建桌面/移动预制体。

## 下一步

1. 继续观察 7 天公网稳定性和真实手机 4G 现场加载时间。
2. 在不让纯攻击回归通过的前提下，把平均回合数从 9.40 压回 6–8 回合。
3. 补齐日系元素/能量图标、角色动画、战斗打击反馈与音效。
4. 提交前按 `CAT-DEMO_姓名_YYYYMMDD` 生成最终提交包，并通过 BOSS 站内提交链接与附件。