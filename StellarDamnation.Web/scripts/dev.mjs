// Kills any process listening on the Vite dev port, then starts the dev server.
// Keeps the web app on a stable port instead of Vite incrementing it each run.
import { execSync } from 'node:child_process';
import { readFileSync } from 'node:fs';
import { fileURLToPath } from 'node:url';

// Single source of truth: the port lives in vite.config.ts (DEV_PORT).
const configSource = readFileSync(
  fileURLToPath(new URL('../vite.config.ts', import.meta.url)),
  'utf8',
);
const match = configSource.match(/export const DEV_PORT\s*=\s*(\d+)/);
if (!match) {
  console.error('[dev] Could not find DEV_PORT in vite.config.ts');
  process.exit(1);
}
const PORT = Number(match[1]);

function killProcessOnPort(port) {
  if (process.platform === 'win32') {
    // Find PIDs listening on the port via netstat, then kill each one.
    let output = '';
    try {
      output = execSync(`netstat -ano -p tcp | findstr :${port}`, {
        encoding: 'utf8',
      });
    } catch {
      return; // findstr exits non-zero when nothing matches
    }
    const pids = new Set();
    for (const line of output.split('\n')) {
      // Only LISTENING sockets matter; skip our own process.
      if (!line.includes('LISTENING')) continue;
      const parts = line.trim().split(/\s+/);
      const pid = parts[parts.length - 1];
      if (/^\d+$/.test(pid) && Number(pid) !== process.pid) pids.add(pid);
    }
    for (const pid of pids) {
      try {
        execSync(`taskkill /PID ${pid} /F`, { stdio: 'ignore' });
        console.log(`[dev] Killed old dev server (PID ${pid}) on port ${port}`);
      } catch {
        // Process may have already exited.
      }
    }
  } else {
    try {
      execSync(`lsof -ti tcp:${port} | xargs -r kill`, { stdio: 'ignore' });
    } catch {
      // Nothing listening.
    }
  }
}

killProcessOnPort(PORT);
console.log(`[dev] Starting Vite on port ${PORT}...`);
execSync('vite', { stdio: 'inherit' });