# 字体子集说明

运行时使用 `Assets/Resources/Fonts/NotoSansSC-VF.ttf` 的子集字体，以减小 WebGL 数据包。

完整字体体积约 17MB，不提交到仓库。若界面新增了当前项目未使用过的汉字/符号，请：

1. 从 https://fonts.google.com/noto/specimen/Noto+Sans+SC 下载 `NotoSansSC[wght].ttf`；
2. 放到 `tools/fonts/NotoSansSC-VF.full.ttf`；
3. 运行 `python tools/subset-font.py`（需要 `fonttools`）；
4. 重新构建 WebGL。

脚本会扫描 `Assets` 中的脚本和序列化文本，生成新的子集字体并校验字符覆盖率。