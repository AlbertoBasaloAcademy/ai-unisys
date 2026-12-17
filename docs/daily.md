# Daily

> Cierre del 17/12/2026 · Módulo M05 terminado. `M05-pruebas` integrada en `main`. Rama siguiente: `M06-mantenimiento`.

## Hecho

- Comandos `categorias` ([S0002](specs/S0002.comando-categorias/S0002.comando-categorias.spec.md)) y `estimar` ([S0004](specs/S0004.comando-estimar/S0004.comando-estimar.spec.md)). La CLI ya tiene sus cuatro comandos. Pasan las 66 pruebas unitarias de Domain y Application.
- Skill [estimar](../.claude/skills/estimar/SKILL.md) de [S0005](specs/S0005.skill-estimar/S0005.skill-estimar.spec.md): recibe una descripción y da la estimación corregida. Ensayo manual correcto. No se probó un fallo del comando `estimar`.
- Histórico con las 20 tareas ficticias en `data/historico.json`. Va en el repo por decisión del equipo.
- [Explicación del módulo M05](explicaciones/M05-pruebas.html).

## Siguiente

1. Añadir M04 y M05 al [changelog](proceso.md#changelog).
2. **Lecciones de mantenimiento (M06)**: refactorizar el código y una skill, mantener la documentación y seguir un requisito hasta su prueba. El material no está en la rama: lo quitó `acf68ef` y se puede recuperar de `42576e2`.
3. **Pruebas e2e**: lanzar la CLI como proceso en una carpeta temporal. Incluir de S0003 la región en-US (R4) y el JSON sin permiso de lectura (R7). Guía: [M05-L02-P2](../curso/M05/M05-L02-P2.demo.md).
4. Marcar los requisitos de las specs cuando haya evidencias. Ninguno está marcado.

## Bloqueos

- Ninguno.

## Preguntas

- ¿Las pruebas e2e van en un proyecto aparte o en `tests/AiUnisys.Tests`?
- ¿Añadimos «Media» al glosario, y la media y el decimal a las reglas de negocio de S0003?
