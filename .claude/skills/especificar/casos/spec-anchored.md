# Caso: peticiones y specs (Spec-anchored)

La relación es n:m. Una petición puede afectar a varias specs. Una spec puede servir a varias peticiones.

1. **Una petición escrita no se modifica.** Puedes editarla solo mientras dura la fase que la crea. Al acabar esa fase queda cerrada: no cambies su texto, sus enlaces ni su sección «Abierto».
2. Si el porqué cambia o crece, crea una petición nueva con el siguiente ID. En ella, enlaza la petición anterior y di si la amplía o la sustituye.
3. El slug de la petición nombra la necesidad, no el paso, porque puede tocar varias specs.
4. La petición lista en «Specs afectadas» las specs que toca al escribirlo. No añadas specs después.
5. La spec lleva la relación viva. Su sección «Peticiones» lista todas las peticiones que la motivan, de la más antigua a la más nueva. Marca las sustituidas.
6. Antes de crear archivos, pregunta:
   - Si una petición existente ya cubre la necesidad. Si la cubre, no crees otra: enlaza esa petición desde la spec.
   - Qué specs existentes afecta la petición y si hace falta una spec nueva. Ofrece las specs de `docs/specs/` como opciones.
7. Al reanudar un paso con una petición cerrada, no la edites. Actualiza solo la spec. Si aparece un porqué nuevo, aplica el punto 2.
