---
name: revisar
description: Revisa técnicamente el código de una rama, un commit o una carpeta contra las reglas de tecnología, arquitectura y decisiones, y escribe un informe con los hallazgos y una propuesta de solución para cada uno. Úsala cuando pidan revisar código o comprobar si cumple las reglas o los convenios del proyecto.
argument-hint: '<rama | commit | carpeta>'
---

# Revisar

Uso: `/revisar <rama | commit | carpeta>`. Origen: `$ARGUMENTS`.

Revisa si el código cumple las reglas escritas. No comprueba si cumple la spec ni corrige nada.

## 1. Fija el origen

1. Si falta el origen, pídelo con una pregunta cerrada y espera. Ofrece la rama actual, el último commit y `src/`, con sus nombres reales. No elijas tú.
2. Averigua qué es: una carpeta que existe en el repo, una rama (`git branch -a --list`) o un commit (`git rev-parse --verify "<origen>^{commit}"`). Si encaja con más de uno, pregunta cuál. Si no encaja con ninguno, dilo y propón los parecidos.
3. Obtén los archivos y las líneas que vas a revisar:

| Origen | Alcance | Cómo leer el código |
|---|---|---|
| Rama | `git diff main...<rama>` | `git show <rama>:<archivo>` |
| Commit | `git show <commit>`. Si es un merge: `git diff <commit>^1 <commit>` | `git show <commit>:<archivo>` |
| Carpeta | Todo su código, también los archivos sin commit: `git ls-files -co --exclude-standard -- <carpeta>` | El archivo del disco |

4. Revisa solo el código y los archivos de proyecto (`.cs`, `.csproj`, `.slnx`, `.editorconfig`). Los documentos son la regla, no el objeto de la revisión.
5. Si la rama es `main` o ya está integrada, el diff sale vacío. Dilo y pregunta qué commit o carpeta revisar. Si no hay código en el alcance, dilo y para, sin informe.
6. No cambies de rama. Si el origen es una rama o un commit, los cambios sin commit quedan fuera: indícalo en el informe si los hay.

## 2. Reúne las reglas

1. Lee enteros los documentos actuales:
   - `docs/tecnologia.md`: versiones, librerías, carpetas, formatos y estilo de código.
   - `docs/arquitectura.md`: capas, componentes y dependencias permitidas.
   - `docs/decisiones.md`: cada decisión y sus consecuencias.
2. Sigue sus enlaces solo si completan una regla. Por ejemplo, el idioma de los identificadores está en `docs/proceso.md`.
3. Haz una lista de las reglas que se pueden comprobar en este alcance. Anota el documento y la sección de cada una.
4. No uses como regla lo que está en «Abierto» o «Aplazado», ni tus preferencias.

## 3. Pasa las herramientas

1. Hazlo solo si el disco contiene el código del origen: una carpeta, la rama actual o el commit `HEAD`. En otro caso, anótalo como comprobación omitida.
2. Usa los comandos de compilar y de formato de `docs/proceso.md`, desde la raíz del repo. No uses `dotnet format` sin `--verify-no-changes`: cambia los archivos.
3. Anota el resultado real. Si un comando no se puede ejecutar o falta su configuración, es una omisión, no un resultado correcto.

## 4. Contrasta el código

1. Recorre cada regla de la lista y busca dónde se incumple. Lee el archivo entero, no solo el diff, para entender el contexto.
2. En una rama o un commit, un incumplimiento en líneas que el origen no cambió es **previo**. Ponlo aparte.
3. Para cada hallazgo, reúne la regla, la evidencia (archivo, línea y código) y la consecuencia. Sin regla escrita o sin evidencia, no es un hallazgo.
4. Antes de aceptarlo, intenta descartarlo: ¿lo permite otra regla?, ¿lo impone una interfaz externa o una librería?
5. Asigna la gravedad:
   - **Alta**: rompe una dependencia entre capas o una decisión.
   - **Media**: incumple otra regla de arquitectura o de tecnología.
   - **Baja**: incumple el estilo de código o los nombres.
6. Propón la solución más pequeña que cumple la regla. Incluye el código corregido si es corto. Si afecta a otros archivos, nómbralos.
7. Si dos documentos se contradicen, o el código parece correcto y la regla no, no decidas. Ponlo en «Decisiones para el equipo», con las opciones y tu recomendación.
8. Si ves un fallo claro o una convención sin escribir, ponlo en «Observaciones». No lo cuentes como hallazgo.

## 5. Escribe el informe

1. Usa [plantillas/informe.md](plantillas/informe.md). Sustituye cada marcador `{…}` y borra las instrucciones.
2. Guárdalo en `docs/revisiones/<origen>.md`. Para el nombre usa la rama, el hash corto del commit o la ruta de la carpeta, con guiones en lugar de `/`. Si ya existe, reescríbelo.
3. Ordena los hallazgos por gravedad y numéralos: `H1`, `H2`… Si la misma regla se incumple varias veces por la misma causa, haz un solo hallazgo con todos los lugares.
4. Si no hay hallazgos, dilo. No los inventes para llenar el informe.

## 6. Termina

Resume en el chat:

- Número de hallazgos por gravedad.
- Los tres más importantes, en una línea cada uno, con su archivo y su línea.
- Las comprobaciones omitidas y las decisiones para el equipo.
- El enlace al informe.

## Límites

- El único archivo que escribes es el informe. No corrijas el código ni cambies las reglas: se hace en otra petición.
- No hagas commit.
