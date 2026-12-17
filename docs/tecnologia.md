# Tecnología de ai-unisys

> **Tecnología** (plano técnico) · **Tecnología**: con qué se desarrolla, cómo se instala y dónde va cada cosa.
> Qué se construye: [producto](producto.md). Cómo se trabaja: [proceso](proceso.md). Todos los documentos: [README.md](../README.md)

## Propuesta

Un repo con el código, los documentos y las instrucciones del agente en `AGENTS.md` (y `CLAUDE.md` con `@AGENTS.md`).

## Decidido en la reunión de arranque

> Fecha: 2026-12-09.

- **Forma del producto**: una CLI en C#.
- **Cuatro comandos**: ver [comandos de la CLI](#comandos-de-la-cli).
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

- **Contenedores** y sistemas externos: [arquitectura](arquitectura.md#contenedores).
- .NET 10 con System.CommandLine.
- Capas Domain / Application / Cli, con el prefijo `AiUnisys`.
- Las capas son carpetas del proyecto `src/AiUnisys.Cli`: `Domain/`, `Application/` y `Cli/`. Cada una tiene su espacio de nombres: `AiUnisys.Domain`, `AiUnisys.Application` y `AiUnisys.Cli`. Dependencias permitidas: [componentes](arquitectura.md#componentes-de-la-cli).
- Carpetas: `src/`, `tests/`, `data/`, `docs/` y `.claude/skills/`. Cómo compilar y ejecutar: [proceso](proceso.md#compilar-y-ejecutar).

## Pruebas

- Pruebas unitarias con xUnit, en el proyecto `tests/AiUnisys.Tests`. Empezamos por la capa Domain.
- Las carpetas reflejan las capas: `Domain/Metricas.cs` se prueba en `tests/AiUnisys.Tests/Domain/MetricasTests.cs`.
- Las pruebas se llaman `<Metodo>_<Caso>_<Resultado>`. Las que cubren un requisito llevan `[Trait("Requisito", "S0001-R4")]`.
- Cada prueba sigue el patrón AAA, con los comentarios `// Arrange`, `// Act` y `// Assert`. Arrange se omite si los datos llegan por parámetros.
- Sin librerías de mocks: los almacenes falsos se escriben a mano.
- La skill [probar](../.claude/skills/probar/SKILL.md) genera las pruebas, las ejecuta y corrige los fallos. Cómo ejecutarlas: [proceso](proceso.md#compilar-y-ejecutar).

## Estilo de código

- **Condiciones simples**: la condición de un `if` o de otra estructura condicional usa un solo comparador. Si hace falta más, se calcula antes en una variable con nombre. Ejemplo: `var estaEnRango = percentil is >= 0 and <= PercentilMaximo;` y después `if (!estaEnRango)`.
- **Sin números mágicos**: un número con significado va en una constante con nombre. Excepción: `0`, `1` y `-1` se pueden escribir directamente.
- Idioma de los identificadores: [proceso](proceso.md#decidido-en-la-reunión-de-arranque).

## Lint

- Reglas de estilo en `.editorconfig` ([pendiente de crear](proceso.md#abierto)), aplicadas con `dotnet format`. Cómo ejecutarlo: [proceso](proceso.md#compilar-y-ejecutar).

## Abierto

- [x] ¿Qué entidades tiene cada capa? Ver [componentes](arquitectura.md#componentes-de-la-cli).
- [x] Pruebas unitarias desde M05, con xUnit. Ver [pruebas](#pruebas).
