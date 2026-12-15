---
name: especificar
description: Especifica un paso del roadmap por fases (problema, solución y verificación), con preguntas cerradas, y escribe el acuerdo según el camino elegido (Spec-less, Spec-first o Spec-anchored).
disable-model-invocation: true
argument-hint: '[fase] [paso]'
---

# Especificar

Uso: `/especificar [fase] [paso]`. Los dos argumentos son opcionales.

- **Fase**: `problema`, `solucion` o `verificacion`, en ese orden. Sin fase, haz todas las pendientes.
- **Paso**: el número o el nombre de un paso del roadmap, o el ID de su spec. Sin paso, pregunta la petición.

## Qué leer y cuándo

Lee cada archivo solo cuando se cumple su condición, justo antes de usarlo. No los leas todos al empezar.

| Archivo | Cuándo |
|---|---|
| [casos/sin-paso.md](casos/sin-paso.md) | No hay paso, el roadmap está vacío o el paso no está en él. |
| [casos/sin-camino.md](casos/sin-camino.md) | El paso no tiene camino en el roadmap. |
| [casos/sin-fase.md](casos/sin-fase.md) | La llamada no trae fase. |
| [casos/spec-anchored.md](casos/spec-anchored.md) | El camino es Spec-anchored o la spec ya enlaza peticiones. |
| [fases/problema.md](fases/problema.md) | Empieza la fase `problema`. |
| [fases/solucion.md](fases/solucion.md) | Empieza la fase `solucion`. |
| [fases/verificacion.md](fases/verificacion.md) | Empieza la fase `verificacion`. |
| [plantillas/](plantillas/) | Vas a escribir un documento. Lee solo [su plantilla](#documentos). |

## Antes de empezar

1. Lee los argumentos: `$ARGUMENTS`. Si la primera palabra es una fase, el resto es el paso. Si no lo es, no hay fase y todo el texto es el paso. Si parece una fase mal escrita, pregunta cuál es.
2. Lee el roadmap de `docs/proceso.md`, los documentos de `docs/`, el glosario y el código pertinente.
3. Busca el paso en el roadmap y, en él, su camino.
4. Si falta el paso, el camino o la fase, sigue su caso, en ese orden.
5. Si falta una decisión previa que la fase necesita, para y avisa. Di cuál falta.
6. Lee el archivo de la fase y síguelo.

## Documentos

| Documento | Camino | Archivo | Plantilla |
|---|---|---|---|
| Spec | Spec-first y Spec-anchored | `docs/specs/S000N.<slug>/S000N.<slug>.spec.md` | [spec.md](plantillas/spec.md) |
| Petición | Spec-anchored | `docs/peticiones/P000N.<slug>.peticion.md` | [peticion.md](plantillas/peticion.md) |
| Escenarios | Spec-first y Spec-anchored | `docs/features/F000N-<slug>.feature`, uno por spec y con su mismo `<slug>` | [escenario.feature](plantillas/escenario.feature) |

- En Spec-less no hay archivos: el acuerdo queda en el chat.
- `N` es el siguiente número libre de cada tipo de archivo. El número de `F` puede ser distinto del número de `S`. `<slug>` es el nombre corto del paso, en minúsculas y con guiones.
- Si ya existe una spec para el paso, reanuda: actualiza ese archivo y reutiliza su ID. Haz lo mismo con su `.feature`. Conserva las decisiones y las ediciones manuales.

### Cómo usar una plantilla

1. La plantilla fija las secciones, su orden y sus textos fijos. No añadas, quites ni renombres secciones, salvo las que la plantilla marca como condicionales.
2. Sustituye cada marcador `{…}` por su valor real. Repite o quita los elementos de una lista según haga falta.
3. Borra las instrucciones de la plantilla. Ni ellas ni los marcadores llegan al documento.
4. Escribe solo las secciones de la fase actual. No dejes vacías las de las fases siguientes: no las pongas.
5. Los enlaces de la plantilla son relativos al documento final, no a la plantilla.
6. Al reanudar un documento con otra forma, no lo rehagas: aplica la plantilla solo a las secciones que escribes.

## Preguntas

1. Haz una pregunta cada vez, cerrada, con AskUserQuestion si existe. Ordénalas por impacto.
2. Ofrece opciones con sus ventajas y costes. Pon primero la recomendada.
3. Admite respuestas delegadas («decide tú») y abiertas («lo vemos después»). Anota las delegadas como decisión tuya con su motivo. Pon las abiertas en «Abierto», dentro de la sección de la fase.

## Al acabar la fase

1. Muestra el diff y los archivos nuevos.
2. Si la llamada trae una fase, para. No empieces la fase siguiente.
3. Si la llamada no trae fase, resume el acuerdo en una o dos frases y sigue con la siguiente fase pendiente. Para antes si queda abierta una decisión que esa fase necesita, y di cuál es.

## Reglas

- Usa solo los términos del glosario, también en los requisitos y los escenarios. Por ejemplo, «desarrollador», no «usuario».
- No inventes requisitos. Los datos de ejemplo van solo en los escenarios. Enlaza los documentos en vez de copiarlos.
- No hagas commit.
