---
name: compilar
description: Compila la solución .NET, informa del resultado y escribe docs/errores.md con cada error y aviso explicado. Úsala cuando pidan compilar, hacer build o comprobar que el código compila.
---

# Compilar

1. Busca la solución en la raíz del repo (`*.slnx` o `*.sln`). Si no hay ninguna, avisa y para.
2. Compila la solución:
   `dotnet build <solución> --nologo -v q -clp:NoSummary`
3. Si `dotnet` no está instalado, explica el error en una frase. Indica el comando de instalación de `docs/tecnologia.md` y para.
4. Usa el código de salida para el estado: `0` es correcto, otro valor es fallido. El resumen puede salir en español ("Advertencia(s)", "Errores"); no dependas de ese texto.
5. Lee la salida. Separa los errores (`error`) de los avisos (`warning`). Quita los duplicados: la misma línea puede salir dos veces.
6. Para cada error y aviso, anota:
   - El código (por ejemplo `CS1002`).
   - El archivo y la línea.
   - El mensaje original.
   - Qué significa, en español simple.
   - La causa probable: lee el código en esa línea.
   - Cómo arreglarlo, en una o dos frases. No cambies el código.
7. Escribe `docs/errores.md`. Reescribe el archivo entero en cada ejecución. Usa esta forma:

   ```markdown
   # Errores de compilación

   > Generado por la skill `compilar` el <fecha y hora>. Rama: `<rama>`.

   ## Resultado

   - Estado: correcto | fallido
   - Errores: <n>
   - Avisos: <n>

   ## Errores

   ### <código> · <archivo>:<línea>

   - **Mensaje**: <mensaje original>
   - **Qué significa**: …
   - **Causa probable**: …
   - **Cómo arreglarlo**: …

   ## Avisos

   (misma forma que los errores)
   ```

   Si no hay errores o avisos, escribe "Ninguno." en su sección.
8. Termina con un resumen corto en el chat:
   - Estado: correcto o fallido.
   - Número de errores y de avisos.
   - Los tres errores más importantes, en una línea cada uno.
   - El enlace a `docs/errores.md`.
9. No arregles nada ni hagas commits. Si te pido arreglar los errores, hazlo en otra petición.
