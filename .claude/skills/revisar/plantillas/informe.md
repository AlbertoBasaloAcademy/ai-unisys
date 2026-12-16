# Revisión de {origen}

> Generado por la skill `revisar` el {fecha y hora}.

## Alcance

- **Origen**: {rama | commit | carpeta} `{origen}`, en el commit `{hash corto}`.
- **Comparado con**: {`main` desde `{hash corto}` | el commit anterior | nada: se revisa la carpeta entera}.
- **Archivos revisados**: {n}.
- **Fuera del alcance**: {cambios sin commit u otros, o «Nada.»}

## Resultado

| Gravedad | Hallazgos |
|---|---|
| Alta | {n} |
| Media | {n} |
| Baja | {n} |

{Una o dos frases con la conclusión.}

## Herramientas

| Comando | Resultado |
|---|---|
| `{comando}` | {resultado real, u «Omitido: motivo»} |

## Hallazgos

{Si no hay, escribe «Ninguno.». Los enlaces son relativos a `docs/revisiones/`.}

### H1 · {título corto} · {Alta | Media | Baja}

- **Dónde**: [{archivo}:{línea}](../../{ruta}#L{línea})
- **Regla**: {la regla en una frase} ([{documento}](../{documento}.md#{sección}))
- **Evidencia**: {el código que la incumple}
- **Consecuencia**: {qué problema causa}
- **Solución propuesta**: {el cambio concreto, con código si es corto}

## Hallazgos previos

{Solo para una rama o un commit: incumplimientos en líneas que el origen no cambió. Una línea por cada uno: lugar, regla y solución. Si no hay, «Ninguno.». Para una carpeta, quita la sección.}

## Decisiones para el equipo

{Conflictos entre reglas, o entre una regla y el código: opciones y recomendación. Si no hay, «Ninguna.».}

## Observaciones

{Fallos claros o convenciones sin escribir. No cuentan como hallazgos. Si no hay, «Ninguna.».}

## Reglas comprobadas

| Regla | Documento | Resultado |
|---|---|---|
| {regla} | [{documento}](../{documento}.md#{sección}) | {Cumple | H1 | No comprobada: motivo} |
