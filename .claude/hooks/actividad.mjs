// Hooks SessionEnd y UserPromptSubmit: anotan la actividad en tmp/yyyymmdd.log.
// UserPromptSubmit guarda el texto completo del mensaje en el log, que git ignora.
// SessionEnd actualiza también docs/daily.md, sin datos del chat.
// No llama al agente ni hace commits. No escribe en stdout: en UserPromptSubmit iría al contexto.
import { execFileSync } from 'node:child_process';
import { appendFileSync, existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

let entrada = {};
try {
  if (!process.stdin.isTTY) entrada = JSON.parse(readFileSync(0, 'utf8'));
} catch {
  // Sin datos del evento, se anota como un cierre de sesión.
}
const esMensaje = entrada.hook_event_name === 'UserPromptSubmit';

const raiz = join(dirname(fileURLToPath(import.meta.url)), '..', '..');
const ahora = new Date();
const dos = (n) => String(n).padStart(2, '0');
const [anio, mes, dia] = [ahora.getFullYear(), dos(ahora.getMonth() + 1), dos(ahora.getDate())];
const hora = `${dos(ahora.getHours())}:${dos(ahora.getMinutes())}`;

let rama = '';
try {
  rama = execFileSync('git', ['branch', '--show-current'], { cwd: raiz, encoding: 'utf8' }).trim();
} catch {
  // Sin git disponible, se anota igualmente la actividad.
}
rama ||= 'sin rama';

// El mensaje va en una sola línea para que cada línea del log sea un evento.
const detalle = esMensaje ? ` UserPromptSubmit ${String(entrada.prompt ?? '').replace(/\s+/g, ' ').trim()}` : '';
mkdirSync(join(raiz, 'tmp'), { recursive: true });
appendFileSync(join(raiz, 'tmp', `${anio}${mes}${dia}.log`), `${anio}-${mes}-${dia} ${hora} ${rama}${detalle}\n`);

const daily = join(raiz, 'docs', 'daily.md');
if (!esMensaje && existsSync(daily)) {
  const texto = readFileSync(daily, 'utf8');
  const salto = texto.includes('\r\n') ? '\r\n' : '\n';
  const resto = texto.replace(/^> Última actividad:.*(?:\r?\n|$)/gm, '').trimEnd();
  const linea = `> Última actividad: ${dia}/${mes}/${anio} ${hora} · Rama: \`${rama}\``;
  writeFileSync(daily, `${resto}${salto}${salto}${linea}${salto}`);
}
