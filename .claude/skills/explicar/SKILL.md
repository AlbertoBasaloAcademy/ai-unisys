---
name: explicar
description: Explica un módulo o un tema del proyecto en una página HTML.
disable-model-invocation: true
argument-hint: "[tema]"
---

# Explicar

1. Lee `$ARGUMENTS`. Sin tema, usa la rama actual como nombre y resume el módulo con `git log --branches --not main` (la rama del módulo y las que salen de ella, como un prototipo) y los documentos y el código que cambiaron.
2. Con tema, búscalo en el historial, los documentos y el código del repo actual. Si el módulo ya se combinó, busca su rama o su merge.
3. Escribe una sola página en `docs/explicaciones/<tema>.html`. Conserva el nombre de la rama para el módulo por defecto (por ejemplo `M02-analisis.html`). Para un tema, usa minúsculas, guiones y letras sin tildes.
4. Hazla sobria y autocontenida. Pon el CSS en la página y usa SVG integrado si incluyes diagramas. Usa solo recursos de la propia página y enlaces relativos a documentos del repo.
5. Explica qué se hizo, por qué y cómo encaja, con una idea por sección. Usa solo hechos respaldados por el repo. No listes commits.
6. Deja el HTML para revisión. No hagas commit.
