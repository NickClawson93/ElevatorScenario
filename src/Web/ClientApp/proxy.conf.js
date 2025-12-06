const { env } = require('process');

let target = 'http://localhost:8080';

if (env.ASPNETCORE_URLS) {
    const urls = env.ASPNETCORE_URLS.split(';').map(u => u.trim()).filter(Boolean);
    // prefer http if present, otherwise the first URL
    target = urls.find(u => u.startsWith('http://')) || urls[0] || target;
} else if (env.ASPNETCORE_HTTPS_PORT) {
    // if only HTTPS port is provided, still prefer HTTP fallback above
    target = `https://localhost:${env.ASPNETCORE_HTTPS_PORT}`;
}

module.exports = [
  {
    context: [ "/api" ],
    proxyTimeout: 10000,
    target,
    secure: false,
    changeOrigin: true,
    logLevel: "debug",
    headers: { Connection: 'Keep-Alive' }
  }
];
