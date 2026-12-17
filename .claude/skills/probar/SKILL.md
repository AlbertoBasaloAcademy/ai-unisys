---
name: probar
description: Genera pruebas unitarias con xUnit a partir de las reglas escritas, las ejecuta y corrige los fallos según su causa. Por defecto cubre la capa Domain. Úsala cuando pidan crear, completar, ejecutar o arreglar pruebas unitarias.
argument-hint: '[clase | archivo | carpeta | ID de spec]'
---

# Probar

Uso: `/probar [clase | archivo | carpeta | ID de spec]`. Origen: `$ARGUMENTS`.

Sin origen, el alcance es `src/AiUnisys.Cli/Domain/`. El resultado esperado sale de las reglas escritas, nunca de lo que el código devuelve hoy.

## 1. Prepara

1. Localiza las clases del origen. Con un ID de spec, son las clases de Domain y Application que cubren sus requisitos. Si el origen no encaja con nada, propón los parecidos con una pregunta cerrada y espera.
2. Lee la sección Pruebas de `docs/tecnologia.md`: herramienta, carpetas y nombres. Si falta el proyecto de pruebas, dilo y para.
3. Anota `git status --short`. Los cambios previos no son tuyos: no los deshagas.
4. Ejecuta `dotnet test` antes de escribir nada. Así distingues los fallos previos de los nuevos. Si no compila, informa y para.

## 2. Saca los casos

1. Lee el código del alcance y sus pruebas actuales. No repitas un caso ya cubierto.
2. Busca el resultado esperado en este orden: spec y su `.feature`, reglas de negocio de `docs/producto.md`, `docs/glosario.md` y comentario `<summary>` del método.
3. Elige casos que detecten un fallo distinto cada uno: el caso normal, los límites (0, 1, uno de más, uno de menos, `int.MaxValue`), los empates, cada motivo de error y los datos desordenados.
4. Calcula a mano cada valor esperado. No lo copies de la salida del código.
5. Si ninguna fuente dice qué debe pasar, no escribas la prueba. Anótalo como pregunta para el informe.

Deja fuera los getters, los records sin lógica y los métodos privados. Se prueban a través de los públicos. El CSV, el JSON y la consola no son pruebas unitarias.

## 3. Escribe las pruebas

- Una clase de pruebas por clase, en la carpeta que refleja su capa: `Domain/Metricas.cs` → `tests/AiUnisys.Tests/Domain/MetricasTests.cs`.
- Nombre en español y sin tildes: `<Metodo>_<Caso>_<Resultado>`. Si cubre un requisito, añade `[Trait("Requisito", "S0001-R4")]`.
- Sigue el patrón AAA, como se explica abajo.
- Usa `[Theory]` con `[InlineData]` si solo cambian los datos, y `[Fact]` en los demás casos.
- Compara `double` con tolerancia si el cálculo tiene decimales no exactos.
- Sin archivos, red, reloj, orden entre pruebas ni librerías de mocks. Para Application, escribe un almacén falso en memoria que implemente la interfaz.
- Los datos y valores esperados pueden ir literales en la prueba.

### Patrón AAA

Cada prueba tiene tres partes, en este orden, con su comentario y una línea en blanco entre ellas:

```csharp
[Fact]
[Trait("Requisito", "S0001-R2")]
public void Anadir_IdDelHistorico_ConservaLaTareaAnterior()
{
    // Arrange
    var historico = new Historico([Login]);
    var cambiada = Login with { Duracion = 9 };

    // Act
    var resultado = historico.Anadir(cambiada);

    // Assert
    Assert.Equal(ResultadoDeAnadir.YaExistia, resultado);
    Assert.Equal([Login], historico.Tareas);
}
```

- **Arrange**: crea los datos y el estado previo. Si todo llega por `[InlineData]`, omite esta parte y su comentario.
- **Act**: una sola llamada, la que se prueba. Guarda el resultado en una variable. No prepares datos dentro de la llamada.
- **Assert**: comprueba un solo comportamiento. Puede tener varios `Assert` si describen el mismo resultado. No llames aquí al código que se prueba, salvo para leer su estado.
- **Excepciones**: captúralas en Act con `Record.Exception(() => …)` y comprueba su tipo y sus datos en Assert. `Assert.Throws` mezcla las dos partes.
- **Métodos de ayuda**: pueden agrupar `Assert` repetidos, con el prefijo `Assert`. No pueden esconder la llamada de Act.
- Sin `if`, bucles ni `try` en la prueba. Si necesitas una segunda llamada en Act, son dos pruebas.

Si amplías una clase de pruebas que no sigue el patrón, adáptala sin cambiar sus casos ni sus valores esperados.

## 4. Ejecuta

1. Primero las nuevas: `dotnet test --filter "FullyQualifiedName~<clase de pruebas>"`. Comprueba que el total es mayor que cero.
2. Después todas: `dotnet test`.

## 5. Corrige los fallos

Lee el mensaje, la prueba, el código y la regla. Decide la causa antes de editar:

| Causa | Cómo se reconoce | Qué haces |
|---|---|---|
| Defecto del código | La regla escrita da la razón a la prueba | Corrige el código con el cambio mínimo |
| Error de la prueba | La regla escrita da la razón al código | Corrige la prueba y cita la regla |
| Regla dudosa | Falta la regla, es ambigua o dos se contradicen | No edites. Haz una pregunta cerrada |
| Entorno | Falla la restauración, el SDK o un archivo bloqueado | Resuélvelo sin tocar código ni pruebas, o informa |

- Dentro del ciclo de `desarrollar`, no corrijas los defectos del código. Devuelve de cada uno la prueba, el valor esperado, el obtenido y la regla, y omite el paso 6. Los errores de la prueba sí los corriges.
- Nunca hagas pasar una prueba borrándola, con `Skip`, cambiando el valor esperado por el obtenido, o ampliando la tolerancia.
- No cambies firmas públicas ni el comportamiento de otra capa sin preguntar.
- Tras cada corrección, repite la prueba y luego todas. Si el mismo fallo sigue tras tres intentos, para e informa de lo que has probado.

## 6. Comprueba que las pruebas detectan defectos

Una prueba que pasa a la primera puede no comprobar nada. En cada clase con pruebas nuevas:

1. Elige su regla principal y cambia el código a propósito. Por ejemplo, `<=` por `<`.
2. Ejecuta sus pruebas. Alguna debe fallar. Si no falla ninguna, falta un caso: añádelo.
3. Deshaz solo ese cambio con una edición inversa, no con `git checkout` ni `git restore`: borrarían cambios ajenos.
4. Al terminar, ejecuta todas las pruebas y comprueba con `git diff -- src` que solo quedan las correcciones del paso 5.

Comprueba el formato de lo que has editado: `dotnet format --verify-no-changes --include <archivos>`.

## 7. Informa

- **Resultado**: pruebas superadas, fallidas y totales, con el comando ejecutado.
- **Cobertura**: cada clase y las reglas o requisitos que protege.
- **Correcciones**: cada fallo, su causa, la regla que lo decide y el cambio.
- **Defectos provocados**: el cambio y la prueba que lo detectó.
- **Preguntas**: comportamientos sin regla escrita.

No hagas commit ni push: los cambios esperan a la revisión. No marques requisitos en las specs: una prueba unitaria no verifica el comando completo.
