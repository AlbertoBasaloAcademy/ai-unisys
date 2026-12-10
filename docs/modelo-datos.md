# Modelo del dominio

> **Modelo del dominio** · **Dominio**: las entidades que guarda la aplicación y cómo se relacionan.
> Qué se construye: [producto](producto.md). Con qué tecnología: [tecnología](tecnologia.md). Las palabras: [glosario](glosario.md).

```mermaid
erDiagram
    HISTORICO ||--o{ TAREA : contiene
    CATEGORIA ||--|{ TAREA : clasifica

    TAREA {
        string id PK
        string category FK
    }
    CATEGORIA {
        string name PK
    }
```

- **Histórico**. Las tareas terminadas, con sus duraciones. Contiene cero o más tareas: está vacío antes de la primera ingesta. Hay un solo histórico, guardado en un fichero JSON local.
- **Tarea**. Una unidad de trabajo del equipo. Tiene un `id` único en el histórico, una descripción, una categoría y una duración en horas enteras positivas. Pertenece a una sola categoría.
- **Categoría**. El tipo de una tarea. Clasifica una o más tareas: solo existe si hay tareas suyas en el histórico.

## Fuera del modelo

- **Métrica** y **Estimación** son valores calculados sobre el histórico. La aplicación no los guarda.

## Abierto

- [ ] ¿Qué categorías tiene el CSV ficticio? (ver [glosario](glosario.md#abierto))
