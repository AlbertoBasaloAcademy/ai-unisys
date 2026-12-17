---
name: verificar
description: Comprueba si una spec está cumplida. Busca la evidencia de cada requisito, ejecuta sus escenarios con la CLI en una carpeta temporal, informa de lo que falta y marca solo los requisitos acordados.
argument-hint: '<ID de spec>'
disable-model-invocation: true
---

# Verificar

Uso: `/verificar <ID de spec>`. Argumentos: `$ARGUMENTS`.

`probar` comprueba las clases por dentro. Esta skill comprueba el comando completo desde fuera, requisito a requisito.

**Primero informa.** No marques ningún requisito antes de que la persona decida.

## 1. Prepara

1. Busca la spec en `docs/specs/<ID>.*/`. Si falta el ID o no existe, propón las que encajan con una pregunta cerrada y espera.
2. Lee la spec entera y el `.feature` que enlaza su Verificación. El número del `.feature` puede no coincidir con el de la spec. Si no hay requisitos, para y pide `/especificar verificacion <paso>`.
3. Ejecuta `git status --short` y anota los cambios previos. No son tuyos: no los deshagas.
4. Ejecuta `dotnet test`. Si no compila, informa y para. Si hay pruebas que fallan, anótalas y sigue.

## 2. Relaciona cada requisito

Por cada requisito (`R1`, `R2`…), busca:

- **Escenarios**: los que llevan la etiqueta `@<ID>-R<n>` en el `.feature`.
- **Pruebas**: las que llevan `[Trait("Requisito", "<ID>-R<n>")]` en los `.cs` de `tests/`. Ejecútalas con `dotnet test --filter "Requisito=<ID>-R<n>"` y anota cuántas se ejecutan. Cero pruebas no es un éxito.

Anota también las etiquetas que apuntan a un requisito que no existe en la spec.

## 3. Ejecuta los escenarios

Ejecuta cada escenario de la spec, y cada fila de sus `Examples`:

1. Crea una carpeta temporal nueva fuera del repo. Cada escenario empieza con la suya.
2. Prepara en ella los datos del `Given`, en UTF-8. La CLI busca `data/historico.json` en la carpeta desde la que se ejecuta.
3. Desde esa carpeta, ejecuta la CLI ya compilada por su ruta absoluta: `dotnet <repo>/src/AiUnisys.Cli/bin/Debug/net10.0/AiUnisys.Cli.dll <comando>`.
4. Captura por separado la salida estándar, la salida de error y el código de salida. Si el escenario habla de archivos, compáralos con los de antes.
5. Contrasta cada `Then` y cada `And` con lo obtenido. El valor esperado sale del escenario, nunca de la salida.

Si un escenario no se puede preparar, no lo des por bueno: queda sin ejecutar, con el motivo. No cambies la configuración de la máquina, como la región o los permisos de otros archivos. Quitar el permiso de lectura a un archivo de la carpeta temporal sí se puede; devuélvelo al terminar.

Si la spec es de una skill, como S0005, sigue los pasos de su `SKILL.md` con los datos del escenario y la CLI en la carpeta temporal. Es un ensayo: la respuesta del modelo puede cambiar. Dilo en el informe.

Al terminar, borra solo las carpetas temporales que has creado.

## 4. Clasifica

Pon cada requisito en un solo estado. Aplica la primera fila que se cumpla:

| Estado | Cuándo |
|---|---|
| **Incumplido** | Un escenario ejecutado o una prueba del requisito falla |
| **Comprobado** | Se han ejecutado todos sus escenarios, pasan y cubren todo el texto del requisito |
| **Parcial** | Hay evidencia, pero falta un escenario, una causa o una parte del texto. Di cuál |
| **Sin evidencia** | Ningún escenario ni prueba ejecutados |

- Una prueba unitaria sola da **Parcial**: no comprueba el comando completo.
- Un escenario escrito y sin ejecutar no es evidencia.
- Una spec de una skill llega como mucho a **Parcial** sin la confirmación de la persona.

## 5. Informa y propón

Muestra el informe en el chat, sin crear archivos:

- **Resultado**: cuántos requisitos hay en cada estado.
- **Requisitos**: una tabla con el requisito, el estado, los escenarios ejecutados, las pruebas y lo que falta.
- **Incumplidos**: el escenario, el valor esperado, el obtenido y el comando para repetirlo. Propón `/desarrollar <ID>` con el defecto como encargo.
- **Huecos**: requisitos sin escenario o sin prueba, escenarios sin ejecutar con su motivo y etiquetas que no existen en la spec.
- **Cambios propuestos**: las casillas que marcar. Son solo las de los requisitos comprobados. Si un requisito ya marcado no está comprobado, propón desmarcarlo.

**Detente aquí.** Si hay propuestas, haz una pregunta cerrada: aplicar todas, aplicar algunas por su ID o no aplicar ninguna. Sin un sí claro, no edites.

## 6. Aplica lo acordado

1. En la sección Verificación de la spec, cambia solo las casillas aceptadas: `- [ ]` por `- [x]`, o al revés.
2. Muestra el `git diff` de la spec. Comprueba con `git status --short` que no has cambiado ningún otro archivo.

## Límites

- No corrijas el código, las pruebas ni los escenarios. No cambies el texto de los requisitos.
- No crees pruebas automáticas. Si conviene conservar una comprobación, dilo en el informe.
- No toques `data/` ni otros datos del repo.
- No marques las casillas de las secciones «Abierto»: son preguntas, no requisitos.
- No hagas commit, merge ni push, aunque `AGENTS.md` pida un commit por paso. Los cambios esperan a la revisión.
