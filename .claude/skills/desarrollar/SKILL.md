---
name: desarrollar
description: Desarrolla una spec completa. Encadena implementar y probar, y vuelve a implementar con los fallos hasta que las pruebas pasan o se cumple una condición de parada.
argument-hint: '<ID de spec> [encargo]'
disable-model-invocation: true
---

# Desarrollar

Uso: `/desarrollar <ID de spec> [encargo]`. Argumentos: `$ARGUMENTS`.

Esta skill solo dirige el ciclo. Cómo se implementa lo dice `implementar`, y cómo se prueba lo dice `probar`.

**Máximo: 3 vueltas.** Una vuelta es implementar y después probar. La primera implementa la spec y las otras dos corrigen fallos. No amplíes el máximo ni reinicies la cuenta.

## 1. Prepara

1. Busca la spec en `docs/specs/<ID>.*/`. Si falta el ID o no existe, propón las que encajan con una pregunta cerrada y espera.
2. Ejecuta `git status --short` y anota los cambios previos. No son del ciclo: no los deshagas.
3. Ejecuta `dotnet test`. Si no compila o ya hay pruebas que fallan, para e informa: no se podrían distinguir los fallos nuevos.

## 2. Repite el ciclo

Al empezar cada vuelta, escribe en el chat `Vuelta <n> de 3`.

### Implementar

Lee `.claude/skills/implementar/SKILL.md` y sigue sus pasos. No uses la herramienta Skill: esa skill solo la puede invocar una persona.

- **Vuelta 1**: los argumentos son el ID y el encargo.
- **Vueltas 2 y 3**: los argumentos son el ID y, como encargo, los defectos de la vuelta anterior. De cada uno, da la prueba, el valor esperado, el obtenido y la regla. Corrige solo esos defectos, en el código. No edites las pruebas.

Si el código no compila al terminar, la vuelta ha fallado. Pasa a «Decidir» sin probar.

### Probar

Invoca la skill `probar` con el ID de la spec. Dentro del ciclo no corrige el código: devuelve los defectos.

### Decidir

Anota el total de pruebas y la lista de las que fallan, o los errores de compilación. Aplica la primera fila que se cumpla:

| Situación | Qué haces |
|---|---|
| Todas las pruebas pasan y hay pruebas de la spec | Termina: **completado** |
| Todas pasan, pero ninguna es de la spec | Para: **sin verificar**. Cero pruebas no es un éxito |
| Hay una regla dudosa, o un fallo del entorno que `probar` no resuelve | Para: **bloqueado**. Si es una regla, haz una pregunta cerrada |
| Es la vuelta 3 | Para: **máximo de vueltas** |
| Vuelve a fallar algo que esta vuelta tenía que corregir, con el mismo mensaje | Para: **sin avance** |
| Falla una prueba que pasaba antes del ciclo y arreglarla rompe la spec | Para: **conflicto** entre la spec y el comportamiento anterior |
| Quedan otros defectos del código | Empieza la vuelta siguiente |

Al parar, no pruebes otro arreglo. Deja los cambios como están para que la persona los revise.

Si la persona responde a una pregunta, sigue en la misma vuelta: la cuenta no empieza de nuevo.

## 3. Informa

- **Resultado**: completado, o el motivo de la parada, y las vueltas usadas.
- **Vueltas**: una tabla con la vuelta, las pruebas superadas y fallidas, y lo que se corrigió.
- **Requisitos**: los que tienen prueba unitaria y los que no. Los de consola, CSV y JSON quedan sin verificar: di cuáles son.
- **Archivos**: los creados y editados en el ciclo.
- **Pendiente**: los fallos abiertos con su causa probable, y las preguntas sin respuesta.

## Límites

- Nunca consigas que las pruebas pasen borrándolas, con `Skip` o cambiando el valor esperado por el obtenido.
- «Completado» significa que pasan las pruebas unitarias. No marques los requisitos ni cierres la spec.
- No hagas commit, merge ni push, aunque `AGENTS.md` pida un commit por paso. Los cambios esperan a la revisión.
