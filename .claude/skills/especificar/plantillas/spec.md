# S{000N} · {Nombre de la spec}

<!-- Escribe en docs/specs/S000N.<slug>/S000N.<slug>.spec.md.
Cada fase escribe solo su sección: Problema, Solución o Verificación. La fase problema escribe también la cabecera.
En cada Abierto, si no hay preguntas, deja la frase fija. Si las hay, sustitúyela por casillas "- [ ] {Pregunta}". -->

> **Spec** · Camino: {Spec-first | Spec-anchored}. [Roadmap](../../proceso.md#roadmap): paso {N}.
> Qué se construye: [producto](../../producto.md). Con qué tecnología: [tecnología](../../tecnologia.md). Las palabras: [glosario](../../glosario.md).

<!-- Condicional: Peticiones solo va si alguna petición motiva la spec. -->

## Peticiones

1. [P{000N} · {Necesidad}](../../peticiones/P{000N}.{slug}.peticion.md): {qué pide a esta spec}. {Amplía o sustituye P000M, si es el caso}.

## Problema

<!-- Condicional: Porqué solo va en Spec-first. En Spec-anchored, el porqué está en la petición. -->

### Porqué

- **Para quién**: {quién tiene la necesidad, con enlace a producto}.
- **Necesidad**: {qué falta hoy y por qué importa}.
- **Resultado**: {qué consigue cuando el cambio está hecho}.

### Alcance

#### Entra

- {Qué incluye el paso}.

#### No entra

- {Qué queda fuera y por qué}.

### Abierto

- Ninguna pregunta abierta en el problema.

## Solución

### Contrato

#### Entradas

- {Argumentos, archivos y su formato}.

#### Transformaciones

- {Regla que convierte las entradas en salidas}.

#### Salidas

- {Qué se escribe, dónde, con qué formato y con qué código de salida}.

### Errores y resultados previos

- {Qué causa un error y qué ve el desarrollador}.
- {Qué pasa con lo que ya existía}.

### Decisiones

<!-- Condicional: quita el grupo que no tenga decisiones. -->

Acordadas:

- **{Decisión}.** Motivo: {por qué}. Coste: {a qué se renuncia}.

Mías, delegadas por el desarrollador o sin preguntar (revisables):

- **{Decisión}.** Motivo: {por qué}. Coste: {a qué se renuncia}.

Preguntas abiertas del [problema](#abierto) que ya tienen respuesta:

- **{Pregunta}**: {respuesta}.

### Cómo

{Dos frases: cómo se cumple el contrato, con enlace a la arquitectura}.

### Abierto

- Ninguna pregunta abierta en la solución.

## Verificación

Escenarios: [F{000N}-{slug}](../../features/F{000N}-{slug}.feature).

Requisitos sacados del [contrato](#contrato) y de los [errores y resultados previos](#errores-y-resultados-previos).

- [ ] `R1` {Requisito en EARS}.

### Abierto

- Ninguna pregunta abierta en la verificación.
