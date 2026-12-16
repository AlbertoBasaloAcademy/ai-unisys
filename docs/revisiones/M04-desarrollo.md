# Revisión de M04-desarrollo

> Generado por la skill `revisar` el 2026-12-16 16:30.
> Actualizado el 2026-12-16, después de las correcciones, en el commit `2ecba2a`. Los enlaces a líneas y la evidencia son del commit revisado, `bd1fa1e`.

## Alcance

- **Origen**: rama `M04-desarrollo`, en el commit `bd1fa1e`.
- **Comparado con**: `main` desde `0469cae`.
- **Archivos revisados**: 11.
- **Fuera del alcance**: los documentos y las skills de la rama. No había cambios sin commit en el código.

## Resultado

| Gravedad | Hallazgos | Abiertos |
|---|---|---|
| Alta | 0 | 0 |
| Media | 1 | 0 |
| Baja | 1 | 0 |

El código respeta las capas y las decisiones técnicas. Todos los hallazgos están cerrados: H1 se corrigió en el código y H2 se resolvió con un cambio en la regla. Siguen pendientes una decisión del equipo y las observaciones, entre ellas la lentitud del lector del CSV.

## Herramientas

| Comando | Resultado |
|---|---|
| `dotnet build` | Correcto: 0 errores y 0 avisos. |
| `dotnet format --verify-no-changes` | Termina sin cambios, pero solo comprueba el formato por defecto. Las reglas del proyecto son una omisión: no existe `.editorconfig`. |
| Pruebas | Omitido: el proyecto no tiene pruebas. |

## Hallazgos

### H1 · El almacén JSON aplica reglas de negocio · Media

- **Estado**: corregido en `43a2dcf`, con la solución propuesta.
- **Dónde**: [AlmacenJson.cs:41-44](../../src/AiUnisys.Cli/Cli/AlmacenJson.cs#L41-L44)
- **Regla**: Cli usa los tipos de Domain, pero pide las reglas a través de Application ([arquitectura](../arquitectura.md#dependencia-permitida)).
- **Evidencia**: el almacén llama a una regla de Domain y escribe él mismo la regla del `id` único.

  ```csharp
  var hayNoValidas = tareas.Any(t => t.MotivoNoValida() is not null);
  var hayIdsRepetidos = tareas.DistinctBy(t => t.Id).Count() != tareas.Count;
  ```

- **Consecuencia**: la regla del `id` único está en dos sitios: aquí y en `Historico`. Si cambia, hay que acordarse de los dos. Otro almacén tendría que repetirla.
- **Solución propuesta**: mover la comprobación a Domain y exponerla desde Application. El almacén solo decide qué error muestra.

  ```csharp
  // Domain/Historico.cs
  public static bool SonValidas(IReadOnlyList<Tarea> tareas)
  {
      var hayNoValidas = tareas.Any(t => t.MotivoNoValida() is not null);
      var hayIdsRepetidos = tareas.DistinctBy(t => t.Id).Count() != tareas.Count;
      return !hayNoValidas && !hayIdsRepetidos;
  }

  // Application/ComprobarHistorico.cs (nuevo)
  public static class ComprobarHistorico
  {
      public static bool EsValido(IReadOnlyList<Tarea> tareas) => Historico.SonValidas(tareas);
  }

  // Cli/AlmacenJson.cs, en Cargar()
  var tareas = Deserializar(texto);
  return ComprobarHistorico.EsValido(tareas) ? tareas : throw Danado();
  ```

### H2 · Números con significado sin constante en el lector del CSV · Baja

- **Estado**: cerrado sin cambiar el código. La regla admite ahora `0`, `1` y `-1` sin constante (`2ecba2a`).
- **Dónde**: [LectorCsv.cs:28](../../src/AiUnisys.Cli/Cli/LectorCsv.cs#L28), [LectorCsv.cs:82](../../src/AiUnisys.Cli/Cli/LectorCsv.cs#L82) y [LectorCsv.cs:83](../../src/AiUnisys.Cli/Cli/LectorCsv.cs#L83)
- **Regla**: un número con significado va en una constante con nombre ([tecnología](../tecnologia.md#estilo-de-código)).
- **Evidencia**: `.Skip(1)` salta la cabecera. `var linea = 1` y `var lineaDeComilla = 1` son el número de la primera línea.
- **Consecuencia**: el mismo `1` significa dos cosas, y el lector tiene que deducirlo.
- **Solución propuesta**: añadir dos constantes y usarlas en esas líneas.

  ```csharp
  private const int RegistrosDeCabecera = 1;
  private const int PrimeraLinea = 1;
  ```

## Hallazgos previos

Ninguno.

## Decisiones para el equipo

> Pendiente.

### ¿La regla de condiciones simples incluye los filtros `catch … when`?

La [regla](../tecnologia.md#estilo-de-código) habla de «un `if` u otra estructura condicional». No dice si un filtro de excepción lo es. Hay cinco filtros con dos tipos: [AlmacenJson.cs:60](../../src/AiUnisys.Cli/Cli/AlmacenJson.cs#L60), [73](../../src/AiUnisys.Cli/Cli/AlmacenJson.cs#L73), [77](../../src/AiUnisys.Cli/Cli/AlmacenJson.cs#L77) y [107](../../src/AiUnisys.Cli/Cli/AlmacenJson.cs#L107), y [LectorCsv.cs:51](../../src/AiUnisys.Cli/Cli/LectorCsv.cs#L51).

- **Opción A (recomendada)**: sí los incluye. Un método con nombre, como `EsFalloDeAcceso(error)`, sustituye la condición `error is IOException or UnauthorizedAccessException`, que hoy se repite cuatro veces. El filtro de la línea 73 necesita otro método.
- **Opción B**: no los incluye. El código no cambia y la excepción se escribe en `docs/tecnologia.md`.

## Observaciones

> Pendientes: no se han corregido.

- **El lector es lento con muchas comillas**. En [LectorCsv.cs:97](../../src/AiUnisys.Cli/Cli/LectorCsv.cs#L97), `texto.ElementAtOrDefault(i + 1)` recorre el texto desde el principio en cada comilla. Con los cuatro campos entre comillas, la ingesta tardó 2,5 s con 10 000 filas, 8,8 s con 20 000 y 32,9 s con 40 000. Solución: leer por índice.

  ```csharp
  var siguiente = i + 1;
  var haySiguiente = siguiente < texto.Length;
  var esComillaDoble = caracter == Comilla && haySiguiente && texto[siguiente] == Comilla;
  ```

- **`Metricas` falla con una lista vacía**. [Mediana](../../src/AiUnisys.Cli/Domain/Metricas.cs#L11) y `Percentil` lanzan `ArgumentOutOfRangeException`, y `Media` lanza `InvalidOperationException`. Hoy ningún comando las llama. Antes de S0003 y S0004, conviene que el caso de uso compruebe que hay tareas, o que `Metricas` dé un error claro.
- **Falta `.editorconfig`**. La [sección Lint](../tecnologia.md#lint) cuenta con él. Crearlo ya está pendiente en [proceso](../proceso.md#abierto).

## Reglas comprobadas

| Regla | Documento | Resultado |
|---|---|---|
| .NET 10 con System.CommandLine | [tecnología](../tecnologia.md#arquitectura) | Cumple |
| Capas en carpetas, con su espacio de nombres `AiUnisys.*` | [tecnología](../tecnologia.md#arquitectura) | Cumple |
| Columnas del CSV: `id`, `description`, `category`, `duration` | [tecnología](../tecnologia.md#formato-del-histórico) | Cumple |
| Comandos en español y sin tildes, con salida de texto | [tecnología](../tecnologia.md#comandos-de-la-cli) | Cumple. Solo existe `ingerir`, como indica arquitectura. |
| Histórico en `data/historico.json`, con ruta relativa | [tecnología](../tecnologia.md#almacén-del-histórico) | Cumple |
| Condiciones simples | [tecnología](../tecnologia.md#estilo-de-código) | Cumple en `if`. Los filtros `when` quedan para el equipo. |
| Sin números mágicos | [tecnología](../tecnologia.md#estilo-de-código) | Cumple, con la excepción de `0`, `1` y `-1` (H2) |
| Identificadores en español y sin tildes | [proceso](../proceso.md#decidido-en-la-reunión-de-arranque) | Cumple |
| Estilo con `.editorconfig` | [tecnología](../tecnologia.md#lint) | No comprobada: falta el archivo |
| Domain no usa Application ni Cli, y Application no usa Cli | [arquitectura](../arquitectura.md#dependencia-permitida) | Cumple |
| Domain y Application no usan `Console` ni `File` | [arquitectura](../arquitectura.md#dependencia-permitida) | Cumple |
| Cli pide las reglas a través de Application | [arquitectura](../arquitectura.md#dependencia-permitida) | Cumple desde `43a2dcf` (H1) |
| Solo el almacén JSON lee y guarda el JSON, con la interfaz de Application | [arquitectura](../arquitectura.md#componentes-de-la-cli) | Cumple |
| El lector del CSV no valida reglas de negocio | [arquitectura](../arquitectura.md#componentes-de-la-cli) | Cumple |
| CLI, sin web ni API | [decisiones](../decisiones.md#forma-del-producto-cli-no-web-ni-api) | Cumple |
| JSON, sin base de datos, dentro del repo | [decisiones](../decisiones.md#almacén-del-histórico-json-no-base-de-datos) | Cumple |
| La CLI no depende del modelo ni corrige por dificultad | [decisiones](../decisiones.md#reparto-del-trabajo-entre-la-skill-y-la-cli) | Cumple |
