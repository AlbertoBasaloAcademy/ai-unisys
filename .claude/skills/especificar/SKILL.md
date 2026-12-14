---
name: especificar
description: Especifica una petición del roadmap por fases, con preguntas cerradas, y escribe el acuerdo según el camino elegido (Spec-less, Spec-first o Spec-anchored).
disable-model-invocation: true
argument-hint: '<fase> <petición>'
---

# Especificar

Uso: `/especificar <fase> <petición>`. Fases disponibles: `problema`.

## Antes de empezar

1. Lee `$ARGUMENTS`. Si falta la fase o no es una fase disponible, para y avisa.
2. Lee el roadmap de `docs/proceso.md`, los documentos de `docs/`, el glosario y el código pertinente.
3. Busca la petición en el roadmap. Si no está, para y avisa.
4. Busca el camino de la petición en su línea del roadmap.
   Si no tiene camino, pregunta cuál usar antes de seguir. Ofrece las tres opciones con sus ventajas y costes:
   - **Spec-less**: el acuerdo queda en el chat. No crea archivos.
   - **Spec-first**: el porqué y el alcance van juntos en la sección Problema de la spec.
   - **Spec-anchored**: el porqué va en un intent; el alcance, en la sección Problema de la spec. Un intent puede afectar a varias specs y una spec puede servir a varios intents. Un intent escrito no cambia.
   Anota el camino elegido en la línea del roadmap.
5. Si falta una decisión previa que la fase necesita, para y avisa. Di cuál falta.

## Archivos

- Spec: `docs/specs/S000N.<slug>/S000N.<slug>.spec.md`.
- Intent (solo Spec-anchored): `docs/intents/I000N.<slug>.intent.md`.
- `N` es el siguiente número libre. `<slug>` es el nombre corto de la petición, en minúsculas y con guiones.
- Si ya existe una spec para la petición, reanuda: actualiza ese archivo y reutiliza su ID. Conserva las decisiones y las ediciones manuales.

## Intents y specs (Spec-anchored)

La relación es n:m. Un intent puede afectar a varias specs. Una spec puede servir a varios intents.

1. **Un intent escrito no se modifica.** Puedes editarlo solo mientras dura la fase que lo crea. Al acabar esa fase queda cerrado: no cambies su texto, sus enlaces ni su sección «Abierto».
2. Si el porqué cambia o crece, crea un intent nuevo con el siguiente ID. En él, enlaza el intent anterior y di si lo amplía o lo sustituye.
3. El slug del intent nombra la necesidad, no la petición, porque puede tocar varias specs.
4. El intent lista en «Specs afectadas» las specs que toca al escribirlo. No añadas specs después.
5. La spec lleva la relación viva. En su cabecera, la sección «Intents» lista todos los intents que la motivan, del más antiguo al más nuevo. Marca los sustituidos.
6. Antes de crear archivos, pregunta:
   - Si un intent existente ya cubre la necesidad. Si la cubre, no crees otro: enlaza ese intent desde la spec.
   - Qué specs existentes afecta el intent y si hace falta una spec nueva. Ofrece las specs de `docs/specs/` como opciones.
7. Al reanudar una petición con intent cerrado, no lo edites. Actualiza solo la spec. Si aparece un porqué nuevo, aplica el punto 2.

## Fase problema

1. Anuncia las dudas clave en una lista corta.
2. Haz una primera ronda de hasta tres preguntas, ordenadas por impacto. Haz una cada vez, cerrada, con AskUserQuestion si existe.
3. Ofrece opciones con sus ventajas y costes. Pon primero la recomendada.
4. Admite respuestas delegadas («decide tú») y abiertas («lo vemos después»). Anota las delegadas como decisión tuya con su motivo. Pon las abiertas en «Abierto».
5. Escribe cada respuesta al recibirla, según el camino:
   - Spec-less: resume el acuerdo en el chat.
   - Spec-first: escribe el porqué y el alcance en la sección Problema de la spec.
   - Spec-anchored: escribe el porqué en el intent y el alcance en la sección Problema de cada spec afectada. Enlaza el intent y las specs entre sí, según [Intents y specs](#intents-y-specs-spec-anchored).
6. El porqué explica qué necesidad cubre la petición y para quién. El alcance dice qué entra y qué no entra.

## Al acabar la fase

1. Muestra el diff y los archivos nuevos.
2. Para. No empieces la fase siguiente.

## Reglas

- Usa solo los términos del glosario.
- No inventes requisitos ni copies datos de ejemplo. Enlaza los documentos en vez de copiarlos.
- No hagas commit.
