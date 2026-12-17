# Glosario de ai-unisys

> **Glosario** · **Dominio**: las palabras del negocio, con una sola definición cada una.
> Qué se construye: [producto](producto.md). Con qué tecnología: [tecnología](tecnologia.md). Cómo se trabaja: [proceso](proceso.md). Todos los documentos: [README.md](../README.md)

## Propuesta

Cada término tiene **una** definición. "No usar" indica sinónimos que evitamos para no crear confusión.

## Términos

> Ajustados al problema decidido en la reunión de arranque (2026-12-09). Pendientes de confirmar con la clase.

| Término | Definición | No usar |
|---|---|---|
| **Desarrollador** | Un miembro del equipo .NET. Es el usuario de la aplicación. | usuario, programador |
| **Tarea** | Una unidad de trabajo del equipo, con una descripción y una duración. | historia, ticket |
| **Duración** | El tiempo real que tardó una tarea terminada. | esfuerzo, coste |
| **Gestor de tareas** | La herramienta externa donde el equipo registra sus tareas (por ejemplo, Jira o Azure DevOps). De ella sale el CSV del histórico. | tracker, backlog |
| **Histórico** | Las tareas terminadas, con sus duraciones. Entra en la aplicación como CSV. Es la entrada de la estimación. | base de datos, log |
| **Ingesta** | Cargar el CSV del histórico en la aplicación. | importación, carga |
| **Categoría** | El tipo de una tarea. En el histórico viene del CSV. En una tarea nueva la asigna la skill con un modelo. | tipo, etiqueta |
| **Clasificación** | Asignar una categoría y una dificultad a una tarea. | etiquetado |
| **Dificultad** | Lo compleja que es una tarea nueva: fácil, normal o difícil. La asigna la skill con un modelo. | complejidad, nivel |
| **Factor** | El número por el que se multiplica la estimación según la dificultad. | coeficiente, peso |
| **Métrica** | Un valor calculado sobre el histórico (por ejemplo, la duración media por categoría). | estadística, KPI |
| **Estimación** | La duración que la aplicación predice para una tarea nueva, a partir de su categoría y del histórico. | previsión, inferencia, cálculo |
| **Estimación corregida** | La estimación multiplicada por el factor de la dificultad. La calcula la skill. | ajuste |
| **Mediana** | El valor central de las duraciones de una categoría, ordenadas de menor a mayor. | promedio |
| **Media** | La suma de las duraciones de una categoría, dividida entre su número de tareas. | promedio |
| **Paso del roadmap** | Una línea del roadmap. | |
| **Petición** | El porqué de un cambio: para quién es, qué necesidad cubre y qué resultado da. | intent |

## Abierto

- [x] El [CSV ficticio](../data/historico-ficticio.csv) incluye `analista`, `programador`, `analista-programador`, `testing` y `biztalk`. Las categorías disponibles dependen del histórico.
