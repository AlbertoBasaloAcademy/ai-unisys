# Arquitectura

> **Arquitectura** (vistas C4) · **Tecnología**: las piezas del sistema y cómo se comunican.
> Qué se construye: [producto](producto.md). Con qué tecnología: [tecnología](tecnologia.md). Las palabras: [glosario](glosario.md).

## Contexto

```mermaid
flowchart LR
    Desarrollador["[Persona] Desarrollador"]
    AiUnisys["[Sistema] ai-unisys"]
    GestorTareas["[Sistema externo] Gestor de tareas"]
    Modelo["[Sistema externo] Modelo · Claude"]
    Desarrollador -->|Exporta el CSV del histórico| GestorTareas
    Desarrollador -->|Hace la ingesta y pide métricas y estimaciones| AiUnisys
    AiUnisys -->|Clasifica la tarea| Modelo
```

El desarrollador del equipo usa ai-unisys para estimar la duración de una tarea nueva. Exporta el histórico como CSV desde el gestor de tareas del equipo y hace la ingesta. Después pide métricas y estimaciones. Para clasificar una tarea, ai-unisys usa un modelo externo (Claude). El modelo le asigna una categoría y una dificultad.

## Contenedores

```mermaid
flowchart LR
    Desarrollador["[Persona] Desarrollador"]
    Modelo["[Sistema externo] Modelo · Claude"]
    subgraph AiUnisys["[Sistema] ai-unisys"]
        Skill["[Contenedor] Skill · Claude Code"]
        Cli["[Contenedor] CLI · .NET 10"]
        Historico["[Almacén] Histórico · JSON local"]
    end
    Desarrollador -->|Pide una estimación| Skill
    Desarrollador -->|Ingiere el CSV y pide métricas| Cli
    Skill -->|Clasifica la tarea| Modelo
    Skill -->|Pide categorías y estimación| Cli
    Cli -->|Lee y guarda| Historico
```

- **Skill**. Recibe la descripción de una tarea nueva. Pide a la CLI la lista de categorías. Pide al modelo la categoría y la dificultad de la tarea. Pide a la CLI la estimación de esa categoría y la corrige con el factor de la dificultad ([reglas](producto.md#reglas-de-negocio)).
- **CLI**. Tiene los comandos `ingerir`, `categorias`, `metricas` y `estimar` ([comandos](tecnologia.md#comandos-de-la-cli)). El desarrollador la llama directamente o a través de la skill. Su salida es texto legible.
- **Histórico**. Fichero JSON local con las tareas de la ingesta. Solo la CLI lo lee y lo escribe.
