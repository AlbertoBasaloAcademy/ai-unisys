# Producto de ai-unisys

> **Producto** (ficha del producto) · **Dominio**: qué se construye, para quién y para qué.
> Con qué tecnología: [tecnología](tecnologia.md). Cómo se trabaja: [proceso](proceso.md). Todos los documentos: [README.md](../README.md)

## Propuesta

Una aplicación interna para un equipo de desarrollo .NET. Usa los datos que el equipo ya tiene para ayudarle a decidir.

## Decidido en la reunión de arranque

> Fecha: 2026-12-09.

Estimar la duración de una tarea nueva a partir del histórico de tareas terminadas.

- **Usuario**: el desarrollador del equipo. Llama a la CLI directamente o usa la skill desde Claude Code.
- **Entrada**: un CSV con el histórico de tareas y sus duraciones ([formato](tecnologia.md#formato-del-histórico)). El desarrollador lo exporta del gestor de tareas del equipo (por ejemplo, Jira o Azure DevOps). Sin datos reales, usamos un CSV ficticio.
- **Tres capacidades**:
  1. **Ingerir** el CSV del histórico.
  2. **Dar métricas** sobre el histórico.
  3. **Estimar** la duración de una tarea nueva.
- **Reparto del trabajo** en la estimación:
  - La skill **clasifica** la tarea con un modelo (LLM): le asigna una categoría y una dificultad.
  - El programa calcula la estimación con la categoría y el histórico.
  - La skill **corrige** la estimación según la dificultad.

## Reglas de negocio

- La duración se mide en horas enteras, sin decimales.
- La estimación es la mediana de las duraciones de la categoría, redondeada a horas enteras.
- Si la categoría no tiene tareas en el histórico, la CLI no estima: muestra un error claro.
- La ingesta añade al histórico las tareas con id nuevo y conserva las que ya existen.
- La ingesta salta las filas no válidas (falta un campo o la duración no es un entero positivo) y avisa de cada una.
- Las categorías válidas son las que existen en el histórico. La skill pide esa lista a la CLI y elige una.
- Las métricas dan la mediana y la media de la duración por categoría, con un decimal.
- La dificultad es fácil, normal o difícil. Sus factores son 0,75, 1 y 1,5.
- La estimación corregida es la estimación multiplicada por el factor de la dificultad, redondeada a horas enteras.
- Al redondear a horas enteras, un resultado que acaba en ,5 sube.

## Abierto

- [ ] ¿Qué datos reales tenemos y cuáles podemos compartir?
- [ ] ¿Qué gestor de tareas usa el equipo?
