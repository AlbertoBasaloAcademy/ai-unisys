# Spec: ../specs/S0004.comando-estimar/S0004.comando-estimar.spec.md

@F0003 @S0004
Feature: Comando estimar

  @S0004-R1
  Scenario: Estima solo la categoría pedida
    Given un histórico en "data/historico.json" con estas tareas:
      | id | description         | category | duration |
      | T1 | Endpoint de login   | backend  | 9        |
      | T2 | Pantalla de alta    | frontend | 5        |
      | T3 | Endpoint de pedidos | backend  | 3        |
      | T4 | Endpoint de pagos   | backend  | 4        |
    When el desarrollador ejecuta "estimar --categoria backend"
    Then la salida estándar es:
      """
      backend: 3 tareas, estimación 4
      """
    And el código de salida es 0

  @S0004-R2
  Scenario: Escribe "1 tarea" si la categoría tiene una sola tarea
    Given un histórico en "data/historico.json" con estas tareas:
      | id | description         | category | duration |
      | T1 | Pruebas del carrito | pruebas  | 3        |
    When el desarrollador ejecuta "estimar --categoria pruebas"
    Then la salida estándar es:
      """
      pruebas: 1 tarea, estimación 3
      """

  @S0004-R3
  Scenario: Redondea hacia arriba la mediana 4,5
    Given un histórico en "data/historico.json" con estas tareas:
      | id | description         | category | duration |
      | T1 | Endpoint de login   | backend  | 4        |
      | T2 | Endpoint de pedidos | backend  | 5        |
    When el desarrollador ejecuta "estimar --categoria backend"
    Then la salida estándar es:
      """
      backend: 2 tareas, estimación 5
      """

  @S0004-R4
  Scenario Outline: Encuentra la categoría aunque cambien las mayúsculas o los espacios de los extremos
    Given un histórico en "data/historico.json" con estas tareas:
      | id | description       | category | duration |
      | T1 | Endpoint de login | backend  | 6        |
    When el desarrollador ejecuta "estimar --categoria <categoria>"
    Then la salida estándar es:
      """
      backend: 1 tarea, estimación 6
      """

    Examples:
      | categoria   |
      | Backend     |
      | ' backend ' |

  @S0004-R5
  Scenario: Para y lista las categorías válidas si la categoría no tiene tareas
    Given un histórico en "data/historico.json" con estas tareas:
      | id | description         | category | duration |
      | T1 | Pruebas del carrito | pruebas  | 3        |
      | T2 | Endpoint de login   | backend  | 6        |
    When el desarrollador ejecuta "estimar --categoria movil"
    Then la salida estándar está vacía
    And la salida de error dice que la categoría "movil" no tiene tareas en el histórico
    And la salida de error lista las categorías válidas en este orden: "backend, pruebas"
    And el código de salida es distinto de 0

  @S0004-R6 @S0004-R9
  Scenario: Para si no existe el JSON, y no lo crea
    Given que no existe "data/historico.json"
    When el desarrollador ejecuta "estimar --categoria backend"
    Then la salida estándar está vacía
    And la salida de error dice que el histórico está vacío y que hace falta la ingesta
    And el código de salida es distinto de 0
    And "data/historico.json" sigue sin existir

  @S0004-R6
  Scenario: Para si el JSON no tiene tareas
    Given un archivo "data/historico.json" con el contenido "[]"
    When el desarrollador ejecuta "estimar --categoria backend"
    Then la salida estándar está vacía
    And la salida de error dice que el histórico está vacío y que hace falta la ingesta
    And el código de salida es distinto de 0

  @S0004-R7
  Scenario Outline: Para si falta la categoría o está vacía
    Given un histórico en "data/historico.json" con estas tareas:
      | id | description       | category | duration |
      | T1 | Endpoint de login | backend  | 6        |
    When el desarrollador ejecuta "<comando>"
    Then la salida estándar está vacía
    And la salida de error dice que falta la categoría
    And el código de salida es distinto de 0

    Examples:
      | comando                  |
      | estimar                  |
      | estimar --categoria ''   |
      | estimar --categoria '  ' |

  @S0004-R8
  Scenario: Para si no puede leer el JSON
    Given un archivo "data/historico.json" sin permiso de lectura para el desarrollador
    When el desarrollador ejecuta "estimar --categoria backend"
    Then la salida estándar está vacía
    And la salida de error dice que no se puede leer "data/historico.json"
    And el código de salida es distinto de 0

  @S0004-R8
  Scenario: Para si el JSON no es una lista de tareas
    Given un archivo "data/historico.json" con el contenido:
      """
      { "id": "T1"
      """
    When el desarrollador ejecuta "estimar --categoria backend"
    Then la salida estándar está vacía
    And la salida de error dice que el JSON no es una lista de tareas
    And el código de salida es distinto de 0

  @S0004-R8
  Scenario Outline: Para si una tarea no es válida, aunque sea de otra categoría
    Given un archivo "data/historico.json" con el contenido:
      """
      [
        { "id": "T1", "description": "Endpoint de login", "category": "backend", "duration": 6 },
        <tarea>
      ]
      """
    When el desarrollador ejecuta "estimar --categoria backend"
    Then la salida estándar está vacía
    And la salida de error dice que <motivo>
    And el código de salida es distinto de 0

    Examples:
      | tarea                                                                                    | motivo                               |
      | { "id": "T2", "description": "Pantalla de alta", "duration": 5 }                         | a una tarea le falta la categoría    |
      | { "id": "T2", "description": "Pantalla de alta", "category": "frontend", "duration": 0 } | la duración no es un entero positivo |

  @S0004-R9
  Scenario: No cambia el JSON del histórico
    Given un histórico en "data/historico.json" con estas tareas:
      | id | description       | category | duration |
      | T1 | Endpoint de login | backend  | 6        |
    When el desarrollador ejecuta "estimar --categoria backend"
    Then el contenido de "data/historico.json" es idéntico al de antes de la ejecución
