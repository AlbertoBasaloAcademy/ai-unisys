---
name: formalizar
description: Escribe un documento de diseño a partir de una plantilla y de los documentos del proyecto.
disable-model-invocation: true
argument-hint: '[er | c4 | adr "<tema>"]'
---

# Formalizar

1. Lee `$ARGUMENTS`. Sin argumento, lista las plantillas de `plantillas/` y pregunta cuál usar.
2. Abre la plantilla elegida. Lee los documentos de producto, tecnología y proceso y el glosario.
3. Si falta información, haz una pregunta cerrada cada vez. Empieza por la de mayor impacto y pon primero la opción recomendada. Espera la respuesta.
4. Rellena la plantilla y escribe el archivo de `docs/` que indica. Muestra los cambios para revisión.
