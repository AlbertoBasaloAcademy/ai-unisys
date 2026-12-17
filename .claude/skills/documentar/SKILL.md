---
name: documentar
description: Contrasta los documentos principales con el código, las pruebas, las specs y el uso de la aplicación. Informa de las diferencias con su evidencia, propone el cambio mínimo y edita solo lo acordado. En modo legacy, propone borradores de los documentos ausentes.
argument-hint: '[legacy]'
disable-model-invocation: true
---

# Documentar

Uso: `/documentar [legacy]`. Argumentos: `$ARGUMENTS`.

Sin argumento, revisa los documentos principales que existen. Con `legacy`, propone además un borrador de cada uno que falte. Con otro argumento, pregunta cuál de los dos modos se quiere y espera.

**Primero informa.** No edites ni crees ningún documento antes de que la persona decida.

## Documentos principales

Revisa solo estos cinco. Cada dato va en el documento responsable, y los demás lo enlazan.

| Documento | Responde a |
|---|---|
| `README.md` | Qué es el repo y dónde está cada cosa. Es la entrada: resume y enlaza |
| `docs/producto.md` | Qué se construye, para quién y con qué reglas de negocio |
| `docs/tecnologia.md` | Con qué se desarrolla, cómo se instala y dónde va cada cosa |
| `docs/arquitectura.md` | Qué piezas tiene el sistema, cómo se comunican y qué dependencias se permiten |
| `docs/glosario.md` | Qué significa cada palabra del negocio, con una sola definición |

Si un documento declara su propósito en la cabecera, manda la cabecera.

## 1. Prepara

1. Ejecuta `git status --short` y anota los cambios previos. No son tuyos: no los deshagas.
2. Comprueba cuáles de los cinco documentos existen y léelos enteros. Sin `legacy`, anota los ausentes en el informe y no propongas borradores.
3. Lee `AGENTS.md`, y `docs/proceso.md` y `docs/decisiones.md` si existen. Sirven de contexto: no se revisan ni se editan.

## 2. Reúne la evidencia

Contrasta cada afirmación comprobable de los documentos con estas fuentes:

- **Código**: comandos, reglas, capas, dependencias, versiones y rutas.
- **Pruebas**: el comportamiento que comprueban. Ejecuta `dotnet test` y anota el resultado.
- **Specs**: las reglas y los requisitos de `docs/specs/`, con sus peticiones y escenarios si hacen falta.
- **Uso**: la ayuda de la aplicación y la salida de sus comandos, con el código de salida.

Al usar la aplicación, no escribas en los datos del repo. Ejecuta los comandos desde una carpeta temporal fuera del repo, con una copia de los datos y la ruta absoluta del proyecto.

Busca también en sentido contrario: lo importante que existe en las fuentes y no está en ningún documento. Comprueba además los enlaces rotos, los datos duplicados entre documentos y los términos que no siguen el glosario.

Si una fuente no existe o no se puede ejecutar, dilo en el informe y sigue con las demás.

## 3. Clasifica los hallazgos

Pon cada hallazgo en un solo grupo:

| Grupo | Cuándo | Qué haces |
|---|---|---|
| **Hecho observable** | Se ve en un archivo o en la salida de un comando | Propón el cambio si el documento no coincide |
| **Inferencia** | Lo deduces de varios hechos, pero nada lo dice | Explica de qué hechos sale y pide confirmación |
| **Pregunta** | Falta evidencia, o las fuentes se contradicen | Déjala abierta. No elijas una respuesta |

El comportamiento por sí solo no fija una regla. Que el código haga algo es un hecho; que deba hacerlo lo dice una spec, una decisión o una persona. Si el código contradice una regla escrita, no cambies la regla para que coincida: puede ser un defecto. Va como pregunta.

Cita la evidencia de cada hallazgo con archivo y ubicación: `ruta:línea`, o la sección si es un documento. Si sale del uso, da el comando y su salida. Sin cita, no es un hecho.

## 4. Informa y propón

Muestra el informe en el chat, sin crear archivos:

- **Alcance**: el modo, los documentos revisados, los ausentes y las fuentes que no se pudieron consultar.
- **Hechos, inferencias y preguntas**: una tabla por grupo, con un número por hallazgo (`H1`, `I1`, `P1`), el documento y su ubicación, lo que dice, lo que muestra la evidencia y la cita.
- **Cambios propuestos**: de cada uno, el número del hallazgo, el documento responsable y el texto de antes y de después.

Cada cambio propuesto es el mínimo:

- Cambia la frase o la fila afectada. No reescribas el documento ni mejores el estilo.
- Si el dato ya está en otro documento, enlázalo. No lo copies.
- Conserva el formato, el tono y las secciones del documento.

Si todo coincide, dilo. No inventes cambios.

### Solo en modo legacy

Muestra en el chat un borrador de cada documento principal ausente:

- Respeta su propósito y sigue el formato de los documentos que existen.
- Escribe como afirmaciones solo los hechos, con su cita. Marca cada inferencia con **Por confirmar**.
- Pon lo que no tiene evidencia en la sección `## Abierto`, como pregunta. No rellenes huecos.
- En `producto.md`, no conviertas en regla de negocio un comportamiento que solo está en el código.

Si no falta ninguno, dilo y sigue con la revisión normal.

**Detente aquí.** Si hay propuestas, haz una pregunta cerrada: aplicar todas, aplicar algunas por su número o no aplicar ninguna. Pregunta también las inferencias que cambien una propuesta. Sin un sí claro, no edites.

## 5. Aplica lo acordado

1. Edita solo los documentos principales y solo con los cambios aceptados. Crea un documento ausente solo si la persona aceptó su borrador.
2. Una inferencia confirmada se escribe como hecho. Una sin confirmar no se aplica, salvo como pregunta abierta si la persona lo acepta.
3. Si al editar ves que hace falta otro cambio, para y pregunta.
4. Comprueba que funcionan los enlaces que has tocado. Muestra el `git diff` de los documentos editados y el contenido de los nuevos.
5. Comprueba con `git status --short` que no has cambiado ningún otro archivo.

Termina con un resumen: los cambios aplicados, los rechazados y las preguntas que siguen abiertas.

## Límites

- No modifiques código, pruebas, peticiones, specs ni decisiones. Si el error está ahí, anótalo en el informe.
- No edites otros documentos, como `docs/proceso.md` o `docs/daily.md`. Si necesitan un cambio, dilo.
- No presentes una inferencia como un hecho ni cierres una pregunta sin respuesta de la persona.
- No hagas commit, merge ni push, aunque `AGENTS.md` pida un commit por paso. Los cambios esperan a la revisión.
