---
marp: true
theme: ab
---

# M05-L02 · Diseño y ejecución de pruebas

[Alberto Basalo](https://albertobasalo.dev)

#### [Análisis técnico y funcional de aplicaciones con IA](../indice.pdf)
### [M05](M05-L00-P0-pruebas-e2e.pdf) · Pruebas y verificación de la funcionalidad

> Convierte una expectativa en una prueba que puedas repetir.

---

## Connections

Dos personas ejecutan la misma prueba. Solo falla en un equipo.

- ¿Qué datos tenía cada una al empezar?
- ¿Qué resultado habían acordado?

---

## Concepts · El patrón AAA

### Arrange · Preparar

Define los datos, el estado inicial y el resultado esperado.

### Act · Actuar

Ejecuta la operación y recoge el resultado real.

### Assert · Comprobar

Usa una **aserción** para comprobar si se cumple lo esperado.

---

## ¿Qué es una aserción?

Una **aserción** comprueba una condición. Si es falsa, la prueba falla.

- **Esperado** · Lo que exige el requisito.
- **Real** · Lo que observas al ejecutar la operación.

Puedes comprobar un valor, un cambio de estado o un error previsto.

> Si quitas la aserción, ¿qué fallo podría pasar inadvertido?

---

## Del escenario a la prueba unitaria

| Gherkin describe | AAA organiza |
| --- | --- |
| **Given** · Situación inicial | **Arrange** · Prepara los datos |
| **When** · Acción | **Act** · Ejecuta la operación |
| **Then** · Resultado esperado | **Assert** · Comprueba el resultado |

> ¿Qué aserción escribirías para cada resultado del escenario?

---

## Cómo diseñar una prueba unitaria

- Elige una regla que puedas comprobar de forma aislada.
- Identifica las entradas que cambian el resultado.
- Prueba valores habituales y valores límite.
- Calcula el resultado esperado antes de consultar al agente.

> ¿Qué error detecta cada variante?

---

## De la spec a Gherkin

### Spec · Requisito EARS

Define cuándo se exige una respuesta y qué debe hacer el sistema.

### Feature · Comportamiento

Agrupa los escenarios que describen un comportamiento.

### Scenario · Ejemplo

Concreta el estado inicial, la acción y el resultado esperado.

---

## Del requisito al escenario

| Requisito EARS | Escenario Gherkin |
| --- | --- |
| Condiciones previas | **Given** · Estado inicial |
| Evento que activa la regla | **When** · Acción concreta |
| Respuesta exigida | **Then** · Resultado observable |

> ¿Podrían dos personas comprobar el resultado por separado?

---

## Trazabilidad en ambos sentidos

**Un requisito → varios escenarios**

- ¿Qué cambia en los límites o ante una entrada inválida?

**Un escenario → varios requisitos**

- ¿Qué comprobación corresponde a cada requisito?

> Las etiquetas enlazan el escenario con la spec y sus requisitos.

---

## Cómo diseñar una prueba de integración

- Elige los componentes que deben colaborar.
- Identifica el contrato que comparten.
- Controla las dependencias externas a esa colaboración.
- Comprueba qué recibe cada parte y cómo responde.

> ¿Qué fallo quedaría oculto al probar cada pieza por separado?

---

## Cómo diseñar una prueba E2E

- Parte de un objetivo del usuario.
- Prepara un estado inicial conocido.
- Ejecuta el recorrido por la interfaz pública.
- Comprueba la respuesta y los cambios que deben persistir.

> ¿Puedes repetir el recorrido sin depender de la prueba anterior?

---

## Del escenario a la ejecución

1. **Diseña** los casos a partir de los escenarios.
2. **Automatiza** las acciones y las comprobaciones.
3. **Ejecuta** las pruebas y confirma cuántas se han realizado.
4. **Relaciona** cada resultado con el requisito que comprueba.

---

## Concrete practice

### Dos encargos al agente con .NET y xUnit

- Al implementar, pide una prueba del cálculo.
- Al verificar, parte del escenario y ejecuta la CLI.

> ¿Qué incluirías en `/implementar` y en una futura `/verificar`?

---

## Concrete practice

### P1 · Proteger un cálculo

Comprueba que una prueba unitaria detecta un defecto.

1. Predice el resultado.
2. Pide una prueba unitaria.
3. Comprueba que detecta el error.

[`M05-L02-P1.demo.md`](M05-L02-P1.demo.md)

---

## Concrete practice

### P2 · Verificar un comando

Comprueba el contrato de la CLI desde fuera.

1. Elige un escenario.
2. Aísla los datos.
3. Ejecuta y repite.

[`M05-L02-P2.demo.md`](M05-L02-P2.demo.md)

---

## Conclusion

### Idea clave

Un escenario aporta el ejemplo. La prueba ejecuta la comprobación.

### Comprueba lo aprendido

¿Qué requisito quedaría sin comprobar si solo miras la respuesta?

### Siguiente paso

En **M05-L03** investigarás una diferencia.

[Alberto Basalo](https://albertobasalo.dev)
