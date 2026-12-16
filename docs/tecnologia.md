# Tecnología de ai-unisys

> **Tecnología** (plano técnico) · **Tecnología**: con qué se desarrolla, cómo se instala y dónde va cada cosa.
> Qué se construye: [producto](producto.md). Cómo se trabaja: [proceso](proceso.md). Todos los documentos: [README.md](../README.md)

## Propuesta

Un repo con el código, los documentos y las instrucciones del agente en `AGENTS.md` (y `CLAUDE.md` con `@AGENTS.md`).

## Decidido en la reunión de arranque

> Fecha: 2026-12-09.

- **Forma del producto**: una CLI en C#.
- **Tres comandos**: uno para ingerir el CSV, otro para las métricas y otro para estimar una duración.
- **Quién la llama**: el desarrollador directamente, o una skill de Claude. La skill clasifica la tarea con un modelo, llama a la CLI con la categoría y corrige la estimación ([reglas](producto.md#reglas-de-negocio)).

## Formato del histórico

- CSV con las columnas `id`, `description`, `category`, `duration` (unidad en [producto](producto.md#reglas-de-negocio)).
- El CSV ficticio está en `data/historico-ficticio.csv`, para que todos prueben la ingesta con los mismos datos.

## Comandos de la CLI

- `ingerir <csv>`, `metricas`, `estimar --categoria <c>` y `categorias` (lista las categorías del histórico para la skill).
- Los comandos van en español y sin tildes, según la regla de idioma de [proceso](proceso.md).
- La salida es solo texto legible; la skill la interpreta.

## Almacén del histórico

- La ingesta valida el CSV y guarda el histórico en `data/historico.json`, dentro del repo. Métricas y estimación leen ese JSON.
- La CLI se ejecuta desde la raíz del repo y usa esa ruta relativa. Motivo del JSON: [decisiones](decisiones.md#almacén-del-histórico-json-no-base-de-datos).

## Arquitectura

- **Contenedores**: la skill, la CLI y el almacén JSON del histórico. Sistemas externos: el modelo (Claude) y el gestor de tareas.
- .NET 10 con System.CommandLine.
- Capas Domain / Application / Cli, con el prefijo `AiUnisys`.
- Las capas son carpetas del proyecto `src/AiUnisys.Cli`: `Domain/`, `Application/` y `Cli/`. Cada una tiene su espacio de nombres: `AiUnisys.Domain`, `AiUnisys.Application` y `AiUnisys.Cli`. Dependencias permitidas: [componentes](arquitectura.md#componentes-de-la-cli).
- Carpetas: `src/`, `data/`, `docs/` y `.claude/skills/`. Cómo compilar y ejecutar: [proceso](proceso.md#compilar-y-ejecutar).

## Pruebas

- Por ahora sin pruebas.

## Estilo de código

- **Condiciones simples**: la condición de un `if` o de otra estructura condicional usa un solo comparador. Si hace falta más, se calcula antes en una variable con nombre. Ejemplo: `var estaEnRango = percentil is >= 0 and <= PercentilMaximo;` y después `if (!estaEnRango)`.
- **Sin números mágicos**: un número con significado va en una constante con nombre. Excepción: `0`, `1` y `-1` se pueden escribir directamente.
- Idioma de los identificadores: [proceso](proceso.md#decidido-en-la-reunión-de-arranque).

## Lint

- Reglas de estilo en `.editorconfig`, aplicadas con `dotnet format`. Cómo ejecutarlo: [proceso](proceso.md#compilar-y-ejecutar).

## Abierto

- [ ] ¿Qué entidades tiene cada capa? (M03 y M04)
- [ ] ¿Cuándo añadimos pruebas y con qué herramienta?
