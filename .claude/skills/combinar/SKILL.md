---
name: combinar
description: Repasa los commits de la rama actual agrupados por tipo, la combina en main con merge --no-ff y la sube al remoto. Si recibe un nombre, abre la rama siguiente.
argument-hint: "[rama-siguiente]"
disable-model-invocation: true
---

# Combinar

Argumento opcional: `$ARGUMENTS` es el nombre de la rama siguiente (por ejemplo `M02-contexto`).

1. Ejecuta `git status`. Si hay cambios sin commit, usa `/guardar` antes.
2. Anota la rama actual. Si es `main`, explica que no hay nada que combinar.
3. Ejecuta `git fetch origin` para tener `main` al día.
4. Lista los commits de la rama que no están en `main`: `git log --oneline main..HEAD`. Si no hay ninguno, avísame.
5. Agrupa los commits por tipo de Conventional Commits (`feat`, `fix`, `docs`, `build`, `chore`…). Muestra cada grupo con sus mensajes.
6. Muestra el plan:
   - La rama que entra en `main`.
   - El mensaje del merge: `Merge branch '<rama>'` y, debajo, el resumen por tipo.
   - La rama siguiente, si la hay en `$ARGUMENTS`.
7. Combina sin aprobación.
   1. `git switch main` y `git pull --ff-only origin main`.
   2. `git merge --no-ff <rama>` con el mensaje del plan.
   3. `git push origin main`.
8. Si hay conflictos, para. Lista los archivos en conflicto y espera mis instrucciones. No uses `--force` ni deshagas nada sin mi permiso.
9. Si `$ARGUMENTS` tiene un nombre:
    1. Crea la rama desde `main`: `git switch -c <rama-siguiente>`.
    2. Súbela con `git push -u origin <rama-siguiente>`.
10. Si no hay remoto o el push falla, explica el error en una frase. El merge queda en local. No fuerces el push.
11. Termina con un resumen corto: rama combinada, commit del merge y rama actual.
