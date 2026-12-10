---
name: estimar
description: Ejecuta la CLI con el histórico y una categoría, y explica la mediana y la estimación que devuelve.
argument-hint: <categoria>
disable-model-invocation: false
---

# Estimar

La categoría es: `$ARGUMENTS`

1. Si la categoría está vacía, pide una categoría y para. No la elijas tú.
2. Ejecuta la CLI desde la raíz del repo con este comando exacto, con la categoría tal como llega:
   `dotnet run --project src/AiUnisys.Cli -- datos/historico.csv $ARGUMENTS`
3. Si el comando falla, muestra el error en una frase y para. Si la CLI lista las categorías válidas, muéstralas.
4. Lee de la salida la mediana de la categoría pedida y la línea `Estimación (<categoria>): <horas>`. Usa los valores tal como salen.
5. Si falta la mediana o la estimación, dilo y para.
6. Explica ambas en una sola frase: la mediana es la duración mediana de esa categoría en el histórico, y la estimación es esa mediana redondeada a horas enteras.
7. No recalcules la mediana ni la estimación. No clasifiques la tarea.
8. No cambies la CLI ni hagas commit.
