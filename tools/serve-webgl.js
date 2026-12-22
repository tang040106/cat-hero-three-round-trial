const http = require('http');
const fs = require('fs');
const path = require('path');

const root = path.resolve(__dirname, '..', 'Builds', 'WebGL');
const port = Number(process.env.PORT || process.argv[2] || 8080);
const host = process.env.HOST || '0.0.0.0';

const types = {
  '.html': 'text/html; charset=utf-8',
  '.js': 'application/javascript; charset=utf-8',
  '.css': 'text/css; charset=utf-8',
  '.png': 'image/png',
  '.ico': 'image/x-icon',
  '.json': 'application/json; charset=utf-8',
  '.wasm': 'application/wasm',
  '.data': 'application/octet-stream',
  '.unityweb': 'application/octet-stream'
};

function logRequest(req, pathname, status) {
  console.log(`[${new Date().toISOString()}] ${req.method} ${pathname} -> ${status}`);
}

const server = http.createServer((req, res) => {
  let pathname;
  try {
    pathname = decodeURIComponent(new URL(req.url, 'http://localhost').pathname);
  } catch (_) {
    logRequest(req, req.url || 'bad-url', 400);
    res.writeHead(400);
    res.end('Bad Request');
    return;
  }

  if (pathname === '/') pathname = '/index.html';
  if (pathname === '/favicon.ico') {
    res.writeHead(204);
    res.end();
    return;
  }

  const filePath = path.resolve(root, '.' + pathname);
  if (!filePath.startsWith(root + path.sep) && filePath !== path.join(root, 'index.html')) {
    logRequest(req, pathname, 403);
    res.writeHead(403);
    res.end('Forbidden');
    return;
  }

  fs.stat(filePath, (err, stat) => {
    if (err || !stat.isFile()) {
      if (path.extname(pathname) === '') {
        const fallback = path.join(root, 'index.html');
        logRequest(req, pathname, 200);
        res.writeHead(200, {
          'Content-Type': types['.html'],
          'Cache-Control': 'no-cache',
          'Cross-Origin-Opener-Policy': 'same-origin',
          'Cross-Origin-Embedder-Policy': 'require-corp'
        });
        fs.createReadStream(fallback).pipe(res);
        return;
      }
      logRequest(req, pathname, 404);
      res.writeHead(404);
      res.end('Not Found');
      return;
    }

    let servePath = filePath;
    let encoding = null;
    if (filePath.endsWith('.gz')) {
      servePath = filePath.slice(0, -3);
      encoding = 'gzip';
    }

    const ext = path.extname(servePath).toLowerCase();
    const headers = {
      'Content-Type': types[ext] || 'application/octet-stream',
      'Cache-Control': 'no-cache',
      'Cross-Origin-Opener-Policy': 'same-origin',
      'Cross-Origin-Embedder-Policy': 'require-corp'
    };
    if (encoding) headers['Content-Encoding'] = encoding;

    logRequest(req, pathname, 200);
    res.writeHead(200, headers);
    fs.createReadStream(filePath).pipe(res);
  });
});

server.listen(port, host, () => {
  console.log(`CatHero WebGL preview: http://localhost:${port}/ (bound to ${host})`);
  console.log(`Serving: ${root}`);
});