const fs = require('fs');
const path = require('path');
const codexHome = process.env.CODEX_HOME || path.join(process.env.USERPROFILE || process.env.HOME || '', '.codex');
const P = require(path.join(codexHome, 'skills', 'codixel', 'core', 'pixel.js'));

const rawCol = P.col.bind(P);
P.col = (value) => {
  if (typeof value === 'string' && /^#[0-9a-fA-F]{6}$/.test(value)) {
    return rawCol([
      parseInt(value.slice(1, 3), 16),
      parseInt(value.slice(3, 5), 16),
      parseInt(value.slice(5, 7), 16)
    ]);
  }
  return rawCol(value);
};
const projectRoot = path.resolve(__dirname, '..', '..');
const outDir = path.join(projectRoot, 'docs', 'art-preview');
fs.mkdirSync(outDir, { recursive: true });

const K = {
  ink: '#08090C',
  ink2: '#111015',
  indigo: '#182033',
  indigo2: '#28344C',
  paper: '#E8D9B8',
  paperHi: '#F8EAC9',
  paperSh: '#ADA084',
  red: '#C84632',
  redHi: '#ED7253',
  redLo: '#6F2224',
  gold: '#D2AD58',
  goldHi: '#F4D98A',
  goldLo: '#8B692F',
  goldDark: '#4A3518',
  jade: '#3F917D',
  jadeHi: '#84CFAF',
  jadeLo: '#1E544D',
  lantern: '#F2A44A',
  flame: '#FFD77D',
  wood: '#5D3A2A',
  woodHi: '#8A5A3C',
  woodLo: '#2F1D1B',
  bone: '#DAD1BC',
  purple: '#5B3B78',
  purpleLo: '#2B2141'
};

const c = hex => P.col(hex);

function finish(buf, lit, shade) {
  let b = P.smoothEdge(buf);
  b = P.cleanup(b, { tol: 18, keepLone: false });
  b = P.smoothEdge(b);
  let out = P.selout(b, lit, shade, { dir: [-1, -1] });
  out = P.smoothEdge(out);
  out = P.cleanup(out, { tol: 18, keepLone: false });
  return out;
}

function guardianCat() {
  const b = new P.Buf(32, 32);
  const base = '#CE8A38', light = '#EDB75F', shade = '#7D3D29', dark = '#2A1818';
  // tall mask-like ears
  b.poly([[3, 14], [6, 1], [14, 11]], base);
  b.poly([[18, 11], [26, 1], [29, 14]], base);
  b.blob(16, 16, 9.5, base, 1, 0, 0.9);
  b.blob(20, 21, 8, shade, 1, 0, 0.68);
  b.blob(13, 14, 7.5, base, 1, 0, 0.9);
  b.blob(11, 10, 3, light, 1, 0, 0.76);
  // red inner ears
  b.poly([[5, 10], [7, 4], [11, 9]], K.redLo);
  b.poly([[21, 9], [25, 4], [27, 10]], K.redLo);
  // old-gold door-god brow band
  b.rect(8, 12, 24, 15, K.goldLo);
  b.rect(9, 12, 23, 14, K.gold);
  b.rect(11, 12, 15, 13, K.goldHi);
  // paper talisman on forehead
  b.rect(14, 5, 18, 13, K.paper);
  b.rect(15, 6, 17, 12, K.red);
  b.rect(15, 8, 17, 9, K.redLo);
  b.rect(15, 11, 17, 12, K.redLo);
  // hollow mask eyes, asymmetric pupils
  b.rect(9, 15, 13, 20, K.ink);
  b.rect(19, 15, 23, 20, K.ink);
  b.rect(10, 16, 13, 18, K.goldHi);
  b.rect(20, 16, 23, 18, K.goldHi);
  b.rect(11, 16, 12, 17, K.red);
  b.rect(20, 16, 21, 18, K.red);
  // fanged mouth
  b.rect(15, 20, 17, 21, K.redLo);
  b.rect(12, 22, 20, 24, K.ink2);
  b.rect(13, 22, 14, 26, K.paperHi);
  b.rect(19, 22, 20, 26, K.paperHi);
  b.rect(15, 23, 17, 24, K.red);
  // hanging paper strips
  b.rect(2, 14, 4, 25, K.paper);
  b.rect(2, 17, 4, 18, K.red);
  b.rect(2, 21, 4, 22, K.red);
  b.rect(28, 14, 30, 25, K.paper);
  b.rect(28, 17, 30, 18, K.red);
  b.rect(28, 21, 30, 22, K.red);
  // old-gold armor
  b.rect(9, 24, 23, 32, K.goldLo);
  b.rect(10, 25, 22, 30, K.gold);
  b.rect(11, 25, 17, 28, K.goldHi);
  b.rect(13, 29, 19, 32, K.redLo);
  b.rect(14, 30, 18, 31, K.redHi);
  // talisman shield with old-gold rim
  b.rect(2, 17, 10, 31, K.goldLo);
  b.rect(3, 18, 9, 30, K.gold);
  b.rect(4, 19, 8, 29, K.paper);
  b.rect(5, 21, 7, 28, K.red);
  b.rect(4, 23, 8, 24, K.red);
  b.rect(4, 26, 8, 27, K.red);
  return finish(b, '#9C6B2A', '#281515');
}

function shadowCat() {
  const b = new P.Buf(32, 32);
  const base = '#23243A', light = '#555A7D', shade = '#11121F';
  // thin sharp paper-cut ears
  b.poly([[4, 15], [6, 1], [14, 11]], base);
  b.poly([[18, 11], [26, 1], [28, 15]], base);
  b.blob(16, 16, 9.5, base, 1, 0, 0.9);
  b.blob(20, 21, 8, shade, 1, 0, 0.68);
  b.blob(13, 14, 7.5, base, 1, 0, 0.9);
  b.poly([[6, 17], [9, 27], [16, 29], [23, 27], [26, 17]], base);
  b.poly([[5, 10], [7, 4], [11, 9]], K.goldDark);
  b.poly([[21, 9], [25, 4], [27, 10]], K.goldDark);
  // hollow eye sockets
  b.rect(8, 14, 14, 20, K.ink);
  b.rect(18, 14, 24, 20, K.ink);
  b.rect(9, 15, 13, 18, K.goldHi);
  b.rect(19, 16, 23, 18, K.goldHi);
  b.rect(10, 16, 11, 18, K.red);
  b.rect(22, 16, 23, 17, K.red);
  // stitched red mouth with paper fang
  b.rect(12, 22, 20, 23, K.redLo);
  b.rect(14, 22, 15, 25, K.paperHi);
  b.rect(18, 22, 19, 25, K.paperHi);
  b.rect(16, 23, 17, 24, K.red);
  // talisman strips behind ears
  b.rect(2, 15, 4, 26, K.paper);
  b.rect(2, 18, 4, 19, K.red);
  b.rect(2, 22, 4, 23, K.red);
  b.rect(28, 15, 30, 26, K.paper);
  b.rect(28, 18, 30, 19, K.red);
  b.rect(28, 22, 30, 23, K.red);
  // old-gold cursed scarf and bell
  b.rect(8, 24, 24, 27, K.goldDark);
  b.rect(9, 24, 23, 26, K.goldLo);
  b.rect(13, 25, 19, 27, K.gold);
  b.rect(15, 26, 17, 29, K.red);
  // dark paper body
  b.rect(11, 27, 21, 32, K.ink2);
  b.rect(13, 27, 18, 31, K.indigo);
  // twin paper-cut blades with gold spines
  b.poly([[2, 14], [6, 17], [5, 31], [2, 29]], K.indigo2);
  b.rect(4, 16, 5, 27, K.gold);
  b.poly([[30, 14], [26, 17], [27, 31], [30, 29]], K.indigo2);
  b.rect(27, 16, 28, 27, K.gold);
  return finish(b, '#8B692F', '#090A12');
}

function priestCat() {
  const b = new P.Buf(32, 32);
  const base = '#DFD3B8', light = '#F8EAC9', shade = '#A6977F', dark = '#4A444C';
  // elongated ritual ears
  b.poly([[4, 14], [6, 1], [14, 11]], base);
  b.poly([[18, 11], [26, 1], [28, 14]], base);
  b.blob(16, 16, 9.5, base, 1, 0, 0.9);
  b.blob(20, 21, 8, shade, 1, 0, 0.68);
  b.blob(13, 14, 7.5, base, 1, 0, 0.9);
  b.blob(11, 10, 3, light, 1, 0, 0.76);
  // gold Nuo headdress horns
  b.poly([[6, 10], [8, 3], [12, 9]], K.goldLo);
  b.poly([[20, 9], [24, 3], [26, 10]], K.goldLo);
  b.rect(12, 7, 20, 11, K.goldDark);
  b.rect(13, 8, 19, 10, K.gold);
  b.rect(16, 8, 17, 10, K.red);
  // cracked porcelain eye sockets: one jade, one hollow
  b.rect(8, 14, 14, 20, K.ink);
  b.rect(18, 14, 24, 20, K.ink);
  b.rect(9, 15, 13, 19, K.jadeHi);
  b.rect(10, 16, 11, 18, K.ink);
  b.rect(20, 16, 22, 18, K.goldHi);
  b.rect(21, 16, 22, 17, K.red);
  b.rect(13, 12, 14, 16, K.goldDark);
  b.rect(18, 19, 19, 22, K.goldDark);
  // red split grin and paper fangs
  b.rect(11, 22, 21, 23, K.redLo);
  b.rect(12, 23, 20, 24, K.red);
  b.rect(14, 22, 15, 26, K.paperHi);
  b.rect(18, 22, 19, 26, K.paperHi);
  b.rect(16, 23, 17, 25, K.redLo);
  // hanging gold-backed paper strips
  b.rect(2, 15, 4, 26, K.goldLo);
  b.rect(2, 16, 3, 24, K.paper);
  b.rect(2, 19, 4, 20, K.red);
  b.rect(28, 15, 30, 26, K.goldLo);
  b.rect(28, 16, 29, 24, K.paper);
  b.rect(28, 19, 30, 20, K.red);
  // old-gold robe with jade sash
  b.rect(9, 25, 23, 32, K.goldDark);
  b.rect(10, 25, 22, 30, K.gold);
  b.rect(11, 25, 16, 28, K.goldHi);
  b.rect(13, 29, 19, 31, K.jadeLo);
  b.rect(15, 29, 17, 32, K.jade);
  // gourd staff
  b.rect(27, 18, 29, 31, K.goldLo);
  b.blob(28, 13, 4, K.gold, 1, 0, 1.1);
  b.blob(28, 13, 2.5, K.red, 1, 0, 1);
  b.rect(27, 12, 28, 13, K.paperHi);
  return finish(b, '#A98740', '#3B343A');
}

function ratKing() {
  const b = new P.Buf(48, 48);
  const wood = '#6B4130', woodHi = '#A26A47', iron = '#434957', ironHi = '#8791A6', dark = '#1A1720';
  // paper ears with gold inner rings
  b.blob(12, 14, 9, K.paperSh, 1, 0, 1);
  b.blob(36, 14, 9, K.paperSh, 1, 0, 1);
  b.blob(12, 14, 6, K.goldLo, 1, 0, 1);
  b.blob(36, 14, 6, K.goldLo, 1, 0, 1);
  b.blob(12, 14, 3, K.redLo, 1, 0, 1);
  b.blob(36, 14, 3, K.redLo, 1, 0, 1);
  // gold mechanism crown
  b.poly([[15, 8], [18, 2], [22, 8], [24, 1], [27, 8], [32, 3], [32, 12], [15, 12]], K.goldLo);
  b.rect(17, 9, 31, 13, K.gold);
  b.rect(20, 8, 24, 12, K.goldHi);
  b.rect(27, 8, 30, 12, K.goldHi);
  // wooden body
  b.blob(24, 25, 16, wood, 1, 0, 0.94);
  b.blob(28, 31, 13, K.woodLo, 1, 0, 0.78);
  b.blob(20, 22, 13, wood, 1, 0, 0.94);
  b.blob(16, 16, 5, woodHi, 1, 0, 0.78);
  // talisman mask on forehead
  b.rect(21, 11, 27, 24, K.paper);
  b.rect(22, 12, 26, 23, K.paperHi);
  b.rect(23, 13, 25, 22, K.red);
  b.rect(22, 16, 26, 17, K.red);
  b.rect(22, 19, 26, 20, K.red);
  // lantern eyes
  b.rect(13, 20, 21, 25, dark);
  b.rect(27, 20, 35, 25, dark);
  b.rect(15, 21, 20, 24, K.red);
  b.rect(28, 21, 33, 24, K.red);
  b.rect(16, 21, 18, 22, K.flame);
  b.rect(29, 21, 31, 22, K.flame);
  // iron snout and teeth
  b.rect(19, 28, 29, 35, iron);
  b.rect(21, 29, 27, 33, ironHi);
  b.rect(23, 29, 25, 33, K.redLo);
  b.rect(23, 30, 24, 32, K.redHi);
  b.rect(20, 36, 23, 40, K.bone);
  b.rect(25, 36, 28, 40, K.bone);
  b.rect(23, 39, 26, 41, K.bone);
  // gold chest bell
  b.rect(13, 41, 35, 47, K.ink2);
  b.ring(24, 44, 5, 2, K.gold, 1, 0.75);
  b.rect(23, 41, 25, 47, K.goldHi);
  b.rect(18, 42, 20, 46, K.goldLo);
  b.rect(28, 42, 30, 46, K.goldLo);
  // wind and talisman streamers
  b.line(4, 30, 10, 28, K.gold, 2);
  b.line(4, 36, 11, 34, K.goldLo, 2);
  b.line(38, 30, 44, 28, K.gold, 2);
  b.line(37, 36, 44, 34, K.goldLo, 2);
  return finish(b, '#8B692F', '#160F16');
}

function fireIcon() {
  const b = new P.Buf(16, 16);
  const ember = '#42151D', outlineDark = '#260B12';
  b.poly([[8, 1], [12, 6], [13, 10], [11, 14], [8, 15], [5, 14], [3, 10], [4, 6], [6, 9]], ember);
  b.poly([[8, 4], [10, 8], [11, 11], [9, 14], [7, 14], [5, 11], [6, 9], [8, 11]], K.redLo);
  b.poly([[8, 7], [10, 10], [10, 13], [8, 15], [6, 12]], K.red);
  b.poly([[8, 9], [9, 11], [9, 14], [7, 14], [7, 12]], K.lantern);
  b.rect(8, 4, 9, 8, K.flame);
  return finish(b, K.goldHi, outlineDark);
}

function windIcon() {
  const b = new P.Buf(16, 16);
  b.poly([[2, 4], [7, 2], [12, 4], [9, 6], [5, 6]], K.goldLo);
  b.line(4, 7, 12, 6, K.jade, 2);
  b.line(11, 6, 14, 8, K.jadeHi, 2);
  b.line(2, 10, 10, 9, K.gold, 2);
  b.line(9, 9, 13, 11, K.jade, 2);
  b.line(4, 13, 10, 12, K.jadeLo, 2);
  return finish(b, K.goldHi, K.jadeLo);
}

function waterIcon() {
  const b = new P.Buf(16, 16);
  b.poly([[8, 1], [12, 7], [13, 11], [11, 14], [8, 15], [5, 14], [3, 11], [4, 7]], K.indigo);
  b.blob(8, 10, 4.5, K.jadeLo, 1, 0, 1.1);
  b.blob(7, 9, 2.2, K.jade, 1, 0, 1);
  b.rect(4, 12, 5, 14, K.indigo2);
  b.rect(11, 11, 12, 13, K.indigo2);
  return finish(b, K.goldHi, '#0A0D14');
}

function physicalIcon() {
  const b = new P.Buf(16, 16);
  b.blob(8, 8, 6, K.goldLo, 1, 0, 1);
  b.blob(8, 8, 4.5, K.gold, 1, 0, 1);
  b.rect(6, 6, 10, 10, K.ink2);
  b.rect(7, 7, 9, 9, K.paperSh);
  b.rect(3, 7, 4, 9, K.ink2);
  b.rect(12, 7, 13, 9, K.ink2);
  b.rect(7, 3, 9, 4, K.ink2);
  b.rect(7, 12, 9, 13, K.ink2);
  return finish(b, K.goldHi, K.goldDark);
}

function healIcon() {
  const b = new P.Buf(16, 16);
  b.blob(8, 10.5, 5, K.goldLo, 1, 0, 1.05);
  b.blob(8, 10, 4, K.gold, 1, 0, 1.05);
  b.blob(8, 5, 2.7, K.goldLo, 1, 0, 1);
  b.blob(8, 5, 1.8, K.goldHi, 1, 0, 1);
  b.rect(6, 11, 10, 12, K.red);
  b.rect(7, 8, 9, 9, K.goldDark);
  b.poly([[9, 3], [13, 1], [14, 4], [11, 5]], K.jade);
  return finish(b, K.goldHi, K.goldDark);
}

function energyIcon() {
  const b = new P.Buf(16, 16);
  b.poly([[9, 1], [3, 8], [7, 8], [5, 15], [13, 6], [9, 6]], K.goldLo);
  b.poly([[9, 3], [5, 7], [8, 7], [7, 12], [11, 6], [9, 6]], K.goldHi);
  b.rect(7, 8, 8, 12, K.red);
  return finish(b, K.goldHi, '#5A3F18');
}

function backdrop() {
  const b = new P.Buf(160, 90);
  const pal = ['#07080B', '#0E0D12', '#171318', '#211C1A', '#2C251C', '#3B301F'].map(c);
  b.field((x, y) => {
    const v = 1 - y / 68 + (P.noise(x * 0.035, y * 0.05) - 0.5) * 0.06;
    return P.clamp(v, 0.02, 0.98);
  }, pal, 0.22);
  // warm ink roof silhouette with old-gold trim
  b.poly([[8, 57], [26, 44], [54, 50], [80, 39], [106, 50], [134, 44], [152, 57], [152, 63], [8, 63]], '#0B0B10');
  b.poly([[8, 57], [4, 51], [18, 55], [26, 44], [31, 51]], K.goldLo);
  b.poly([[152, 57], [156, 51], [142, 55], [134, 44], [129, 51]], K.goldLo);
  b.line(24, 48, 136, 48, K.goldLo, 2);
  b.line(31, 52, 129, 52, K.goldDark, 2);
  // lintel and pillars with gold bands
  b.rect(22, 55, 138, 61, K.woodLo);
  b.rect(24, 56, 136, 59, K.goldDark);
  b.rect(26, 61, 33, 83, K.goldDark);
  b.rect(28, 62, 31, 81, K.goldLo);
  b.rect(127, 61, 134, 83, K.goldDark);
  b.rect(129, 62, 132, 81, K.goldLo);
  for (const y of [68, 76]) {
    b.rect(26, y, 33, y + 2, K.gold);
    b.rect(127, y, 134, y + 2, K.gold);
  }
  // gold paper talismans
  for (const x of [48, 78, 108]) {
    b.rect(x, 61, x + 6, 74, K.gold);
    b.rect(x + 1, 62, x + 5, 73, K.paper);
    b.rect(x + 2, 63, x + 4, 72, K.red);
    b.rect(x + 1, 66, x + 5, 67, K.red);
    b.rect(x + 1, 70, x + 5, 71, K.red);
  }
  // warm gold lanterns, red frames
  for (const x of [15, 145]) {
    b.rect(x, 57, x + 2, 62, K.ink2);
    b.blob(x + 1, 66, 6, K.redLo, 1, 0, 1.25);
    b.blob(x + 1, 66, 4.5, K.lantern, 1, 0, 1.2);
    b.blob(x + 1, 65, 2.2, K.flame, 1, 0, 1.2);
    b.rect(x - 1, 72, x + 3, 73, K.gold);
    b.rect(x, 73, x + 2, 78, K.redLo);
  }
  // dark stone floor with gold dust
  b.rect(0, 68, 160, 90, '#0A0B0E');
  b.rect(0, 68, 160, 71, K.goldDark);
  b.rect(0, 71, 160, 73, '#211B16');
  for (let y = 77; y < 90; y += 7) b.rect(0, y, 160, y + 1, '#2A231B');
  const vp = [80, 68];
  for (const fx of [-48, -16, 16, 48, 80, 112, 144, 176, 208]) b.line(vp[0], vp[1], fx, 90, '#201B15', 1);
  // pale-gold mist and scattered paper money
  b.rect(0, 74, 160, 76, '#2B251C');
  b.rect(18, 80, 62, 82, '#31291D');
  b.rect(94, 82, 146, 84, '#2F271C');
  for (const [x, y] of [[36,77],[70,84],[112,78],[142,86],[20,87]]) {
    b.rect(x, y, x + 3, y + 1, K.goldLo);
    b.rect(x + 1, y - 1, x + 2, y + 2, K.goldHi);
  }
  return b;
}

function cardFrame() {
  const b = new P.Buf(64, 84);
  b.rect(0, 0, 64, 84, K.ink);
  b.rect(3, 3, 61, 81, K.goldDark);
  b.rect(5, 5, 59, 79, K.ink2);
  // old-gold header band, red seal
  b.rect(6, 6, 58, 15, K.goldLo);
  b.rect(7, 7, 57, 13, K.gold);
  b.rect(8, 8, 25, 11, K.goldHi);
  // dark writing field
  b.rect(10, 19, 54, 73, '#1A1D2A');
  b.rect(12, 21, 52, 71, '#10131C');
  // frame corners
  b.rect(3, 3, 12, 5, K.goldHi);
  b.rect(3, 3, 5, 12, K.goldHi);
  b.rect(52, 3, 61, 5, K.goldHi);
  b.rect(59, 3, 61, 12, K.goldHi);
  b.rect(3, 79, 12, 81, K.goldHi);
  b.rect(3, 72, 5, 81, K.goldHi);
  b.rect(52, 79, 61, 81, K.goldHi);
  b.rect(59, 72, 61, 81, K.goldHi);
  // cinnabar paper seal
  b.rect(28, 5, 36, 16, K.paper);
  b.rect(30, 7, 34, 14, K.red);
  b.rect(31, 9, 33, 12, K.redLo);
  b.rect(31, 10, 33, 11, K.goldHi);
  // paper side strips
  b.rect(7, 22, 9, 64, K.paperSh);
  b.rect(55, 22, 57, 64, K.paperSh);
  return b;
}

function paletteStrip() {
  const entries = [
    ['INK', K.ink], ['WOD', K.woodLo], ['GLD', K.gold], ['GLH', K.goldHi],
    ['PAP', K.paper], ['RED', K.red], ['JAD', K.jade]
  ];
  const b = new P.Buf(entries.length * 24, 34);
  for (let i = 0; i < entries.length; i++) {
    const [label, color] = entries[i];
    b.rect(i * 24 + 1, 1, i * 24 + 21, 21, color);
    P.text(b, i * 24 + 3, 24, label, K.paper, 1);
  }
  return b;
}

function lineup(sprites) {
  const b = new P.Buf(160, 56);
  b.rect(0, 0, 160, 56, K.ink);
  b.rect(0, 38, 160, 56, K.goldDark);
  b.sprite(sprites.guardian, 4, 4);
  b.sprite(sprites.shadow, 43, 4);
  b.sprite(sprites.priest, 82, 4);
  b.sprite(sprites.boss, 116, 1);
  const icons = [sprites.fire, sprites.wind, sprites.water, sprites.physical, sprites.heal, sprites.energy];
  icons.forEach((icon, i) => b.sprite(icon, 8 + i * 25, 39));
  return b;
}

const sprites = {
  guardian: guardianCat(),
  shadow: shadowCat(),
  priest: priestCat(),
  boss: ratKing(),
  fire: fireIcon(),
  wind: windIcon(),
  water: waterIcon(),
  physical: physicalIcon(),
  heal: healIcon(),
  energy: energyIcon()
};
const bg = backdrop();
const card = cardFrame();
const pal = paletteStrip();
const oneX = lineup(sprites);

console.log('FOLK_PASS2_STATS');
for (const [name, buf] of Object.entries(sprites)) {
  const edge = P.edgeCheck(buf);
  const colors = P.colorCount(buf);
  const maxShare = colors.length ? colors[0].share : 1;
  console.log(name, `${buf.w}x${buf.h}`,
    `nubs=${edge.nubs.length}`, `strips=${edge.strips.length}`, `holes=${edge.holes.length}`,
    `colors=${colors.length}`, `maxShare=${maxShare.toFixed(2)}`);
  if (edge.nubs.length || edge.strips.length || edge.holes.length) console.log('  EDGE_DETAIL', JSON.stringify(edge));
}

const items = [
  { buf: sprites.guardian, label: 'GUARDIAN CAT - EERIE', scale: 4 },
  { buf: sprites.shadow, label: 'SHADOW CAT - EERIE', scale: 4 },
  { buf: sprites.priest, label: 'NUO PRIEST - EERIE', scale: 4 },
  { buf: sprites.boss, label: 'MECHANISM RAT KING', scale: 4 },
  { buf: sprites.fire, label: 'FIRE', scale: 4 },
  { buf: sprites.wind, label: 'WIND', scale: 4 },
  { buf: sprites.water, label: 'WATER', scale: 4 },
  { buf: sprites.physical, label: 'PHYSICAL', scale: 4 },
  { buf: sprites.heal, label: 'HEAL', scale: 4 },
  { buf: sprites.energy, label: 'ENERGY', scale: 4 },
  { buf: bg, label: 'NIGHT OPERA STAGE - OLD GOLD', scale: 2 },
  { buf: card, label: 'OLD GOLD TALISMAN FRAME', scale: 3 },
  { buf: pal, label: 'OLD GOLD PALETTE', scale: 2 },
  { buf: oneX, label: '1X LINEUP (SHOWN 2X)', scale: 2 }
];

const gameArtDir = path.join(projectRoot, 'Assets', 'Resources', 'Art');
fs.mkdirSync(gameArtDir, { recursive: true });
const gameAssets = {
  'cat_guardian.png': sprites.guardian,
  'cat_shadow.png': sprites.shadow,
  'cat_priest.png': sprites.priest,
  'boss_rat_king.png': sprites.boss,
  'icon_fire.png': sprites.fire,
  'icon_wind.png': sprites.wind,
  'icon_water.png': sprites.water,
  'icon_physical.png': sprites.physical,
  'icon_heal.png': sprites.heal,
  'icon_energy.png': sprites.energy,
  'bg_night_opera.png': bg,
  'card_frame_gold.png': card
};
for (const [fileName, buf] of Object.entries(gameAssets)) {
  P.save(buf, path.join(gameArtDir, fileName));
}
console.log('GAME_ART_EXPORTED=' + Object.keys(gameAssets).length + ' dir=' + gameArtDir);
const sheet = P.sheet(items, { cols: 4, gap: 14, bg: [42, 37, 31], check: [[62, 54, 45], [52, 46, 39]], ink: [244, 217, 138] });
const sheetPath = path.join(outDir, 'folk-pass2.png');
const lineupPath = path.join(outDir, 'folk-pass2-lineup-1x.png');
P.save(sheet, sheetPath);
P.save(oneX, lineupPath);
console.log('PREVIEW_SHEET=' + sheetPath);
console.log('LINEUP_1X=' + lineupPath);