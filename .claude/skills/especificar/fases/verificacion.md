# Fase verificacion

Escribe los requisitos en EARS y los escenarios en Gherkin que los prueban.

1. Exige una solución acordada: la sección Solución de la spec o, en Spec-less, el acuerdo del chat. Si no la hay, para y pide `/especificar solucion <paso>`.
2. Escribe los [requisitos](#requisitos). En Spec-first y Spec-anchored van en la sección Verificación de la spec, la última, con la [plantilla](../plantillas/spec.md). En Spec-less, en el chat.
3. Escribe los [escenarios](#escenarios). En Spec-first y Spec-anchored van en el archivo `.feature`, con su [plantilla](../plantillas/escenario.feature), enlazado desde Verificación. En Spec-less, en el chat.
4. Si falta un dato para un requisito o un escenario, pregunta según [Preguntas](../SKILL.md#preguntas). No inventes el valor.
5. En la spec, escribe solo la sección Verificación. No cambies Problema, Solución ni las peticiones.
6. Antes de acabar, comprueba que cada requisito tiene su etiqueta en el `.feature`, que cada etiqueta existe en la spec y que los enlaces funcionan.

## Requisitos

1. Saca los requisitos del contrato, de los errores y de los resultados previos de la Solución. No inventes requisitos.
2. Escribe solo los necesarios. 9 es un tope, no un objetivo: si bastan 3, escribe 3. Cada requisito describe un comportamiento que se puede comprobar. No repitas lo que ya cubre otro requisito.
3. Usa una plantilla oficial de EARS en todos. Las palabras clave (`WHEN`, `WHILE`, `IF`, `THEN`, `WHERE`, `SHALL`) van en inglés y en mayúsculas. El resto del texto va en español. Todo requisito lleva `SHALL`:
   - Ubicuo (siempre): `El <sistema> SHALL <respuesta>`.
   - Evento: `WHEN <disparador>, el <sistema> SHALL <respuesta>`.
   - Estado: `WHILE <precondición>, el <sistema> SHALL <respuesta>`.
   - No deseado: `IF <disparador>, THEN el <sistema> SHALL <respuesta>`.
   - Opción: `WHERE <característica>, el <sistema> SHALL <respuesta>`.
   - Complejo: combina los anteriores en este orden: `WHERE`, `WHILE`, `WHEN` o `IF … THEN`.
4. Escribe cada requisito como una casilla con su ID. Ejemplo: ``- [ ] `R1` IF el JSON está dañado, THEN el comando SHALL mostrar el motivo en la salida de error``.
5. Numera los IDs de forma correlativa, desde `R1`, con 9 como máximo. Al reanudar, conserva los IDs y las casillas marcadas.
6. Si salen más de 9 requisitos, para antes de escribirlos. Propón dividir la spec y ofrece cómo dividirla, con una pregunta cerrada.

## Escenarios

1. Cada requisito tiene al menos un escenario. Añade otro solo si prueba un caso distinto, por ejemplo cada causa de un `IF` con «o».
2. Cada escenario lleva la etiqueta de cada requisito que prueba: `@S000N-R1` es el requisito `R1` de la spec `S000N`. No escribas escenarios sin requisito.
3. Las palabras clave (`Feature`, `Scenario`, `Given`, `When`, `Then`, `And`) van en inglés. El resto del texto va en español.
4. Usa datos de ejemplo pequeños y ficticios. Calcula los valores esperados con las reglas de la Solución. Un `Then` solo comprueba lo que se observa desde fuera: la salida, el código de salida o los archivos.
5. Usa `Scenario Outline` con `Examples` si solo cambian los datos.
6. Al reanudar, conserva las ediciones manuales. Cambia solo los escenarios de los requisitos que cambian.
7. No escribas el código de las pruebas.
