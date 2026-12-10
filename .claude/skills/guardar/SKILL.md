---
name: guardar
description: Revisa los cambios pendientes, los agrupa en commits por tipo con el convenio del proyecto y los sube al remoto. Úsala cuando pidan guardar, hacer commit, subir, proteger o hacer check-in de los cambios.
---

# Guardar

1. Ejecuta `git status` y `git diff` para ver los cambios.
2. Si hay archivos que no deben ir al repo (binarios, `bin/`, `obj/`, secretos), avisa y propón un `.gitignore`.
3. Agrupa los cambios por tipo: un commit por tipo. Si un tipo toca ámbitos sin relación, sepáralos.
4. Escribe cada mensaje con Conventional Commits y el convenio de `docs/proceso.md`:
   - Formato: `tipo(ámbito): resumen #id`.
   - Tipo: solo los del estándar, en inglés: `feat`, `fix`, `docs`, `style`, `refactor`, `perf`, `test`, `build`, `ci`, `chore`, `revert`.
   - Ámbito: siempre que se pueda (por ejemplo `cli`, `docs`, `skills`).
   - Resumen: en español, en minúsculas, máximo 72 caracteres con el id.
   - `#id`: la tarea, issue, spec o intent del cambio (por ejemplo `#S0001`). Búscalo en la rama, en los archivos cambiados o en mi petición. Si no lo encuentras, no lo pongas.
5. Muestra la lista de commits: mensaje y archivos de cada uno, y la rama. Espera mi aprobación.
6. Con mi aprobación, haz cada commit con sus archivos.
7. Haz `git push` de la rama actual. Si la rama no existe en el remoto, usa `git push -u origin <rama>`.
8. Si no hay remoto o el push falla, explica el error en una frase. Los commits quedan en local. No fuerces el push.