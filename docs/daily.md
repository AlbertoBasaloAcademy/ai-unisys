# Daily

> Cierre del 2026-12-14. Rama: `M03-especificaciones`.

## Hecho

- `M02-analisis` está combinada en `main`.
- Hay una skill nueva, `especificar`, con tres fases: `problema`, `solucion` y `verificacion`. También tiene tres caminos: Spec-less, Spec-first y Spec-anchored. La [verificación](../.claude/skills/especificar/SKILL.md#fase-verificacion) usa EARS oficial, con 9 requisitos como tope.
- Specs de los pasos 1 a 3 del [roadmap](proceso.md#roadmap):
  - [S0001](specs/S0001.comando-ingerir/S0001.comando-ingerir.spec.md) tiene Problema y Solución.
  - [S0002](specs/S0002.comando-categorias/S0002.comando-categorias.spec.md) y [S0003](specs/S0003.comando-metricas/S0003.comando-metricas.spec.md) también tienen Verificación.
- Hay tres [peticiones](peticiones/) de `metricas`. «Petición» sustituye a «intent» en el [glosario](glosario.md).
- Sin guardar: la explicación del módulo, [M03-especificaciones.html](explicaciones/M03-especificaciones.html).

## Siguiente

- Revisar y guardar la explicación de M03.
- Crear plantillas para la skill `especificar`: la spec y la petición.
- Escribir los escenarios en Gherkin, en archivos `.feature`, para los requisitos de S0002 y S0003.
- Escribir la Verificación de S0001.

## Bloqueos

- Ninguno.

## Preguntas

- «Media» no está en el glosario ni en las reglas de negocio, y S0003 la usa ([abierto](specs/S0003.comando-metricas/S0003.comando-metricas.spec.md#abierto)).
- El [changelog](proceso.md#changelog) no tiene la línea de M02, aunque la rama ya está en `main`.
- ¿Dónde van los `.feature`: junto a cada spec o en una carpeta común?
