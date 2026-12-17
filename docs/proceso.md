# Proceso de ai-unisys

> **Proceso** (manual de trabajo) · **Ingeniería**: cómo se desarrolla, a lo largo de todo el ciclo de vida.
> Qué se construye: [producto](producto.md). Con qué tecnología: [tecnología](tecnologia.md). Todos los documentos: [README.md](../README.md)

## Propuesta

Los alumnos representan a la empresa: ellos deciden cómo se trabaja.

## Decidido en la reunión de arranque

> Fecha: 2026-12-09.

- **Control de versiones**: git.
- **Ramas**: una rama por módulo del curso (por ejemplo, `M01-fundamentos`), no una por funcionalidad. La rama entra en `main` al terminar el módulo.
- **Commits**: cada funcionalidad va en commits con Conventional Commits.
- **Idioma**: trabajamos en español, también en el código y en los comandos de la CLI. Los identificadores van sin tildes. Siguen en inglés los nombres de las capas (`Domain`, `Application`, `Cli`) y las columnas del [CSV](tecnologia.md#formato-del-histórico).

## Compilar y ejecutar

```bash
winget install --id Microsoft.DotNet.SDK.10 -e
dotnet build
dotnet test
dotnet format --verify-no-changes
dotnet run --project src/AiUnisys.Cli -- --help
```

## Roadmap

1. Comando `ingerir`. Camino: Spec-first ([S0001](specs/S0001.comando-ingerir/S0001.comando-ingerir.spec.md)).
2. Comando `categorias`. Camino: Spec-first, anclada a [P0003](peticiones/P0003.precision-de-las-metricas.peticion.md) ([S0002](specs/S0002.comando-categorias/S0002.comando-categorias.spec.md)).
3. Comando `metricas`. Camino: Spec-anchored ([P0001](peticiones/P0001.comando-metricas.peticion.md), [P0002](peticiones/P0002.dispersion-por-categoria.peticion.md), [P0003](peticiones/P0003.precision-de-las-metricas.peticion.md), [S0003](specs/S0003.comando-metricas/S0003.comando-metricas.spec.md)).
4. Comando `estimar`. Camino: Spec-anchored ([P0004](peticiones/P0004.duracion-de-una-tarea-nueva.peticion.md), [S0004](specs/S0004.comando-estimar/S0004.comando-estimar.spec.md)).
5. Skill que clasifica la tarea y llama a la CLI. Camino: Spec-anchored ([P0005](peticiones/P0005.estimar-desde-la-descripcion.peticion.md), [S0005](specs/S0005.skill-estimar/S0005.skill-estimar.spec.md)).

## Changelog

> Una línea por módulo, al entrar su rama en `main`.

- **M01-fundamentos** (2026-12-10): decisiones de la reunión de arranque, reglas del agente, skills `guardar` y `combinar`, y proyecto de consola de la CLI.
- **M02-analisis** (2026-12-10): documentos de producto, tecnología, proceso y glosario, y prototipo que estima con la mediana por categoría.
- **M03-especificaciones** (2026-12-15): skill `especificar`, y specs con escenarios de los cinco pasos del roadmap.
- **M04-desarrollo** (2026-12-16): comando `ingerir` en lugar del prototipo, cálculo de métricas en la capa Domain, y skills `implementar` y `revisar`.
- **M05-pruebas** (2026-12-17): comandos `metricas`, `categorias` y `estimar`, pruebas unitarias con xUnit, y skills `probar`, `desarrollar` y `estimar` desde la descripción de la tarea.
- **M06-mantenimiento** (2026-12-17): skills `refactorizar`, `documentar` y `verificar`, documentos alineados con la aplicación, y registro automático de la actividad con hooks.

## Abierto

- [ ] Crear el `.editorconfig` del proyecto.
- [ ] ¿Cómo gestionamos los cambios: Spec-less, Spec-first o Spec-anchored?
- [ ] ¿Qué hacemos con las especificaciones cuando el cambio termina (borrarlas, archivarlas o mantenerlas)?
- [ ] ¿Qué documentos guardan el conocimiento del proyecto?
