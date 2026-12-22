import os, re, sys
from fontTools.ttLib import TTFont
from fontTools import subset

root = os.path.abspath(os.path.join(os.path.dirname(__file__), '..'))
assets = os.path.join(root, 'Assets')
source_font = os.path.join(root, 'tools', 'fonts', 'NotoSansSC-VF.full.ttf')
output_font = os.path.join(root, 'Assets', 'Resources', 'Fonts', 'NotoSansSC-VF.ttf')
chars_file = os.path.join(root, 'tools', 'fonts', 'used-characters.txt')

exts = {'.cs', '.prefab', '.unity', '.asset', '.json', '.html', '.txt'}
chars = set(chr(i) for i in range(32, 127))
chars.update('，。！？：；、“”‘’（）《》【】「」·—…→×＋－%')
for base, dirs, files in os.walk(assets):
    dirs[:] = [d for d in dirs if d not in ('Library', 'Temp', 'Logs', 'obj')]
    for name in files:
        if os.path.splitext(name)[1].lower() not in exts:
            continue
        path = os.path.join(base, name)
        try:
            text = open(path, 'r', encoding='utf-8').read()
        except UnicodeDecodeError:
            continue
        text = re.sub(r'\\u([0-9a-fA-F]{4})', lambda m: chr(int(m.group(1), 16)), text)
        chars.update(ch for ch in text if ord(ch) >= 32)

ordered = ''.join(sorted(chars))
open(chars_file, 'w', encoding='utf-8', newline='').write(ordered)
font = TTFont(source_font)
original_cmap = font.getBestCmap()
missing = sorted(ch for ch in chars if ord(ch) not in original_cmap)
print('requested_chars=', len(chars))
print('source_glyphs=', len(font.getGlyphOrder()))
print('source_size=', os.path.getsize(source_font))
print('missing_in_source=', ''.join(missing))

options = subset.Options()
options.layout_features = ['*']
options.name_IDs = ['*']
options.name_legacy = True
options.name_languages = ['*']
options.notdef_glyph = True
options.notdef_outline = True
options.recommended_glyphs = True
options.glyph_names = True
subsetter = subset.Subsetter(options=options)
subsetter.populate(text=ordered)
subsetter.subset(font)
font.save(output_font)
print('subset_size=', os.path.getsize(output_font))
out = TTFont(output_font)
cmap = out.getBestCmap()
missing_out = sorted(ch for ch in chars if ord(ch) not in cmap)
print('subset_glyphs=', len(out.getGlyphOrder()))
print('missing_in_subset=', ''.join(missing_out))