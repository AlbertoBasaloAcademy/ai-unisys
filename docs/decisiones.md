# Decisiones técnicas

> **Decisiones** (ADR) · **Tecnología**: qué decidió el equipo, por qué y con qué consecuencias.
> Qué se construye: [producto](producto.md). Con qué tecnología: [tecnología](tecnologia.md). Piezas del sistema: [arquitectura](arquitectura.md).

## Forma del producto: CLI, no web ni API

- **Fecha**. 2026-12-09.
- **Decisión**. El producto es una CLI en C#. No hay aplicación web ni API.
- **Motivo**. La skill necesita llamar al programa de forma simple. Desde una skill, ejecutar un comando y leer su salida es lo más fácil: no hay que levantar un servidor ni hacer peticiones HTTP. El desarrollador también puede ejecutar la CLI directamente en su terminal.
- **Consecuencias**.
  - No hay servidor que desplegar ni mantener. La CLI se ejecuta en la máquina del desarrollador.
  - La interfaz son los comandos `ingerir`, `categorias`, `metricas` y `estimar` ([comandos](tecnologia.md#comandos-de-la-cli)).
  - La salida es texto legible, y la skill debe interpretarlo.
  - Si en el futuro otra aplicación necesita estimar, habrá que añadir una API.

## Almacén del histórico: JSON, no base de datos

- **Fecha**. 2026-12-09.
- **Decisión**. La ingesta guarda el histórico en un fichero JSON. No hay base de datos.
- **Motivo**. Un fichero JSON facilita el desarrollo: no hay que instalar ni configurar un servidor de base de datos, y se lee y se revisa con cualquier editor. Además, el equipo puede compartir el histórico con git, junto con el código.
- **Consecuencias**.
  - El fichero JSON está en el repo y entra en los commits.
  - Todo el equipo usa el mismo histórico después de un `git pull`.
  - Si dos desarrolladores hacen la ingesta a la vez, puede haber conflictos de merge en el JSON.
  - El JSON sirve para un histórico pequeño. Con muchas tareas, habrá que revisar esta decisión.

## Reparto del trabajo entre la skill y la CLI

- **Fecha**. 2026-12-09.
- **Decisión**. La skill clasifica la tarea con un modelo: le asigna una categoría y una dificultad. La CLI calcula la estimación con la categoría y el histórico. La skill corrige esa estimación con el factor de la dificultad.
- **Motivo**. Clasificar una descripción en texto libre pide un modelo de lenguaje. Calcular con el histórico pide un resultado exacto y repetible. Con este reparto, cada pieza hace lo que hace bien: el modelo interpreta y la CLI calcula. Así la estimación con la misma categoría da siempre el mismo valor.
- **Consecuencias**.
  - La CLI no depende del modelo. El desarrollador la puede usar directamente, sin la skill.
  - La CLI expone la lista de categorías (`categorias`), porque la skill debe elegir una que exista en el histórico.
  - La salida de la CLI es texto legible, y la skill debe interpretarlo.
  - La calidad de la estimación depende de la clasificación del modelo. Si el modelo se equivoca de categoría, la estimación es mala.
  - La corrección por dificultad está en la skill. Por eso la CLI sola da la estimación sin corregir.
