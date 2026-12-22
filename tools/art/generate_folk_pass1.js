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
  ink: '#090C10',
  ink2: '#121017',
  indigo: '#17243A',
  indigo2: '#243957',
  indigo3: '#31506E',
  paper: '#E6D8B8',
  paperHi: '#F7EBCD',
  paperSh: '#A89A7E',
  gray: '#77766E',
  red: '#C84632',
  redHi: '#EE7354',
  redLo: '#6F2224',
  gold: '#C7A456',
  goldHi: '#F0D58A',
  goldLo: '#81642F',
  jade: '#3B8F7C',
  jadeHi: '#7EC8A8',
  jadeLo: '#1F534D',
  lantern: '#F2A44A',
  flame: '#FFD37A',
  wood: '#5D3A2A',
  woodHi: '#8A5A3C',
  woodLo: '#2F1D1B',
  bone: '#D9D2C0',
  purple: '#5B3B78',
  purpleLo: '#2D2144'
};

const c = hex => P.col(hex);

function cleanOutline(buf, lit, shade) {
  let b = P.smoothEdge(buf);
  b = P.cleanup(b, { tol: 18, keepLone: false });
  b = P.smoothEdge(b);
  let out = P.selout(b, lit, shade, { dir: [-1, -1] });
  out = P.smoothEdge(out);
  out = P.cleanup(out, { tol: 18, keepLone: false });
  return out;
}

function orangeGuardian() {
  const b = new P.Buf(32, 32);
  const base = '#D9873C', light = '#F4BE68', shade = '#91462B', dark = '#4F251F';
  // rounded ear silhouette
  b.poly([[5, 12], [8, 2], [14, 10]], base);
  b.poly([[18, 10], [24, 2], [27, 12]], base);
  b.blob(16, 15, 10, base, 1, 0, 0.92);
  b.blob(20, 20, 8, shade, 1, 0, 0.72);
  b.blob(13, 13, 8, base, 1, 0, 0.92);
  b.blob(11, 10, 3, light, 1, 0, 0.78);
  // paper inner ears and forehead stripes
  b.poly([[7, 10], [8, 4], [12, 9]], K.red);
  b.poly([[20, 9], [24, 4], [25, 10]], K.red);
  b.rect(15, 7, 17, 12, dark);
  b.rect(12, 8, 14, 11, dark);
  b.rect(18, 8, 20, 11, dark);
  // eyes, nose, mouth
  b.rect(10, 14, 13, 18, K.ink);
  b.rect(19, 14, 22, 18, K.ink);
  b.rect(11, 15, 13, 17, K.goldHi);
  b.rect(20, 15, 22, 17, K.goldHi);
  b.rect(15, 19, 17, 20, K.redHi);
  b.rect(14, 21, 15, 22, dark);
  b.rect(16, 22, 17, 23, dark);
  b.rect(17, 21, 18, 22, dark);
  // red door-god armor
  b.rect(9, 23, 23, 31, K.redLo);
  b.rect(10, 24, 22, 29, K.red);
  b.rect(12, 24, 17, 27, K.redHi);
  b.rect(14, 27, 18, 30, K.goldLo);
  b.rect(15, 28, 17, 29, K.goldHi);
  // talisman shield
  b.rect(2, 16, 10, 29, K.goldLo);
  b.rect(3, 17, 9, 28, K.paper);
  b.rect(5, 19, 7, 26, K.red);
  b.rect(4, 21, 8, 22, K.red);
  b.rect(4, 24, 8, 25, K.red);
  return cleanOutline(b, '#B45B2E', '#3B1B18');
}

function paperShadowAssassin() {
  const b = new P.Buf(32, 32);
  const base = '#202238', light = '#5B5D82', shade = '#101222';
  // angular paper-cut ears
  b.poly([[5, 13], [7, 2], [14, 10]], base);
  b.poly([[18, 10], [25, 2], [27, 13]], base);
  b.blob(16, 15, 10, base, 1, 0, 0.92);
  b.blob(20, 20, 8, shade, 1, 0, 0.72);
  b.blob(13, 13, 8, base, 1, 0, 0.92);
  b.poly([[7, 10], [8, 5], [12, 9]], K.purpleLo);
  b.poly([[20, 9], [24, 5], [25, 10]], K.purpleLo);
  // sharp gold eyes and red cord
  b.rect(10, 14, 13, 18, K.ink);
  b.rect(19, 14, 22, 18, K.ink);
  b.rect(11, 14, 13, 16, K.goldHi);
  b.rect(20, 15, 22, 17, K.goldHi);
  b.rect(11, 15, 12, 16, K.paperHi);
  b.rect(20, 16, 21, 17, K.paperHi);
  b.rect(15, 19, 17, 20, K.redHi);
  b.rect(15, 21, 16, 22, shade);
  b.rect(17, 21, 18, 22, shade);
  // purple scarf + paper shadow body
  b.rect(9, 23, 23, 26, K.purpleLo);
  b.rect(10, 24, 22, 25, K.purple);
  b.rect(11, 26, 21, 31, K.ink2);
  b.rect(13, 26, 18, 30, K.indigo);
  b.rect(15, 27, 16, 30, K.red);
  // twin paper-cut blades
  b.poly([[3, 14], [6, 17], [5, 30], [2, 28]], K.indigo2);
  b.rect(4, 16, 5, 26, K.paperSh);
  b.poly([[29, 14], [26, 17], [27, 30], [30, 28]], K.indigo2);
  b.rect(27, 16, 28, 26, K.paperSh);
  return cleanOutline(b, '#5B5D82', '#0D0F1D');
}

function nuoPriest() {
  const b = new P.Buf(32, 32);
  const base = '#DED4BC', light = '#FFF0D0', shade = '#A89B87', dark = '#5C5660';
  b.poly([[5, 12], [8, 2], [14, 10]], base);
  b.poly([[18, 10], [24, 2], [27, 12]], base);
  b.blob(16, 15, 10, base, 1, 0, 0.92);
  b.blob(20, 20, 8, shade, 1, 0, 0.72);
  b.blob(13, 13, 8, base, 1, 0, 0.92);
  b.blob(11, 10, 3, light, 1, 0, 0.78);
  // jade nuo mask horns / forehead
  b.poly([[8, 10], [9, 4], [12, 9]], K.jadeLo);
  b.poly([[20, 9], [23, 4], [24, 10]], K.jadeLo);
  b.rect(13, 7, 19, 11, K.redLo);
  b.rect(14, 8, 18, 10, K.red);
  b.rect(15, 9, 17, 10, K.goldHi);
  // green eyes and mask cheeks
  b.rect(10, 14, 13, 18, dark);
  b.rect(19, 14, 22, 18, dark);
  b.rect(11, 15, 13, 18, K.jadeHi);
  b.rect(20, 15, 22, 18, K.jadeHi);
  b.rect(11, 16, 12, 17, K.ink);
  b.rect(20, 16, 21, 17, K.ink);
  b.rect(15, 19, 17, 20, K.jade);
  b.rect(15, 21, 16, 22, dark);
  b.rect(17, 21, 18, 22, dark);
  // jade robe and paper talisman
  b.rect(9, 23, 23, 31, K.jadeLo);
  b.rect(10, 24, 22, 28, K.jade);
  b.rect(14, 27, 18, 31, K.paper);
  b.rect(15, 28, 17, 30, K.red);
  // hulu medicine gourd staff
  b.rect(27, 17, 29, 30, K.goldLo);
  b.blob(28, 12, 4, K.gold, 1, 0, 1.1);
  b.blob(28, 12, 2.5, K.red, 1, 0, 1);
  b.rect(27, 11, 28, 12, K.paperHi);
  return cleanOutline(b, '#C0B29B', '#4B4652');
}

function mechanismRatKing() {
  const b = new P.Buf(48, 48);
  const wood = '#6B4130', woodHi = '#A26A47', iron = '#434957', ironHi = '#8791A6', dark = '#1A1720';
  // round paper ears
  b.blob(12, 14, 9, K.paperSh, 1, 0, 1);
  b.blob(36, 14, 9, K.paperSh, 1, 0, 1);
  b.blob(12, 14, 6, K.redLo, 1, 0, 1);
  b.blob(36, 14, 6, K.redLo, 1, 0, 1);
  // wooden mechanism crown
  b.poly([[15, 8], [18, 2], [22, 8], [24, 1], [27, 8], [32, 3], [32, 12], [15, 12]], K.goldLo);
  b.rect(17, 9, 31, 13, K.gold);
  b.rect(20, 8, 24, 12, K.goldHi);
  b.rect(27, 8, 30, 12, K.goldHi);
  // wooden round body
  b.blob(24, 25, 16, wood, 1, 0, 0.94);
  b.blob(28, 31, 13, K.woodLo, 1, 0, 0.78);
  b.blob(20, 22, 13, wood, 1, 0, 0.94);
  b.blob(16, 16, 5, woodHi, 1, 0, 0.78);
  // paper talisman on forehead
  b.rect(21, 11, 27, 24, K.paper);
  b.rect(22, 12, 26, 23, K.paperHi);
  b.rect(23, 13, 25, 22, K.red);
  b.rect(22, 16, 26, 17, K.red);
  b.rect(22, 19, 26, 20, K.red);
  // iron socket eyes and red lantern pupils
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
  // chest gear / bell
  b.rect(13, 41, 35, 47, K.ink2);
  b.ring(24, 44, 5, 2, K.goldLo, 1, 0.75);
  b.rect(23, 41, 25, 47, K.gold);
  b.rect(18, 42, 20, 46, iron);
  b.rect(28, 42, 30, 46, iron);
  // wind streamers
  b.line(4, 30, 10, 28, K.jade, 2);
  b.line(4, 36, 11, 34, K.jadeLo, 2);
  b.line(38, 30, 44, 28, K.jade, 2);
  b.line(37, 36, 44, 34, K.jadeLo, 2);
  return cleanOutline(b, '#8A5A3C', '#160F16');
}

function fireIcon() {
  const b = new P.Buf(16, 16);
  const ember = '#42151D';
  b.poly([[8, 1], [12, 6], [13, 10], [11, 14], [8, 15], [5, 14], [3, 10], [4, 6], [6, 9]], ember);
  b.poly([[8, 4], [10, 8], [11, 11], [9, 14], [7, 14], [5, 11], [6, 9], [8, 11]], K.redLo);
  b.poly([[8, 7], [10, 10], [10, 13], [8, 15], [6, 12]], K.red);
  b.poly([[8, 9], [9, 11], [9, 14], [7, 14], [7, 12]], K.lantern);
  b.rect(8, 4, 9, 8, K.flame);
  return cleanOutline(b, K.redHi, '#260B12');
}

function windIcon() {
  const b = new P.Buf(16, 16);
  b.poly([[2, 4], [7, 2], [12, 4], [9, 6], [5, 6]], K.indigo2);
  b.line(4, 7, 12, 6, K.jade, 2);
  b.line(11, 6, 14, 8, K.jadeHi, 2);
  b.line(2, 10, 10, 9, K.jadeLo, 2);
  b.line(9, 9, 13, 11, K.jade, 2);
  b.line(4, 13, 10, 12, K.indigo3, 2);
  return cleanOutline(b, K.jadeHi, K.jadeLo);
}

function waterIcon() {
  const b = new P.Buf(16, 16);
  b.poly([[8, 1], [12, 7], [13, 11], [11, 14], [8, 15], [5, 14], [3, 11], [4, 7]], K.indigo2);
  b.blob(8, 10, 4.5, K.jadeLo, 1, 0, 1.1);
  b.blob(7, 9, 2.2, K.jade, 1, 0, 1);
  b.rect(4, 12, 5, 14, K.indigo2);
  b.rect(11, 11, 12, 13, K.indigo2);
  return cleanOutline(b, K.jadeHi, K.ink2);
}

function physicalIcon() {
  const b = new P.Buf(16, 16);
  // bronze coin with square hole
  b.blob(8, 8, 6, K.goldLo, 1, 0, 1);
  b.blob(8, 8, 4.5, K.gold, 1, 0, 1);
  b.rect(6, 6, 10, 10, K.ink2);
  b.rect(7, 7, 9, 9, K.paperSh);
  b.rect(3, 7, 4, 9, K.ink2);
  b.rect(12, 7, 13, 9, K.ink2);
  b.rect(7, 3, 9, 4, K.ink2);
  b.rect(7, 12, 9, 13, K.ink2);
  return cleanOutline(b, K.goldHi, K.goldLo);
}

function healIcon() {
  const b = new P.Buf(16, 16);
  // hulu gourd + jade leaf
  b.blob(8, 10.5, 5, K.goldLo, 1, 0, 1.05);
  b.blob(8, 10, 4, K.gold, 1, 0, 1.05);
  b.blob(8, 5, 2.7, K.goldLo, 1, 0, 1);
  b.blob(8, 5, 1.8, K.goldHi, 1, 0, 1);
  b.rect(6, 11, 10, 12, K.red);
  b.rect(7, 8, 9, 9, K.goldLo);
  b.poly([[9, 3], [13, 1], [14, 4], [11, 5]], K.jade);
  return cleanOutline(b, K.goldHi, K.goldLo);
}

function energyIcon() {
  const b = new P.Buf(16, 16);
  // talisman spark / paper strip
  b.poly([[9, 1], [3, 8], [7, 8], [5, 15], [13, 6], [9, 6]], K.goldLo);
  b.poly([[9, 3], [5, 7], [8, 7], [7, 12], [11, 6], [9, 6]], K.goldHi);
  b.rect(7, 8, 8, 12, K.red);
  return cleanOutline(b, K.goldHi, '#5A3F18');
}

function backdrop() {
  const b = new P.Buf(160, 90);
  const pal = ['#070A0E', '#0C1119', '#121A27', '#17243A', '#1E3046', '#283E4F'].map(c);
  b.field((x, y) => {
    const v = 1 - y / 68 + (P.noise(x * 0.035, y * 0.05) - 0.5) * 0.06;
    return P.clamp(v, 0.02, 0.98);
  }, pal, 0.22);
  // old opera stage roof silhouette
  b.poly([[8, 57], [26, 44], [54, 50], [80, 39], [106, 50], [134, 44], [152, 57], [152, 63], [8, 63]], '#0B131E');
  b.poly([[8, 57], [4, 51], [18, 55], [26, 44], [31, 51]], '#17243A');
  b.poly([[152, 57], [156, 51], [142, 55], [134, 44], [129, 51]], '#17243A');
  // tiled roof lines
  b.line(24, 48, 136, 48, '#243957', 2);
  b.line(31, 52, 129, 52, '#1A2B42', 2);
  // lintel and red pillars
  b.rect(22, 55, 138, 61, K.woodLo);
  b.rect(24, 56, 136, 59, K.redLo);
  b.rect(26, 61, 33, 83, K.redLo);
  b.rect(28, 62, 31, 81, K.red);
  b.rect(127, 61, 134, 83, K.redLo);
  b.rect(129, 62, 132, 81, K.red);
  // hanging paper talismans
  for (const x of [48, 78, 108]) {
    b.rect(x, 61, x + 6, 73, K.paper);
    b.rect(x + 2, 63, x + 4, 71, K.red);
    b.rect(x + 1, 65, x + 5, 66, K.red);
    b.rect(x + 1, 68, x + 5, 69, K.red);
  }
  // lanterns
  for (const x of [15, 145]) {
    b.rect(x, 57, x + 2, 62, K.ink2);
    b.blob(x + 1, 66, 6, K.redLo, 1, 0, 1.25);
    b.blob(x + 1, 66, 4.2, K.red, 1, 0, 1.2);
    b.blob(x + 1, 65, 2.0, K.lantern, 1, 0, 1.2);
    b.rect(x - 1, 72, x + 3, 73, K.goldLo);
    b.rect(x, 73, x + 2, 78, K.redLo);
  }
  // stone floor
  b.rect(0, 68, 160, 90, '#0A1018');
  b.rect(0, 68, 160, 71, '#1D3342');
  b.rect(0, 71, 160, 73, '#132431');
  for (let y = 77; y < 90; y += 7) b.rect(0, y, 160, y + 1, '#182B39');
  const vp = [80, 68];
  for (const fx of [-48, -16, 16, 48, 80, 112, 144, 176, 208]) {
    b.line(vp[0], vp[1], fx, 90, '#172733', 1);
  }
  // mist bands
  b.rect(0, 74, 160, 76, '#1B303C');
  b.rect(18, 80, 62, 82, '#203844');
  b.rect(94, 82, 146, 84, '#1F3542');
  // scattered paper money
  for (const [x, y] of [[36,77],[70,84],[112,78],[142,86],[20,87]]) {
    b.rect(x, y, x + 3, y + 1, K.paperSh);
    b.rect(x + 1, y - 1, x + 2, y + 2, K.paper);
  }
  return b;
}

function cardFrame() {
  const b = new P.Buf(64, 84);
  b.rect(0, 0, 64, 84, K.ink);
  b.rect(3, 3, 61, 81, K.woodLo);
  b.rect(5, 5, 59, 79, K.ink2);
  // cinnabar header band
  b.rect(6, 6, 58, 15, K.redLo);
  b.rect(7, 7, 57, 13, K.red);
  b.rect(8, 8, 25, 11, K.redHi);
  // inner dark writing area
  b.rect(10, 19, 54, 73, K.indigo);
  b.rect(12, 21, 52, 71, '#101A2B');
  // old-gold frame and corner rivets
  b.rect(3, 3, 12, 5, K.gold);
  b.rect(3, 3, 5, 12, K.gold);
  b.rect(52, 3, 61, 5, K.gold);
  b.rect(59, 3, 61, 12, K.gold);
  b.rect(3, 79, 12, 81, K.gold);
  b.rect(3, 72, 5, 81, K.gold);
  b.rect(52, 79, 61, 81, K.gold);
  b.rect(59, 72, 61, 81, K.gold);
  // paper talisman seal at top center
  b.rect(28, 5, 36, 16, K.paper);
  b.rect(30, 7, 34, 14, K.red);
  b.rect(31, 9, 33, 12, K.paperHi);
  // side paper strips
  b.rect(7, 22, 9, 64, K.paperSh);
  b.rect(55, 22, 57, 64, K.paperSh);
  return b;
}

function paletteStrip() {
  const entries = [
    ['INK', K.ink], ['IND', K.indigo], ['PAP', K.paper], ['RED', K.red],
    ['GLD', K.gold], ['JAD', K.jade], ['LAN', K.lantern]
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
  b.rect(0, 38, 160, 56, K.indigo);
  b.sprite(sprites.orange, 4, 4);
  b.sprite(sprites.shadow, 43, 4);
  b.sprite(sprites.priest, 82, 4);
  b.sprite(sprites.boss, 116, 1);
  const icons = [sprites.fire, sprites.wind, sprites.water, sprites.physical, sprites.heal, sprites.energy];
  icons.forEach((icon, i) => b.sprite(icon, 8 + i * 25, 39));
  return b;
}

const sprites = {
  orange: orangeGuardian(),
  shadow: paperShadowAssassin(),
  priest: nuoPriest(),
  boss: mechanismRatKing(),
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

console.log('FOLK_PASS1_STATS');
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
  { buf: sprites.orange, label: 'GUARDIAN CAT', scale: 4 },
  { buf: sprites.shadow, label: 'SHADOW CAT', scale: 4 },
  { buf: sprites.priest, label: 'NUO PRIEST', scale: 4 },
  { buf: sprites.boss, label: 'MECHANISM RAT KING', scale: 4 },
  { buf: sprites.fire, label: 'FIRE', scale: 4 },
  { buf: sprites.wind, label: 'WIND', scale: 4 },
  { buf: sprites.water, label: 'WATER', scale: 4 },
  { buf: sprites.physical, label: 'PHYSICAL', scale: 4 },
  { buf: sprites.heal, label: 'HEAL', scale: 4 },
  { buf: sprites.energy, label: 'ENERGY', scale: 4 },
  { buf: bg, label: 'NIGHT OPERA STAGE 160x90', scale: 2 },
  { buf: card, label: 'TALISMAN CARD FRAME 64x84', scale: 3 },
  { buf: pal, label: 'FOLK PALETTE', scale: 2 },
  { buf: oneX, label: '1X LINEUP (SHOWN 2X)', scale: 2 }
];

const sheet = P.sheet(items, { cols: 4, gap: 14, bg: [42, 37, 31], check: [[62, 54, 45], [52, 46, 39]], ink: [244, 217, 138] });
const sheetPath = path.join(outDir, 'folk-pass1.png');
const lineupPath = path.join(outDir, 'folk-pass1-lineup-1x.png');
P.save(sheet, sheetPath);
P.save(oneX, lineupPath);
console.log('PREVIEW_SHEET=' + sheetPath);
console.log('LINEUP_1X=' + lineupPath);