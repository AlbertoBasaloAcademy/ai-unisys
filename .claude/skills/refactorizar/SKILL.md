---
name: refactorizar
description: Simplifica un archivo de código con un cambio pequeño, sin cambiar su comportamiento. Comprueba el punto de partida, propone el cambio, espera la decisión y compara los resultados de antes y después.
argument-hint: '<archivo> <comportamiento que conservar>'
disable-model-invocation: true
---

# Refactorizar

Uso: `/refactorizar <archivo> <comportamiento que conservar>`. Argumentos: `$ARGUMENTS`.

El primer argumento es el archivo. El resto dice qué comportamiento se conserva, con qué comando se comprueba y, si se quiere, qué mejora se busca.

**Máximo: un cambio por invocación.** No edites nada antes de que la persona acepte la propuesta.

## 1. Prepara

1. Localiza el archivo. Si falta o no existe, propón los parecidos con una pregunta cerrada y espera.
2. Identifica el comportamiento y su comando. Si falta el comportamiento, o no hay un comando para comprobarlo, propón opciones con una pregunta cerrada y espera.
3. Lee las reglas: `AGENTS.md`, `docs/tecnologia.md` (arquitectura y estilo de código), `docs/arquitectura.md`, `docs/proceso.md`, `docs/glosario.md` y las reglas de negocio de `docs/producto.md`.
4. Ejecuta `git status --short` y anota los cambios previos. No son tuyos: no los deshagas. Si el archivo ya tiene cambios, guarda su `git diff` para distinguirlos de los nuevos.

## 2. Comprueba el punto de partida

1. Ejecuta `dotnet test`. Anota el total de pruebas, las que fallan y el código de salida.
2. Ejecuta el comando indicado. Registra por separado la salida, los errores y el código de salida, sin resumirlos. Si los guardas en archivos, usa una carpeta temporal fuera del repo.
3. Si el comando escribe datos, como `ingerir`, no lo ejecutes sobre los datos del repo. Pregunta antes cómo comprobarlo.

Para e informa, sin proponer cambios, si el código no compila, falla una prueba, no se ejecuta ninguna o el comando no da el resultado que se quiere conservar. Un código de salida distinto de cero solo es válido si ese error es el comportamiento que se conserva.

## 3. Propón

Lee el archivo, sus pruebas y el código que lo usa. Elige un solo cambio pequeño y muestra:

- **Cambio**: qué se edita, con el código de antes y de después.
- **Qué simplifica**: qué cuesta entender hoy y por qué después cuesta menos.
- **Riesgo**: qué parte del comportamiento podría cambiar y qué comprobación lo detecta.

Si el código ya es claro, dilo y termina. No inventes un cambio. Si la mejora exige editar otro archivo, cambiar una prueba o la interfaz pública, queda fuera: explícalo y busca otra.

**Detente aquí.** Haz una pregunta cerrada: aplicar, buscar otra candidata o terminar. Sin un sí claro, no edites. Si pide otra candidata, repite este paso.

## 4. Aplica

1. Cambia solo el archivo indicado y solo lo acordado.
2. Conserva las reglas de negocio, las pruebas y la interfaz pública: nombres, firmas y visibilidad.
3. Si al editar ves que hace falta algo más, para y pregunta.

## 5. Repite las comprobaciones

1. Repite `dotnet test` y el mismo comando, con los mismos datos.
2. Compara con el punto de partida la salida, los errores, el código de salida y el total de pruebas. La salida debe ser idéntica, también en el orden, los espacios y los decimales.
3. Ejecuta `dotnet format --verify-no-changes --include <archivo>`.
4. Muestra `git diff -- <archivo>` y comprueba con `git status --short` que no has cambiado ningún otro archivo.

Aplica la primera fila que se cumpla:

| Situación | Qué haces |
|---|---|
| No compila, falla una prueba o cambia el resultado del comando | Para: **comportamiento cambiado**. Muestra la primera diferencia y explica la causa probable |
| Ha cambiado otro archivo | Para: **fuera de alcance**. Di cuál y por qué |
| Falla solo el formato | Corrige el formato de las líneas que has editado y repite este paso una vez. Si sigue, informa |
| Todo coincide | Termina: **completado** |

Al parar, no pruebes otro arreglo ni deshagas el cambio. Déjalo como está para que la persona decida.

## 6. Informa

- **Resultado**: completado, sin cambios, o el motivo de la parada.
- **Comprobaciones**: una tabla con cada comando, el resultado de antes, el de después y si coinciden.
- **Diferencias**: el diff del archivo. Separa los cambios previos de los tuyos.
- **Sin comprobar**: el comportamiento que no cubren ni las pruebas ni el comando.

## Límites

- Nunca edites, borres ni omitas una prueba para que el cambio pase.
- No corrijas defectos ni añadas funciones. Si encuentras un defecto, anótalo en el informe.
- No deshagas cambios con `git checkout`, `git restore` ni `git stash`: afectarían a cambios ajenos.
- No hagas commit, merge ni push, aunque `AGENTS.md` pida un commit por paso. Los cambios esperan a la revisión.
