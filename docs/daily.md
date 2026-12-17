# Daily

> Cierre del 17/12/2026 · Módulo M06 en curso en `M06-mantenimiento`. Aún no está en `main`.

## Hecho

- Skills nuevas: [refactorizar](../.claude/skills/refactorizar/SKILL.md), [documentar](../.claude/skills/documentar/SKILL.md) y [verificar](../.claude/skills/verificar/SKILL.md). `implementar` ya no escribe pruebas y `combinar` añade el módulo al changelog.
- Nombre más claro para el formato de un decimal en `ComandoMetricas` (S0003).
- README, [producto](producto.md), [tecnología](tecnologia.md) y [glosario](glosario.md) alineados con la aplicación. «Media» ya es un término y las reglas dicen que las métricas llevan un decimal.
- Hook [actividad](../.claude/hooks/actividad.mjs): anota en `tmp/` cada cierre de sesión y cada mensaje enviado, con su texto completo. `tmp/` no va a git.

## Siguiente

1. Corregir la [explicación de M06](explicaciones/M06-mantenimiento.html). Dice que el hook no guarda nada del chat, y ya no es cierto.
2. Verificar [S0003](specs/S0003.comando-metricas/S0003.comando-metricas.spec.md) con `/verificar`, en especial R4 (región en-US) y R7 (JSON sin permiso de lectura). Ningún requisito de las cinco specs está marcado.
3. Cerrar en S0003 las preguntas abiertas sobre la media y el decimal. El glosario y las reglas ya las responden.
4. Integrar M06 con `/combinar`. Añade también al [changelog](proceso.md#changelog) las líneas de M04 y M05, que faltan.

## Bloqueos

- Ninguno.

## Preguntas

- ¿Las pruebas e2e van en un proyecto aparte o en `tests/AiUnisys.Tests`?
- ¿Guardamos o borramos la transcripción `docs/2026-12-17-164320-desarrollar-s0002-….txt`? Está sin seguimiento en git.

> Última actividad: 17/12/2026 16:54 · Rama: `M06-mantenimiento`
