---
marp: true
theme: ab
---

# M05-L03 · Triage

[Alberto Basalo](https://albertobasalo.dev)

#### [Análisis técnico y funcional de aplicaciones con IA](../indice.pdf)
### [M05](M05-L00-P0-pruebas-e2e.pdf) · Pruebas y verificación de la funcionalidad

> Decide si el fallo está en la prueba, el código o la spec.

---

## Connections

Una prueba falla después de un cambio.

- ¿Qué ha cambiado desde la última ejecución correcta?
- ¿Quién decidió cuál era el resultado esperado?

---

## Concepts

### Fallo de la prueba

La preparación o la expectativa contradice el escenario.

### Fallo del código

La ejecución incumple un requisito claro.

### Fallo de la spec

El requisito admite interpretaciones incompatibles.

---

## Un fallo, tres preguntas

**Prueba** · ¿Hemos reproducido las condiciones del escenario?

**Código** · ¿Podemos observar el fallo fuera de la prueba?

**Spec** · ¿El requisito permite decidir qué resultado es correcto?

> ¿Qué evidencia necesitas antes de proponer una corrección?

---

## Concrete practice

### Reproduce antes de corregir

- Recupera el requisito, el escenario y los datos iniciales.
- Repite la acción fuera de la prueba.
- Compara la salida real con la expectativa del equipo.

---

## Concrete practice

### P1 · Localizar la causa

Justifica qué cambiarías y por qué.

1. Reproduce la diferencia.
2. Contrasta las tres fuentes.
3. Decide y repite.

[`M05-L03-P1.demo.md`](M05-L03-P1.demo.md)

---

## Después de la corrección

- Repite la prueba que detectó el fallo.
- Ejecuta las pruebas relacionadas para detectar regresiones.
- Conserva la prueba que protege el comportamiento.

**Informe de spec** · Registra los fallos o límites pendientes.

> ¿Qué requisito aún no puedes dar por verificado?

---

## Conclusion

### Idea clave

Justifica la corrección con el requisito y la ejecución.

### Comprueba lo aprendido

¿Cuándo pedirías una decisión al equipo?

### Siguiente paso

En **M06** revisarás la trazabilidad del cambio.

[Alberto Basalo](https://albertobasalo.dev)
