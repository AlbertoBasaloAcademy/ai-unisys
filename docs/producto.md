# Producto de ai-unisys

> **Producto** (ficha del producto) · **Dominio**: qué se construye, para quién y para qué.
> Con qué tecnología: [tecnología](tecnologia.md). Cómo se trabaja: [proceso](proceso.md). Todos los documentos: [README.md](../README.md)

## Propuesta

Una aplicación interna para un equipo de desarrollo .NET. Usa los datos que el equipo ya tiene para ayudarle a decidir.

## Decidido en la reunión de arranque

> Fecha: 2026-12-09.

Estimar la duración de una tarea nueva a partir del histórico de tareas terminadas.

- **Entrada**: un CSV con el histórico de tareas y sus duraciones. Sin datos reales, usamos un CSV ficticio.
- **Tres capacidades**:
  1. **Ingerir** el CSV del histórico.
  2. **Dar métricas** sobre el histórico.
  3. **Estimar** la duración de una tarea nueva.
- **Reparto del trabajo** en la estimación:
  - La skill **clasifica** la tarea con un modelo (LLM).
  - El programa calcula la estimación con la categoría y el histórico.

## Abierto

- [ ] ¿Qué columnas tiene el CSV del histórico?
- [ ] ¿Qué categorías usa la clasificación?
- [ ] ¿Qué métricas necesita el equipo?
- [ ] ¿Qué datos reales tenemos y cuáles podemos compartir?
