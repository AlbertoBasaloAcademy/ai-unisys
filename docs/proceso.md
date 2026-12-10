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
- **Idioma**: trabajamos en español. El código y los comandos van en inglés.

## Compilar y ejecutar

```bash
winget install --id Microsoft.DotNet.SDK.10 -e
dotnet build
dotnet format --verify-no-changes
dotnet run --project src/AiUnisys.Cli -- --help
```

## Roadmap

1. Comando `ingerir`.
2. Comando `categorias`.
3. Comando `metricas`.
4. Comando `estimar`.
5. Skill que clasifica la tarea y llama a la CLI.

## Changelog

> Una línea por módulo, al entrar su rama en `main`.

## Abierto

- [ ] Crear el `.editorconfig` del proyecto.
- [ ] ¿Cómo gestionamos los cambios: Spec-less, Spec-first o Spec-anchored?
- [ ] ¿Qué hacemos con las especificaciones cuando el cambio termina (borrarlas, archivarlas o mantenerlas)?
- [ ] ¿Qué documentos guardan el conocimiento del proyecto?
