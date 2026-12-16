# Spec: ../specs/S0001.comando-ingerir/S0001.comando-ingerir.spec.md

@F0004 @S0001
Feature: Comando ingerir

  @S0001-R1 @S0001-R8
  Scenario: Crea el histórico si no existe el JSON ni su carpeta
    Given que no existe la carpeta "data"
    And un archivo "tareas.csv" con el contenido:
      """
      id,description,category,duration
      T1,Endpoint de login,backend,6
      T2,Pantalla de alta,frontend,5
      """
    When el desarrollador ejecuta "ingerir tareas.csv"
    Then el histórico de "data/historico.json" tiene estas tareas, en este orden:
      | id | description       | category | duration |
      | T1 | Endpoint de login | backend  | 6        |
      | T2 | Pantalla de alta  | frontend | 5        |
    And la salida estándar dice que hay 2 tareas nuevas, 0 que ya existían y 0 filas saltadas
    And la salida de error está vacía
    And el código de salida es 0

  @S0001-R1 @S0001-R2 @S0001-R8
  Scenario: Añade al final las tareas nuevas y conserva las que ya existen
    Given un histórico en "data/historico.json" con estas tareas:
      | id | description      | category | duration |
      | T2 | Pantalla de alta | frontend | 5        |
    And un archivo "tareas.csv" con el contenido:
      """
      id,description,category,duration
      T1,Endpoint de login,backend,6
      T2,Pantalla de alta cambiada,backend,9
      """
    When el desarrollador ejecuta "ingerir tareas.csv"
    Then el histórico de "data/historico.json" tiene estas tareas, en este orden:
      | id | description       | category | duration |
      | T2 | Pantalla de alta  | frontend | 5        |
      | T1 | Endpoint de login | backend  | 6        |
    And la salida estándar dice que hay 1 tarea nueva, 1 que ya existía y 0 filas saltadas
    And el código de salida es 0

  @S0001-R2
  Scenario: Distingue mayúsculas al comparar el id
    Given un histórico en "data/historico.json" con estas tareas:
      | id | description       | category | duration |
      | T1 | Endpoint de login | backend  | 6        |
    And un archivo "tareas.csv" con el contenido:
      """
      id,description,category,duration
      t1,Pantalla de alta,frontend,5
      """
    When el desarrollador ejecuta "ingerir tareas.csv"
    Then el histórico de "data/historico.json" tiene estas tareas, en este orden:
      | id | description       | category | duration |
      | T1 | Endpoint de login | backend  | 6        |
      | t1 | Pantalla de alta  | frontend | 5        |

  @S0001-R3
  Scenario: Lee comas y comillas dentro de un campo
    Given que no existe "data/historico.json"
    And un archivo "tareas.csv" con el contenido:
      """
      id,description,category,duration
      T1,"Endpoint de login, con ""recordarme""",backend,6
      """
    When el desarrollador ejecuta "ingerir tareas.csv"
    Then la descripción de la tarea "T1" en "data/historico.json" es:
      """
      Endpoint de login, con "recordarme"
      """

  @S0001-R3
  Scenario: Lee un salto de línea dentro de un campo
    Given que no existe "data/historico.json"
    And un archivo "tareas.csv" con el contenido:
      """
      id,description,category,duration
      T1,"Endpoint de login
      con recordarme",backend,6
      """
    When el desarrollador ejecuta "ingerir tareas.csv"
    Then la descripción de la tarea "T1" en "data/historico.json" tiene dos líneas: "Endpoint de login" y "con recordarme"

  @S0001-R3
  Scenario: Admite columnas en otro orden e ignora columnas de más y líneas en blanco
    Given que no existe "data/historico.json"
    And un archivo "tareas.csv" con el contenido:
      """
      duration,sprint,category,id,description
      6,12,backend,T1,Endpoint de login

      5,12,frontend,T2,Pantalla de alta
      """
    When el desarrollador ejecuta "ingerir tareas.csv"
    Then el histórico de "data/historico.json" tiene estas tareas, en este orden:
      | id | description       | category | duration |
      | T1 | Endpoint de login | backend  | 6        |
      | T2 | Pantalla de alta  | frontend | 5        |
    And la salida de error está vacía

  @S0001-R4
  Scenario: Recorta los campos y guarda la categoría en minúsculas
    Given que no existe "data/historico.json"
    And un archivo "tareas.csv" con el contenido:
      """
      id,description,category,duration
       T1 , Endpoint de login , Backend , 6 
      """
    When el desarrollador ejecuta "ingerir tareas.csv"
    Then "data/historico.json" contiene una sola tarea, con estos valores exactos:
      | campo       | valor               |
      | id          | "T1"                |
      | description | "Endpoint de login" |
      | category    | "backend"           |
      | duration    | 6                   |

  @S0001-R5
  Scenario: Guarda el histórico como una lista JSON legible y sangrada
    Given que no existe "data/historico.json"
    And un archivo "tareas.csv" con el contenido:
      """
      id,description,category,duration
      T1,Cálculo de envíos,backend,6
      """
    When el desarrollador ejecuta "ingerir tareas.csv"
    Then "data/historico.json" es una lista con una tarea que tiene solo los campos "id", "description", "category" y "duration"
    And cada campo está en su propia línea, con sangría
    And el texto "Cálculo de envíos" se lee tal cual en el archivo

  @S0001-R6 @S0001-R8
  Scenario Outline: Salta una fila no válida, avisa y sigue con las demás
    Given que no existe "data/historico.json"
    And un archivo "tareas.csv" con el contenido:
      """
      id,description,category,duration
      <fila>
      T2,Pantalla de alta,frontend,5
      """
    When el desarrollador ejecuta "ingerir tareas.csv"
    Then el histórico de "data/historico.json" tiene estas tareas, en este orden:
      | id | description      | category | duration |
      | T2 | Pantalla de alta | frontend | 5        |
    And la salida de error avisa de la línea 2 y dice que <motivo>
    And la salida estándar dice que hay 1 tarea nueva, 0 que ya existían y 1 fila saltada
    And el código de salida es 0

    Examples:
      | fila                             | motivo                               |
      | ,Endpoint de login,backend,6     | falta el id                          |
      | T1,,backend,6                    | falta la descripción                 |
      | T1,Endpoint de login,,6          | falta la categoría                   |
      | T1,Endpoint de login,backend,    | falta la duración                    |
      | T1,Endpoint de login,backend,0   | la duración no es un entero positivo |
      | T1,Endpoint de login,backend,-2  | la duración no es un entero positivo |
      | T1,Endpoint de login,backend,4.5 | la duración no es un entero positivo |
      | T1,Endpoint de login,backend,dos | la duración no es un entero positivo |

  @S0001-R7 @S0001-R8
  Scenario: Añade solo la primera fila válida de un id repetido en el CSV
    Given que no existe "data/historico.json"
    And un archivo "tareas.csv" con el contenido:
      """
      id,description,category,duration
      T1,Endpoint de login,backend,0
      T1,Endpoint de pedidos,backend,6
      T1,Endpoint de pagos,backend,4
      """
    When el desarrollador ejecuta "ingerir tareas.csv"
    Then el histórico de "data/historico.json" tiene estas tareas, en este orden:
      | id | description         | category | duration |
      | T1 | Endpoint de pedidos | backend  | 6        |
    And la salida de error avisa de la línea 2 y dice que la duración no es un entero positivo
    And la salida de error avisa de la línea 4 y dice que el id "T1" está repetido en el CSV
    And la salida estándar dice que hay 1 tarea nueva, 0 que ya existían y 2 filas saltadas
    And el código de salida es 0

  @S0001-R9
  Scenario Outline: Para sin tocar el histórico si no puede leer el CSV
    Given un histórico en "data/historico.json" con estas tareas:
      | id | description       | category | duration |
      | T1 | Endpoint de login | backend  | 6        |
    And <estado del CSV>
    When el desarrollador ejecuta "ingerir tareas.csv"
    Then la salida de error dice que <motivo>
    And el código de salida es distinto de 0
    And el contenido de "data/historico.json" es idéntico al de antes de la ejecución

    Examples:
      | estado del CSV                                                       | motivo                                |
      | que no existe "tareas.csv"                                           | no existe "tareas.csv"                |
      | un archivo "tareas.csv" sin permiso de lectura para el desarrollador | no se puede abrir "tareas.csv"        |
      | un archivo "tareas.csv" vacío                                        | al CSV le falta la cabecera           |
      | un archivo "tareas.csv" con la cabecera "id,description,category"    | al CSV le falta la columna "duration" |

  @S0001-R9
  Scenario: Para sin tocar el JSON si está dañado
    Given un archivo "data/historico.json" con el contenido:
      """
      { "id": "T1"
      """
    And un archivo "tareas.csv" con el contenido:
      """
      id,description,category,duration
      T2,Pantalla de alta,frontend,5
      """
    When el desarrollador ejecuta "ingerir tareas.csv"
    Then la salida de error dice que "data/historico.json" está dañado
    And el código de salida es distinto de 0
    And el contenido de "data/historico.json" es idéntico al de antes de la ejecución

  @S0001-R9
  Scenario: Para y conserva el histórico si no puede guardar el JSON
    Given un histórico en "data/historico.json" con estas tareas:
      | id | description       | category | duration |
      | T1 | Endpoint de login | backend  | 6        |
    And que el desarrollador no tiene permiso de escritura en la carpeta "data" ni en "data/historico.json"
    And un archivo "tareas.csv" con el contenido:
      """
      id,description,category,duration
      T2,Pantalla de alta,frontend,5
      """
    When el desarrollador ejecuta "ingerir tareas.csv"
    Then la salida de error dice que no se puede guardar "data/historico.json"
    And el código de salida es distinto de 0
    And el contenido de "data/historico.json" es idéntico al de antes de la ejecución

  @S0001-R10
  Scenario: Falta la ruta del CSV
    Given un histórico en "data/historico.json" con estas tareas:
      | id | description       | category | duration |
      | T1 | Endpoint de login | backend  | 6        |
    When el desarrollador ejecuta "ingerir"
    Then la salida de error dice "Error: falta la ruta del CSV. Uso: ingerir <csv>"
    And el código de salida es 1
    And el contenido de "data/historico.json" es idéntico al de antes de la ejecución
