---
name: cerrar
description: Reescribe docs/daily.md con el estado actual del trabajo.
disable-model-invocation: true
---

# Cerrar

1. Lee `docs/daily.md` si existe. Busca el último cierre con `git log -1 --format=%H -G'^[^>[:space:]]' -- docs/daily.md`. El filtro descarta los commits que solo cambian la línea «Última actividad», que escribe el hook de cierre de sesión.
2. Lee los commits de todas las ramas locales desde el último cierre: `git log --branches --not <último-cierre>`. La primera vez: `git log --branches --not main`, o `git log HEAD` si solo existe `main`. Así entran también las ramas aparte, como un prototipo. Consulta `git status --short` y distingue cambios sin guardar de trabajo terminado.
3. Lee `AGENTS.md` y solo los documentos y el código que cambiaron y necesitas para el cierre. Usa el repo actual como única fuente.
4. Si necesitas aclarar qué sigue, haz una sola pregunta cerrada con la opción recomendada primero. Espera la respuesta.
5. Reescribe `docs/daily.md` en unas 20 líneas: **Hecho**, **Siguiente**, **Bloqueos** y **Preguntas**. Enlaza los documentos pertinentes. Si no hay bloqueos ni preguntas, indícalo.
6. Si falta la referencia en `AGENTS.md`, añade solo esta línea: «Al empezar, lee docs/daily.md.»
7. Deja los cambios para revisión. No hagas commit.
