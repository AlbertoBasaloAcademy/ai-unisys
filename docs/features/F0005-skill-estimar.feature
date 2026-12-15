# Spec: ../specs/S0005.skill-estimar/S0005.skill-estimar.spec.md

@F0005 @S0005
Feature: Skill estimar

  @S0005-R1
  Scenario: Elige una categoría del histórico
    Given un histórico en "data/historico.json" con estas tareas:
      | id | description         | category | duration |
      | T1 | Endpoint de login   | backend  | 6        |
      | T2 | Pantalla de alta    | frontend | 5        |
      | T3 | Pruebas del carrito | pruebas  | 3        |
    When el desarrollador ejecuta "/estimar Crear un endpoint para consultar pedidos"
    Then la skill muestra la línea "Categoría: backend (1 tarea)"

  @S0005-R2
  Scenario: Asigna la dificultad normal si la descripción no permite valorarla
    Given un histórico en "data/historico.json" con estas tareas:
      | id | description       | category | duration |
      | T1 | Endpoint de login | backend  | 6        |
    When el desarrollador ejecuta "/estimar Un endpoint"
    Then la línea de la dificultad empieza por "Dificultad: normal (factor 1)"

  @S0005-R3
  Scenario: Usa la estimación del comando y no la mediana de la lista
    Given un histórico en "data/historico.json" con estas tareas:
      | id | description         | category | duration |
      | T1 | Endpoint de login   | backend  | 4        |
      | T2 | Endpoint de pedidos | backend  | 5        |
    When el desarrollador ejecuta "/estimar Crear un endpoint de pagos"
    Then la skill muestra la línea "Estimación: 5 horas"
    And la salida no contiene "4.5" ni "4,5"

  @S0005-R2 @S0005-R4 @S0005-R5
  Scenario Outline: Corrige la estimación con el factor de la dificultad y muestra las cuatro líneas
    Given un histórico en "data/historico.json" con estas tareas:
      | id | description         | category | duration   |
      | T1 | Endpoint de login   | backend  | <duracion> |
      | T2 | Endpoint de pedidos | backend  | <duracion> |
    And una tarea que la skill clasifica con la categoría "backend" y la dificultad "<dificultad>"
    When el desarrollador ejecuta "/estimar" con la descripción de esa tarea
    Then la primera línea es "Categoría: backend (2 tareas)"
    And la segunda línea empieza por "Dificultad: <dificultad> (factor <factor>)" y da el motivo en una frase
    And la tercera línea es "Estimación: <estimacion>"
    And la cuarta línea es "Estimación corregida: <corregida>"

    Examples:
      | duracion | dificultad | factor | estimacion | corregida |
      | 5        | fácil      | 0,75   | 5 horas    | 4 horas   |
      | 5        | normal     | 1      | 5 horas    | 5 horas   |
      | 5        | difícil    | 1,5    | 5 horas    | 8 horas   |
      | 6        | fácil      | 0,75   | 6 horas    | 5 horas   |
      | 1        | fácil      | 0,75   | 1 hora     | 1 hora    |

  @S0005-R6
  Scenario: Pide la descripción si falta
    When el desarrollador ejecuta "/estimar"
    Then la skill pide la descripción de la tarea
    And la skill no ejecuta ningún comando de la CLI

  @S0005-R7
  Scenario: Para si ninguna categoría encaja
    Given un histórico en "data/historico.json" con estas tareas:
      | id | description       | category | duration |
      | T1 | Endpoint de login | backend  | 6        |
      | T2 | Pantalla de alta  | frontend | 5        |
    When el desarrollador ejecuta "/estimar Traducir al inglés el contrato de un cliente"
    Then la skill dice que ninguna categoría encaja con la tarea
    And la skill muestra las categorías válidas: "backend" y "frontend"
    And la skill no da ninguna estimación

  @S0005-R8
  Scenario: Para si el histórico está vacío
    Given que no existe "data/historico.json"
    When el desarrollador ejecuta "/estimar Crear un endpoint de pagos"
    Then la skill dice que hace falta la ingesta
    And la skill no da ninguna estimación
    And "data/historico.json" sigue sin existir

  @S0005-R9
  Scenario: Para si un comando de la CLI falla
    Given un archivo "data/historico.json" con el contenido:
      """
      { "id": "T1"
      """
    When el desarrollador ejecuta "/estimar Crear un endpoint de pagos"
    Then la skill muestra el motivo que da la CLI: el JSON no es una lista de tareas
    And la skill no da ninguna estimación
