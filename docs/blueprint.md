# Blueprint de ai-unisys

> **Blueprint** (plano técnico) · **Tecnología**: con qué se desarrolla, cómo se instala y dónde va cada cosa.
> Qué se construye: [brief](brief.md). Cómo se trabaja: [playbook](playbook.md). Todos los documentos: [README.md](../README.md)

## Propuesta

Un repo con el código, los documentos y las instrucciones del agente en `AGENTS.md` (y `CLAUDE.md` con `@AGENTS.md`).

## Idea de partida

> Un ejemplo. La reunión de arranque lo confirma o lo cambia.

- Una CLI en .NET 10 (System.CommandLine), que una skill puede llamar.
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

- [ ] ¿Qué tecnología y qué forma de producto (CLI, API u otra)?
- [ ] ¿Dónde guardamos los datos reales?
- [ ] ¿Qué entidades, comandos y capas? (M03 y M04)
