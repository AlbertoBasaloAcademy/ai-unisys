# Daily

> Cierre del 2026-12-10. Rama: `M02-analisis`.

## Hecho

- Documentación completa: [producto](producto.md), [tecnología](tecnologia.md), [proceso](proceso.md), [glosario](glosario.md), [modelo de datos](modelo-datos.md), [arquitectura](arquitectura.md) y [decisiones](decisiones.md).
- Prototipo de la CLI en [Program.cs](../src/AiUnisys.Cli/Program.cs): lee el histórico en CSV, calcula la mediana por categoría y da la estimación de la categoría pedida. Valida la categoría y lista las válidas.
- La CLI compila. Los errores de [errores.md](errores.md) ya están corregidos.
- Skills nuevas o cambiadas: `estimar` (pasa la categoría a la CLI y el modelo la puede invocar), `cerrar` y `explicar`.
- Sin guardar: la skill `cerrar` escribe ahora en `docs/daily.md`, no en `docs/progreso.md`.

## Siguiente

- Guardar el cambio de la skill `cerrar` y este cierre.
- Seguir el roadmap de [proceso](proceso.md#roadmap): convertir el prototipo en los comandos `ingerir`, `categorias`, `metricas` y `estimar`.
- Al terminar el módulo, combinar `M02-analisis` en `main` y añadir su línea al changelog.
- Empezar el módulo `M03-Especificaciones` y seguir con el curso

## Bloqueos

Necesitamos un CSV de ejemplo con datos realistas.

## Preguntas

- El prototipo lee el CSV en cada ejecución, pero la [decisión](decisiones.md#almacén-del-histórico-json-no-base-de-datos) dice que la ingesta guarda el histórico en JSON. ¿Cuándo aplicamos esa decisión?
- La skill `estimar` aún no clasifica la tarea ni corrige por dificultad, como pide la [decisión del reparto](decisiones.md#reparto-del-trabajo-entre-la-skill-y-la-cli).
- Siguen abiertos los puntos de [proceso](proceso.md#abierto).
