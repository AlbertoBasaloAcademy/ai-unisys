---
name: implementar
description: Implementa una spec en el código, comprueba el resultado y deja los cambios sin commit para revisión.
argument-hint: '<ID de spec> [encargo]'
disable-model-invocation: true
---

# Implementar

Uso: `/implementar <ID de spec> [encargo]`. Argumentos: `$ARGUMENTS`. El ID es, por ejemplo, `S0001`. El texto que sigue es el encargo: limita el alcance y los archivos.

## 1. Prepara el contexto

1. Busca la spec en `docs/specs/<ID>.*/`. Si falta el ID o no existe, propón las specs que encajan con una pregunta cerrada y espera.
2. Lee la spec entera, los escenarios que enlaza en su Verificación y los términos de `docs/glosario.md` que usa. El número del `.feature` puede no coincidir con el de la spec.
3. Localiza el código cercano: el que vas a cambiar, el que lo llama y un ejemplo parecido. Sigue sus nombres y su forma.
4. Lee solo lo que afecte al cambio:
   - `docs/tecnologia.md`: formatos, rutas, librerías, pruebas o estilo de código.
   - `docs/arquitectura.md`: capas, componentes y dependencias permitidas.
   - `docs/decisiones.md`: los ADR del tema.
5. Ejecuta `git status --short`. Anota los cambios previos: no son tuyos, no los deshagas. Si no estás dentro del ciclo de `desarrollar`, ejecuta también `dotnet build` y `dotnet test`, y anota los avisos y los fallos previos. Si no compila, informa y para.

## 2. Resuelve las dudas

- Si falta una regla de negocio o dos documentos se contradicen, haz una pregunta cerrada, con la opción recomendada primero, y espera. No inventes la regla.
- Mira también los «Abierto» de la spec. Pregunta solo los que afecten a este encargo.
- Los detalles técnicos que no cambian el comportamiento los decides tú. Indícalos en el informe.

## 3. Fija los archivos

1. Di qué requisitos y escenarios guían el cambio, y qué archivos vas a crear o editar.
2. Los archivos asignados son los que fija el encargo. Si no los fija, son los mínimos que necesita la spec.
3. Si necesitas cambiar un archivo no asignado, no lo edites. Indica en el informe qué cambio falta y en qué archivo. Si sin él no puedes seguir, para y pregunta.

## 4. Implementa

- Haz solo lo que piden la spec y el encargo.
- Respeta las dependencias entre capas. No añadas paquetes que no estén en `docs/tecnologia.md` sin preguntar.
- No escribas ni edites pruebas: lo hace `probar`.
- No copies convenciones en `AGENTS.md`. Si falta una en los documentos, dilo en el informe.

## 5. Comprueba

Usa los comandos de `docs/proceso.md`, desde la raíz del repo:

1. Compila. Distingue los avisos nuevos de los previos.
2. Comprueba el formato solo de los archivos C# que has creado o editado: `dotnet format --verify-no-changes --include <archivos>`.
3. Ejecuta las pruebas disponibles. Cero pruebas ejecutadas no es un resultado correcto: es una omisión.
4. Si algo falla por tu cambio, corrígelo y repite las comprobaciones. Si el mismo fallo sigue tras tres intentos, para e informa. Dentro del ciclo de `desarrollar`, corrige solo los errores de compilación y de formato: los fallos de las pruebas los devuelves en el informe. Si el fallo es previo o está fuera de tus archivos, no lo arregles: infórmalo.
5. Compara `git status --short` con el estado inicial. Comprueba que solo has cambiado archivos asignados.

## 6. Informa

- **Cambios**: los archivos y el requisito (`R1`, `R2`…) que cubre cada uno.
- **Comandos**: cada comando ejecutado y su resultado real.
- **Omisiones**: requisitos sin cubrir, escenarios sin probar y comprobaciones que no has podido hacer, con el motivo.
- **Pendiente**: cambios en archivos no asignados, llamadas por conectar y decisiones técnicas que conviene revisar. Propón los pasos siguientes: `/probar <ID>` y después `/verificar <ID>`.

## Límites

- No cierres la spec: no marques sus requisitos ni cambies su texto.
- No hagas commit, merge ni push, aunque `AGENTS.md` pida un commit por paso. Los cambios esperan a la revisión.
