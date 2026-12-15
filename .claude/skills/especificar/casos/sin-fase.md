# Caso: sin fase

Haz las fases pendientes del paso.

1. Una fase está pendiente si falta su resultado:
   - `problema`: la spec no existe o no tiene la sección Problema.
   - `solucion`: la spec no tiene la sección Solución.
   - `verificacion`: la spec no tiene la sección Verificación, o falta su `.feature` o algún requisito no tiene escenario.
   - En Spec-less, el acuerdo de la fase no está en el chat.
2. Una sección vacía cuenta como pendiente. Las preguntas de «Abierto» no hacen pendiente una fase.
3. Di qué fases vas a hacer.
4. Hazlas en orden: `problema`, `solucion` y `verificacion`. Cada una sigue todas sus reglas, también sus preguntas. Lee el archivo de cada fase al empezarla.
5. Si no hay ninguna pendiente, avisa y para. No rehagas una fase terminada: para eso hay que pedirla por su nombre.
