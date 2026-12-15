# Daily

> Cierre del 2026-12-15. Rama: `M03-especificaciones`.

## Hecho

- Los cinco pasos del [roadmap](proceso.md#roadmap) tienen spec con Problema, Solución y Verificación, y sus escenarios en [features](features/). Hoy se han completado tres:
  - [S0001](specs/S0001.comando-ingerir/S0001.comando-ingerir.spec.md), comando `ingerir`: la Verificación.
  - [S0004](specs/S0004.comando-estimar/S0004.comando-estimar.spec.md), comando `estimar`: las tres fases, con la petición [P0004](peticiones/P0004.duracion-de-una-tarea-nueva.peticion.md).
  - [S0005](specs/S0005.skill-estimar/S0005.skill-estimar.spec.md), skill `estimar`: las tres fases, con la petición [P0005](peticiones/P0005.estimar-desde-la-descripcion.peticion.md).
- La skill [especificar](../.claude/skills/especificar/SKILL.md) tiene fases, casos y plantillas en archivos separados. La fase y el paso son opcionales.
- Todo está subido al remoto. El código sigue siendo el prototipo: no hay nada implementado de las specs.

## Siguiente

- Cerrar las preguntas de abajo que afectan a S0001 y S0003.
- Combinar `M03-especificaciones` en `main` y añadir su línea al [changelog](proceso.md#changelog).
- Implementar `ingerir` (S0001), porque los demás comandos leen su JSON. Desde entonces, la skill `estimar` actual no funciona hasta implementar S0005.

## Bloqueos

- Ninguno.

## Preguntas

- ¿Qué hace `ingerir` si falta la ruta del CSV ([abierto](specs/S0001.comando-ingerir/S0001.comando-ingerir.spec.md#abierto-2))?
- ¿Qué categorías tiene el CSV ficticio ([abierto](glosario.md#abierto))?
- ¿Añadimos «Media» al glosario, y la media y el decimal a las reglas de negocio ([abierto](specs/S0003.comando-metricas/S0003.comando-metricas.spec.md#abierto))?
- El [changelog](proceso.md#changelog) no tiene la línea de M02, aunque la rama ya está en `main`.
