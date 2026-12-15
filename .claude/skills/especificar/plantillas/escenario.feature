# Plantilla: escribe en docs/features/F000N-<slug>.feature. Borra esta línea. Repite el bloque del escenario las veces necesarias.
# Spec: ../specs/S{000N}.{slug}/S{000N}.{slug}.spec.md

@F{000N} @S{000N}
Feature: {Nombre de la spec}

  @S{000N}-R{N}
  Scenario: {Comportamiento que se prueba}
    Given {estado previo, con datos concretos}
    When {acción}
    Then {resultado esperado, con valores concretos}
