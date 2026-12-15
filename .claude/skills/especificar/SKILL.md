---
name: especificar
description: Especifica un paso del roadmap por fases (problema, solución y verificación), con preguntas cerradas, y escribe el acuerdo según el camino elegido (Spec-less, Spec-first o Spec-anchored).
disable-model-invocation: true
argument-hint: '<fase> <paso>'
---

# Especificar

Uso: `/especificar <fase> <paso>`. Fases disponibles: `problema`, `solucion` y `verificacion`.

## Antes de empezar

1. Lee `$ARGUMENTS`. Si falta la fase o no es una fase disponible, para y avisa.
2. Lee el roadmap de `docs/proceso.md`, los documentos de `docs/`, el glosario y el código pertinente.
3. Busca el paso en el roadmap. Si no está, para y avisa.
4. Busca el camino en el paso del roadmap.
   Si no tiene camino, pregunta cuál usar antes de seguir. Ofrece las tres opciones con sus ventajas y costes:
   - **Spec-less**: el acuerdo queda en el chat. No crea archivos.
   - **Spec-first**: el porqué y el alcance van juntos en la sección Problema de la spec.
   - **Spec-anchored**: el porqué va en una petición; el alcance, en la sección Problema de la spec. Una petición puede afectar a varias specs y una spec puede servir a varias peticiones. Una petición escrita no cambia.
   Anota el camino elegido en el paso del roadmap.
5. Si falta una decisión previa que la fase necesita, para y avisa. Di cuál falta.

## Archivos

- Spec: `docs/specs/S000N.<slug>/S000N.<slug>.spec.md`.
- Petición (solo Spec-anchored): `docs/peticiones/P000N.<slug>.peticion.md`.
- Escenarios (Spec-first y Spec-anchored): `docs/features/F000N-<slug>.feature`. Hay un archivo por spec, con el mismo `<slug>` que la spec.
- `N` es el siguiente número libre de cada tipo de archivo. El número de `F` puede ser distinto del número de `S`. `<slug>` es el nombre corto del paso, en minúsculas y con guiones.
- Si ya existe una spec para el paso, reanuda: actualiza ese archivo y reutiliza su ID. Haz lo mismo con su `.feature`. Conserva las decisiones y las ediciones manuales.

## Peticiones y specs (Spec-anchored)

La relación es n:m. Una petición puede afectar a varias specs. Una spec puede servir a varias peticiones.

1. **Una petición escrita no se modifica.** Puedes editarla solo mientras dura la fase que la crea. Al acabar esa fase queda cerrada: no cambies su texto, sus enlaces ni su sección «Abierto».
2. Si el porqué cambia o crece, crea una petición nueva con el siguiente ID. En ella, enlaza la petición anterior y di si la amplía o la sustituye.
3. El slug de la petición nombra la necesidad, no el paso, porque puede tocar varias specs.
4. La petición lista en «Specs afectadas» las specs que toca al escribirlo. No añadas specs después.
5. La spec lleva la relación viva. En su cabecera, la sección «Peticiones» lista todas las peticiones que la motivan, de la más antigua a la más nueva. Marca las sustituidas.
6. Antes de crear archivos, pregunta:
   - Si una petición existente ya cubre la necesidad. Si la cubre, no crees otra: enlaza esa petición desde la spec.
   - Qué specs existentes afecta la petición y si hace falta una spec nueva. Ofrece las specs de `docs/specs/` como opciones.
7. Al reanudar un paso con una petición cerrada, no la edites. Actualiza solo la spec. Si aparece un porqué nuevo, aplica el punto 2.

## Fase problema

1. Anuncia las dudas clave en una lista corta.
2. Haz una primera ronda de hasta tres preguntas, ordenadas por impacto. Haz una cada vez, cerrada, con AskUserQuestion si existe.
3. Ofrece opciones con sus ventajas y costes. Pon primero la recomendada.
4. Admite respuestas delegadas («decide tú») y abiertas («lo vemos después»). Anota las delegadas como decisión tuya con su motivo. Pon las abiertas en «Abierto».
5. Escribe cada respuesta al recibirla, según el camino:
   - Spec-less: resume el acuerdo en el chat.
   - Spec-first: escribe el porqué y el alcance en la sección Problema de la spec.
   - Spec-anchored: escribe el porqué en la petición y el alcance en la sección Problema de cada spec afectada. Enlaza la petición y las specs entre sí, según [Peticiones y specs](#peticiones-y-specs-spec-anchored).
6. El porqué explica qué necesidad cubre el paso y para quién. El alcance dice qué entra y qué no entra.

## Fase solucion

1. Exige un problema acordado: la sección Problema de la spec o, en Spec-less, el acuerdo del chat. Si no lo hay, para y pide `/especificar problema <paso>`.
2. Antes de proponer cambios, consulta el [glosario](../../../docs/glosario.md), el [E-R](../../../docs/modelo-datos.md), el [C4](../../../docs/arquitectura.md) y los [ADR](../../../docs/decisiones.md).
3. Define el contrato. Compara las opciones de entradas, transformaciones y salidas, con sus ventajas y costes.
4. Pregunta por los errores y por los resultados previos: qué ve el desarrollador cuando algo falla y qué pasa con lo que ya existía.
5. Pregunta como en la fase problema: una pregunta cerrada cada vez, ordenadas por impacto, con la opción recomendada primero. Admite respuestas delegadas y abiertas. Las abiertas van en «Abierto», dentro de Solución.
6. Esboza en dos frases cómo cumplir el contrato. No escribas código ni un plan de tareas.
7. Actualiza solo la sección Solución de cada spec afectada. No cambies Problema ni las peticiones. En Spec-less, sigue en el chat.
8. Enlaza los documentos pertinentes; no los copies.

## Fase verificacion

1. Exige una solución acordada: la sección Solución de la spec o, en Spec-less, el acuerdo del chat. Si no la hay, para y pide `/especificar solucion <paso>`.
2. Saca los requisitos del contrato, de los errores y de los resultados previos de la Solución. No inventes requisitos.
3. Escribe solo los requisitos necesarios. 9 es un tope, no un objetivo: si bastan 3, escribe 3. Cada requisito describe un comportamiento que se puede comprobar. No repitas lo que ya cubre otro requisito.
4. Escribe todos los requisitos con una plantilla oficial de EARS. Las palabras clave (`WHEN`, `WHILE`, `IF`, `THEN`, `WHERE`, `SHALL`) van en inglés y en mayúsculas. El resto del texto va en español. Todo requisito lleva `SHALL`:
   - Ubicuo (siempre): `El <sistema> SHALL <respuesta>`.
   - Evento: `WHEN <disparador>, el <sistema> SHALL <respuesta>`.
   - Estado: `WHILE <precondición>, el <sistema> SHALL <respuesta>`.
   - No deseado: `IF <disparador>, THEN el <sistema> SHALL <respuesta>`.
   - Opción: `WHERE <característica>, el <sistema> SHALL <respuesta>`.
   - Complejo: combina los anteriores en este orden: `WHERE`, `WHILE`, `WHEN` o `IF … THEN`.
5. Escribe cada requisito como una casilla con su ID. Ejemplo: ``- [ ] `R1` IF el JSON está dañado, THEN el comando SHALL mostrar el motivo en la salida de error``.
6. Numera los IDs de forma correlativa, desde `R1`, con 9 como máximo. Al reanudar, conserva los IDs y las casillas marcadas.
7. Si salen más de 9 requisitos, para antes de escribirlos. Propón dividir la spec y ofrece cómo dividirla, con una pregunta cerrada.
8. Si falta un dato para escribir un requisito, pregunta como en la fase problema. Las respuestas abiertas van en «Abierto», dentro de Verificación.
9. Escribe los escenarios que prueban los requisitos, según [Escenarios](#escenarios). En Spec-first y Spec-anchored van en el archivo `.feature`. En Spec-less, en el chat.
10. En la spec, escribe solo la sección `## Verificación`, la última. No cambies Problema, Solución ni las peticiones. En Spec-less, deja la lista en el chat.
11. Enlaza el `.feature` al principio de `## Verificación`, antes de los requisitos: `Escenarios: [F000N-<slug>](../../features/F000N-<slug>.feature).`

### Escenarios

Forma del archivo `.feature`:

```gherkin
# Spec: ../specs/S000N.<slug>/S000N.<slug>.spec.md

@F000N @S000N
Feature: <nombre de la spec>

  @S000N-R1
  Scenario: <comportamiento que se prueba>
    Given <estado previo, con datos concretos>
    When <acción>
    Then <resultado esperado, con valores concretos>
```

1. Cada requisito tiene al menos un escenario. Añade otro solo si prueba un caso distinto, por ejemplo cada causa de un `IF` con «o».
2. Cada escenario lleva la etiqueta de cada requisito que prueba: `@S000N-R1` es el requisito `R1` de la spec `S000N`. No escribas escenarios sin requisito.
3. Las palabras clave (`Feature`, `Scenario`, `Given`, `When`, `Then`, `And`) van en inglés. El resto del texto va en español.
4. Usa datos de ejemplo pequeños y ficticios. Calcula los valores esperados con las reglas de la Solución. Un `Then` solo comprueba lo que se observa desde fuera: la salida, el código de salida o los archivos.
5. Usa `Scenario Outline` con `Examples` si solo cambian los datos.
6. Si un requisito no tiene un resultado esperado claro, aplica el punto 8 de la fase. No inventes el valor.
7. Al reanudar, conserva las ediciones manuales. Cambia solo los escenarios de los requisitos que cambian.
8. Antes de acabar, comprueba que cada requisito tiene su etiqueta en el `.feature`, que cada etiqueta existe en la spec y que los enlaces funcionan.
9. No escribas el código de las pruebas.

## Al acabar la fase

1. Muestra el diff y los archivos nuevos.
2. Para. No empieces la fase siguiente.

## Reglas

- Usa solo los términos del glosario, también en los requisitos y los escenarios. Por ejemplo, «desarrollador», no «usuario».
- No inventes requisitos. Los datos de ejemplo van solo en los escenarios. Enlaza los documentos en vez de copiarlos.
- No hagas commit.
