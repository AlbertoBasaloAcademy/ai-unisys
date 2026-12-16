---
marp: true
theme: ab
---

# M05-L01 · Estrategia de pruebas

[Alberto Basalo](https://albertobasalo.dev)

#### [Análisis técnico y funcional de aplicaciones con IA](../indice.pdf)
### [M05](M05-L00-P0-pruebas-e2e.pdf) · Pruebas y verificación de la funcionalidad

> Elige el nivel de prueba según el fallo que quieres detectar.

---

## Connections

Un agente entrega un cambio con todas las pruebas en verde.

- ¿Qué comportamiento se ha comprobado?
- ¿Qué fallo podría pasar inadvertido?

---

## Concepts

### Prueba unitaria

Aísla una pieza de código y comprueba su resultado.

### Prueba de integración

Comprueba cómo colaboran dos o más componentes.

### Prueba E2E

Ejecuta el producto desde fuera, como lo usaría una persona.

---

## ¿Qué nivel de prueba elegir?

| Si te preocupa… | Elige… | Para observar… |
| --- | --- | --- |
| Una regla aislada | Unitaria | El resultado de la regla |
| Un contrato entre piezas | Integración | El intercambio de datos |
| Un recorrido completo | E2E | El resultado para el usuario |

> ¿Cuál es la prueba más sencilla que detectaría el fallo?

---

## Pirámide de pruebas

### Arriba · Pocos recorridos E2E

Más piezas en juego. Suele costar más localizar el fallo.

### Centro · Integraciones clave

Comprueba los puntos donde dos piezas intercambian datos.

### Base · Muchas pruebas unitarias

Prueba variantes rápidas de las reglas que admiten aislamiento.

---

## Pruebas unitarias al programar

**Pídelas como parte de las buenas prácticas de programación.**

- Si cuesta aislar una regla, revisa sus dependencias.
- Si una prueba exige preparar demasiados datos, revisa el diseño.
- Al refactorizar, comprueba que la regla sigue funcionando.

> Ayudan a mantener el código. Por sí solas no garantizan la funcionalidad.

---

## ¿Y si el agente se equivoca dos veces?

El mismo agente puede repetir un error de interpretación en código y prueba.

1. **Equipo** · Acuerda el resultado esperado.
2. **Agente que implementa** · Escribe el código y sus pruebas unitarias.
3. **Otro agente** · Verifica el comportamiento desde la spec y los escenarios.

> Pide al segundo agente que derive su propia expectativa de los requisitos.

---

## Concrete practice

### Un riesgo, una pregunta

- ¿Se pierde media hora al calcular la mediana?
- ¿Se sobrescribe una tarea al guardar el histórico?
- ¿Recibe el usuario un error si omite la ruta?

---

## Concrete practice

### P1 · Elegir el nivel de prueba

Decide qué necesitas ejecutar para detectar un fallo.

1. Elige un riesgo.
2. Compara dos niveles.
3. Acuerda el alcance.

[`M05-L01-P1.demo.md`](M05-L01-P1.demo.md)

---

## Conclusion

### Idea clave

El riesgo que quieres detectar determina el nivel de prueba.

### Comprueba lo aprendido

¿Qué añade una prueba E2E a una prueba de integración?

### Siguiente paso

En **M05-L02** diseñarás pruebas repetibles.

[Alberto Basalo](https://albertobasalo.dev)
