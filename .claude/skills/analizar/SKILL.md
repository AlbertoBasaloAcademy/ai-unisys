---
name: analizar
description: Analiza el proyecto con preguntas cerradas y escribe las respuestas en los documentos de producto, tecnología, proceso y glosario.
disable-model-invocation: true
---

# Analizar

1. Lee `docs/producto.md`, `docs/tecnologia.md`, `docs/proceso.md`, `docs/glosario.md` y el código pertinente.
2. Busca huecos. Omite lo que ya respondan los documentos o el código.
3. Ordena las preguntas por impacto. Haz una cada vez, cerrada, con AskUserQuestion si existe.
4. Pon primero la opción recomendada y espera mi respuesta.
5. Escribe cada respuesta al recibirla. Cada dato va en un solo documento; los demás enlazan.
   - Producto: requisitos funcionales y no funcionales generales y reglas de negocio.
   - Tecnología: formato de archivos, arquitectura, estrategia de pruebas y de lint.
   - Proceso: cómo ejecutar build, lint y pruebas, roadmap y changelog.
   - Glosario: define cada término nuevo.
6. En tecnología y proceso, escribe solo el rumbo: una o dos líneas por tema.
7. Pon lo pendiente o lo que pide más detalle en «Abierto» del documento que corresponda.
8. Usa los documentos existentes. No inventes requisitos ni hagas commit.
