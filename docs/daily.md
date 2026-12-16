# Daily

> Cierre del 16/12/2026 · Rama `M05-pruebas`, subida al remoto.

## Hecho

- M04 revisado e integrado en `main` ([revisión](revisiones/M04-desarrollo.md)).
- Proyecto de pruebas `tests/AiUnisys.Tests` con xUnit y el patrón AAA ([reglas](tecnologia.md#pruebas)). Pasan las 50 pruebas unitarias de Domain y Application.
- Skills [probar](../.claude/skills/probar/SKILL.md) y [desarrollar](../.claude/skills/desarrollar/SKILL.md). La segunda implementa una spec y la prueba, con un máximo de 3 vueltas.
- Comando `metricas` de [S0003](specs/S0003.comando-metricas/S0003.comando-metricas.spec.md), desarrollado en una vuelta. Ensayo manual correcto con el CSV ficticio.
- Corregidos el desbordamiento de la mediana y las tildes al redirigir la salida.

## Siguiente

- **Pruebas e2e**: lanzar la CLI como proceso en una carpeta temporal y comprobar las dos salidas, el código y el JSON. Guía: [M05-L02-P2](../curso/M05/M05-L02-P2.demo.md).
- Empezar por los escenarios de [ingerir](features/F0004-comando-ingerir.feature) y seguir con los de [metricas](features/F0002-comando-metricas.feature). Incluir lo que falta de S0003: la región en-US (R4) y el JSON sin permiso de lectura (R7).
- Marcar los requisitos de S0001 y S0003 cuando las pruebas e2e los verifiquen.
- Desarrollar S0002 y S0004.

## Bloqueos

- Ninguno para las pruebas e2e. La skill `/estimar` sigue sin funcionar: llama al prototipo retirado y necesita S0002, S0004 y S0005.

## Preguntas

- ¿Las pruebas e2e van en un proyecto aparte o en `tests/AiUnisys.Tests`?
- ¿Añadimos «Media» al glosario, y la media y el decimal a las reglas de negocio de S0003?
