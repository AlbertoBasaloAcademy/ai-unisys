# Tecnología de ai-unisys

> **Tecnología** (plano técnico) · **Tecnología**: con qué se desarrolla, cómo se instala y dónde va cada cosa.
> Qué se construye: [producto](producto.md). Cómo se trabaja: [proceso](proceso.md). Todos los documentos: [README.md](../README.md)

## Propuesta

Un repo con el código, los documentos y las instrucciones del agente en `AGENTS.md` (y `CLAUDE.md` con `@AGENTS.md`).

## Decidido en la reunión de arranque

> Fecha: 2026-12-09.

- **Forma del producto**: una CLI en C#.
- **Tres comandos**: uno para ingerir el CSV, otro para las métricas y otro para estimar una duración.
- **Quién la llama**: una skill de Claude. La skill clasifica la tarea con un modelo y después llama a la CLI con la categoría.

## Idea de partida (sin confirmar)

> Detalles técnicos que la reunión no ha cambiado. Se confirman al empezar a programar.

- .NET 10 con System.CommandLine.
- Capas Domain / Application / CLI, con el prefijo `AiUnisys`.
- Pruebas con xUnit; las E2E ejecutan la CLI.
- Carpetas: `src/`, `tests/`, `docs/` y `.claude/skills/`.

```bash
winget install --id Microsoft.DotNet.SDK.10 -e
dotnet build
dotnet test
dotnet run --project src/AiUnisys.Cli -- --help
```

## Abierto

- [ ] ¿Dónde guarda la CLI el histórico ingerido (fichero, base de datos local u otro)?
- [ ] ¿Nombres y parámetros exactos de los tres comandos?
- [ ] ¿Qué entidades y capas? (M03 y M04)
