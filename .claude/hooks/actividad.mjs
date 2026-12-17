// Hook SessionEnd: anota la última actividad en tmp/yyyymmdd.log y en docs/daily.md.
// No guarda mensajes ni datos del chat. No llama al agente ni hace commits.
import { execFileSync } from 'node:child_process';
import { appendFileSync, existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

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

mkdirSync(join(raiz, 'tmp'), { recursive: true });
appendFileSync(join(raiz, 'tmp', `${anio}${mes}${dia}.log`), `${anio}-${mes}-${dia} ${hora} ${rama}\n`);

const daily = join(raiz, 'docs', 'daily.md');
if (existsSync(daily)) {
  const texto = readFileSync(daily, 'utf8');
  const salto = texto.includes('\r\n') ? '\r\n' : '\n';
  const resto = texto.replace(/^> Última actividad:.*(?:\r?\n|$)/gm, '').trimEnd();
  const linea = `> Última actividad: ${dia}/${mes}/${anio} ${hora} · Rama: \`${rama}\``;
  writeFileSync(daily, `${resto}${salto}${salto}${linea}${salto}`);
}
