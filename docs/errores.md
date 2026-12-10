# Errores de compilación

> Generado por la skill `compilar` el 2026-12-10 17:40. Rama: `M02-analisis`.

## Resultado

- Estado: fallido
- Errores: 3
- Avisos: 0

## Errores

### CS0103 · src/AiUnisys.Cli/Program.cs:10

- **Mensaje**: El nombre 'columnaCategoria' no existe en el contexto actual
- **Qué significa**: El código usa una variable que no está declarada con ese nombre.
- **Causa probable**: La línea 5 declara la variable como `columna_Categoria`, con guion bajo. La línea 10 la usa como `columnaCategoria`, sin guion bajo.
- **Cómo arreglarlo**: Usa el mismo nombre en las dos líneas. Lo mejor es volver a `columnaCategoria` en la línea 5, como `columnaTarea` y `columnaDuracion`.

### CS8130 · src/AiUnisys.Cli/Program.cs:17 (columna 15)

- **Mensaje**: No se puede inferir el tipo de variable de desconstrucción con tipo implícito 'categoria'.
- **Qué significa**: El compilador no sabe de qué tipo es `categoria` en el `foreach`.
- **Causa probable**: Es una consecuencia del error CS0103. Como `columnaCategoria` no existe, el compilador no puede saber de qué tipo es `tareas`. Por eso tampoco sabe el tipo de `medianas` ni el de sus elementos.
- **Cómo arreglarlo**: Arregla el error CS0103. Este error desaparece con él.

### CS8130 · src/AiUnisys.Cli/Program.cs:17 (columna 26)

- **Mensaje**: No se puede inferir el tipo de variable de desconstrucción con tipo implícito 'mediana'.
- **Qué significa**: El compilador no sabe de qué tipo es `mediana` en el `foreach`.
- **Causa probable**: Es la misma causa que el error anterior: un efecto en cadena del error CS0103.
- **Cómo arreglarlo**: Arregla el error CS0103. Este error desaparece con él.

## Avisos

Ninguno.
