// Hooks SessionEnd, UserPromptSubmit y PreToolUse: anotan la actividad en tmp/yyyymmdd.log, que git ignora.
// UserPromptSubmit guarda el texto completo del mensaje.
// PreToolUse guarda el nombre de la herramienta y su objetivo, sin el resto de parámetros.
// SessionEnd actualiza también docs/daily.md, sin datos del chat.
// No llama al agente ni hace commits. No escribe en stdout: en UserPromptSubmit iría al contexto.
import { execFileSync } from 'node:child_process';
import { appendFileSync, existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, isAbsolute, join, relative } from 'node:path';
import { fileURLToPath } from 'node:url';

let entrada = {};
try {
  if (!process.stdin.isTTY) entrada = JSON.parse(readFileSync(0, 'utf8'));
} catch {
  // Sin datos del evento, se anota solo la fecha, la hora y la rama.
}
const evento = entrada.hook_event_name;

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

const LARGO_MAXIMO_OBJETIVO = 200;

// Todo va en una sola línea para que cada línea del log sea un evento.
const enUnaLinea = (texto) => String(texto ?? '').replace(/\s+/g, ' ').trim();

const rutaCorta = (ruta) => {
  const relativa = relative(raiz, ruta);
  return relativa.startsWith('..') || isAbsolute(relativa) ? ruta : relativa.replaceAll('\\', '/');
};

const objetivo = (datos = {}) => {
  const ruta = datos.file_path ?? datos.notebook_path;
  const texto = enUnaLinea(
    ruta ? rutaCorta(ruta) : (datos.command ?? datos.pattern ?? datos.skill ?? datos.url ?? datos.query ?? datos.description),
  );
  return texto.length > LARGO_MAXIMO_OBJETIVO ? `${texto.slice(0, LARGO_MAXIMO_OBJETIVO)}…` : texto;
};

let detalle = '';
if (evento === 'UserPromptSubmit') detalle = ` ${evento} ${enUnaLinea(entrada.prompt)}`;
if (evento === 'PreToolUse') detalle = ` ${evento} ${entrada.tool_name} ${objetivo(entrada.tool_input)}`.trimEnd();
mkdirSync(join(raiz, 'tmp'), { recursive: true });
appendFileSync(join(raiz, 'tmp', `${anio}${mes}${dia}.log`), `${anio}-${mes}-${dia} ${hora} ${rama}${detalle}\n`);

const daily = join(raiz, 'docs', 'daily.md');
if (evento === 'SessionEnd' && existsSync(daily)) {
  const texto = readFileSync(daily, 'utf8');
  const salto = texto.includes('\r\n') ? '\r\n' : '\n';
  const resto = texto.replace(/^> Última actividad:.*(?:\r?\n|$)/gm, '').trimEnd();
  const linea = `> Última actividad: ${dia}/${mes}/${anio} ${hora} · Rama: \`${rama}\``;
  writeFileSync(daily, `${resto}${salto}${salto}${linea}${salto}`);
}
