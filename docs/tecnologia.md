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

## Formato del histórico

- CSV con las columnas `id`, `description`, `category`, `duration` (unidad en [producto](producto.md#reglas-de-negocio)).

## Comandos de la CLI

- `ingerir <csv>`, `metricas`, `estimar --categoria <c>` y `categorias` (lista las categorías del histórico para la skill).
- Los comandos van en español y sin tildes, como excepción a la regla de idioma de [proceso](proceso.md).
- La salida es solo texto legible; la skill la interpreta.

## Almacén del histórico

- La ingesta valida el CSV y guarda el histórico en un fichero JSON local. Métricas y estimación leen ese JSON.

## Arquitectura

- .NET 10 con System.CommandLine.
- Capas Domain / Application / Cli, con el prefijo `AiUnisys`.
- Carpetas: `src/`, `docs/` y `.claude/skills/`. Cómo compilar y ejecutar: [proceso](proceso.md#compilar-y-ejecutar).

## Pruebas

- Por ahora sin pruebas.

## Lint

- Reglas de estilo en `.editorconfig`, aplicadas con `dotnet format`. Cómo ejecutarlo: [proceso](proceso.md#compilar-y-ejecutar).

## Abierto

- [ ] ¿Ruta del fichero JSON del histórico?
- [ ] ¿Qué entidades tiene cada capa? (M03 y M04)
- [ ] ¿Cuándo añadimos pruebas y con qué herramienta?
