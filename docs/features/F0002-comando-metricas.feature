# Spec: ../specs/S0003.comando-metricas/S0003.comando-metricas.spec.md

@F0002 @S0003
Feature: Comando metricas

  @S0003-R1
  Scenario: Lista cada categoría con su número de tareas, su mediana y su media
    Given un histórico en "data/historico.json" con estas tareas:
      | id | description         | category | duration |
      | T1 | Endpoint de login   | backend  | 9        |
      | T2 | Pantalla de alta    | frontend | 5        |
      | T3 | Endpoint de pedidos | backend  | 3        |
      | T4 | Endpoint de pagos   | backend  | 4        |
      | T5 | Pantalla de pedidos | frontend | 8        |
    When el desarrollador ejecuta "metricas"
    Then la salida estándar es:
      """
      backend: 3 tareas, mediana 4.0, media 5.3
      frontend: 2 tareas, mediana 6.5, media 6.5
      """
    And el código de salida es 0

  @S0003-R2
  Scenario: Escribe "1 tarea" si la categoría tiene una sola tarea
    Given un histórico en "data/historico.json" con estas tareas:
      | id | description         | category | duration |
      | T1 | Pruebas del carrito | pruebas  | 3        |
    When el desarrollador ejecuta "metricas"
    Then la salida estándar es:
      """
      pruebas: 1 tarea, mediana 3.0, media 3.0
      """

  @S0003-R3
  Scenario: Ordena las categorías por nombre y no por su posición en el JSON
    Given un histórico en "data/historico.json" con estas tareas:
      | id | description         | category | duration |
      | T1 | Pruebas del carrito | pruebas  | 3        |
      | T2 | Pantalla de alta    | frontend | 5        |
      | T3 | Endpoint de login   | backend  | 6        |
    When el desarrollador ejecuta "metricas"
    Then la salida estándar es:
      """
      backend: 1 tarea, mediana 6.0, media 6.0
      frontend: 1 tarea, mediana 5.0, media 5.0
      pruebas: 1 tarea, mediana 3.0, media 3.0
      """

  @S0003-R4
  Scenario Outline: Escribe la mediana y la media con un decimal y con punto en cualquier máquina
    Given una máquina con la configuración regional "<region>"
    And un histórico en "data/historico.json" con estas tareas:
      | id | description         | category | duration     |
      | T1 | Endpoint de login   | backend  | <duracion_1> |
      | T2 | Endpoint de pedidos | backend  | <duracion_2> |
      | T3 | Endpoint de pagos   | backend  | <duracion_3> |
      | T4 | Endpoint de envíos  | backend  | <duracion_4> |
    When el desarrollador ejecuta "metricas"
    Then la salida estándar es:
      """
      backend: 4 tareas, mediana <mediana>, media <media>
      """

    Examples:
      | region | duracion_1 | duracion_2 | duracion_3 | duracion_4 | mediana | media |
      | es-ES  | 2          | 4          | 5          | 11         | 4.5     | 5.5   |
      | es-ES  | 2          | 4          | 4          | 10         | 4.0     | 5.0   |
      | en-US  | 2          | 4          | 5          | 11         | 4.5     | 5.5   |
      | en-US  | 2          | 4          | 4          | 10         | 4.0     | 5.0   |

  @S0003-R5
  Scenario: Redondea hacia arriba la media 4,25
    Given un histórico en "data/historico.json" con estas tareas:
      | id | description         | category | duration |
      | T1 | Endpoint de login   | backend  | 4        |
      | T2 | Endpoint de pedidos | backend  | 4        |
      | T3 | Endpoint de pagos   | backend  | 4        |
      | T4 | Endpoint de envíos  | backend  | 5        |
    When el desarrollador ejecuta "metricas"
    Then la salida estándar es:
      """
      backend: 4 tareas, mediana 4.0, media 4.3
      """

  @S0003-R6 @S0003-R8
  Scenario: Avisa de que el histórico está vacío si no existe el JSON, y no lo crea
    Given que no existe "data/historico.json"
    When el desarrollador ejecuta "metricas"
    Then la salida estándar está vacía
    And la salida de error dice que el histórico está vacío
    And el código de salida es 0
    And "data/historico.json" sigue sin existir

  @S0003-R6
  Scenario: Avisa de que el histórico está vacío si el JSON no tiene tareas
    Given un archivo "data/historico.json" con el contenido "[]"
    When el desarrollador ejecuta "metricas"
    Then la salida estándar está vacía
    And la salida de error dice que el histórico está vacío
    And el código de salida es 0

  @S0003-R7
  Scenario: Para si no puede leer el JSON
    Given un archivo "data/historico.json" sin permiso de lectura para el desarrollador
    When el desarrollador ejecuta "metricas"
    Then la salida estándar está vacía
    And la salida de error dice que no se puede leer "data/historico.json"
    And el código de salida es distinto de 0

  @S0003-R7
  Scenario: Para si el JSON no es una lista de tareas
    Given un archivo "data/historico.json" con el contenido:
      """
      { "id": "T1"
      """
    When el desarrollador ejecuta "metricas"
    Then la salida estándar está vacía
    And la salida de error dice que el JSON no es una lista de tareas
    And el código de salida es distinto de 0

  @S0003-R7
  Scenario Outline: Para sin dar ninguna métrica si una tarea no es válida
    Given un archivo "data/historico.json" con el contenido:
      """
      [
        { "id": "T1", "description": "Pantalla de alta", "category": "frontend", "duration": 5 },
        <tarea>
      ]
      """
    When el desarrollador ejecuta "metricas"
    Then la salida estándar está vacía
    And la salida de error dice que <motivo>
    And el código de salida es distinto de 0

    Examples:
      | tarea                                                                                      | motivo                               |
      | { "id": "T2", "description": "Endpoint de login", "duration": 6 }                          | a una tarea le falta la categoría    |
      | { "id": "T2", "description": "Endpoint de login", "category": "backend", "duration": 0 }   | la duración no es un entero positivo |
      | { "id": "T2", "description": "Endpoint de login", "category": "backend", "duration": 4.5 } | la duración no es un entero positivo |

  @S0003-R8
  Scenario: No cambia el JSON del histórico
    Given un histórico en "data/historico.json" con estas tareas:
      | id | description       | category | duration |
      | T1 | Endpoint de login | backend  | 6        |
    When el desarrollador ejecuta "metricas"
    Then el contenido de "data/historico.json" es idéntico al de antes de la ejecución
