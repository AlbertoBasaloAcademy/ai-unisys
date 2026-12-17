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

## Componentes de la CLI

> Decidido el 2026-12-15: las capas son carpetas de un solo proyecto, con este reparto de componentes. El almacén JSON va en la capa Cli. S0001 conecta ComandoIngerir, IngerirHistorico y AlmacenJson. S0003 conecta ComandoMetricas, CalcularMetricas y AlmacenJson. S0002 conecta ComandoCategorias con el mismo caso de uso, CalcularMetricas, y no muestra la media. S0004 conecta ComandoEstimar, EstimarDuracion y AlmacenJson. Program.cs registra los comandos `ingerir`, `categorias`, `metricas` y `estimar`.

```mermaid
flowchart LR
    Llamador["[Persona o contenedor] Desarrollador o Skill"]
    Csv["[Fichero] CSV del histórico"]
    Historico["[Almacén] Histórico · JSON local"]
    subgraph Cli["[Contenedor] CLI · .NET 10"]
        subgraph CapaCli["Capa Cli"]
            Comandos["[Componente] Comandos · System.CommandLine"]
            LectorCsv["[Componente] Lector del CSV"]
            AlmacenJson["[Componente] Almacén JSON"]
        end
        subgraph CapaApplication["Capa Application"]
            Casos["[Componente] Casos de uso"]
        end
        subgraph CapaDomain["Capa Domain"]
            Reglas["[Componente] Reglas y cálculos"]
        end
    end
    Llamador -->|Ejecuta un comando| Comandos
    Comandos -->|Pide las filas| LectorCsv
    LectorCsv -->|Lee| Csv
    Comandos -->|Pide la operación| Casos
    AlmacenJson -->|Implementa la interfaz de| Casos
    AlmacenJson -->|Crea y lee tareas de| Reglas
    AlmacenJson -->|Lee y guarda| Historico
    Casos -->|Valida, decide y calcula con| Reglas
```

- **Comandos**. Reciben los argumentos, llaman a los casos de uso y presentan el resultado: texto, avisos y código de salida.
- **Lector del CSV**. Separa el CSV en filas de campos de texto, con su número de línea. No valida las reglas de negocio.
- **Almacén JSON**. Es el único componente que lee y guarda el JSON. Implementa la interfaz que define Application.
- **Casos de uso**. Ordenan los pasos de cada comando, cuentan los resultados y piden cargar o guardar el histórico. No saben que es un JSON.
- **Reglas y cálculos**. Validan las tareas, deciden si un id repetido entra en el histórico y calculan las métricas y la estimación. La clase [Metricas](../src/AiUnisys.Cli/Domain/Metricas.cs) tiene los cálculos sobre las duraciones, el redondeo de las métricas a un decimal y la estimación: la mediana redondeada a horas enteras, con el ,5 hacia arriba. `Tarea` e `Historico` ya forman parte de Domain. `Tarea` tiene también la regla que normaliza la categoría, que usan `ingerir` y `estimar`.

### Dependencia permitida

```mermaid
flowchart LR
    Cli["Cli"] -->|Usa| Application["Application"]
    Application -->|Usa| Domain["Domain"]
    Cli -->|Usa sus tipos| Domain
```

- **Se admite**: `using AiUnisys.Domain` en un archivo de Application.
- **Se rechaza**: `using AiUnisys.Cli` o `using AiUnisys.Application` en un archivo de Domain, y `using AiUnisys.Cli` en uno de Application.
- Domain y Application no usan `Console` ni `File`.
- Cli usa los tipos de Domain, por ejemplo en el almacén JSON. Las reglas las pide a través de Application.

### Coste y aplazado

- **Coste**. El compilador no impide una dependencia prohibida. El equipo la revisa en cada cambio.
- **Aplazado**: un proyecto .NET por capa. Se revisa si hay una segunda interfaz o si se repiten dependencias prohibidas.
- **Aplazado**: una capa Infrastructure para el almacén JSON. Sin ella, al sustituir la CLI habría que mover ese componente.
