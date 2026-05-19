# README — Minijuego de Laberinto Procedural en Unity

## Descripción del proyecto:

Este proyecto consiste en un minijuego desarrollado en Unity basado en la generación procedural de laberintos utilizando el algoritmo de Prim. El jugador controla una esfera que debe recorrer un laberinto generado dinámicamente, recoger todos los coleccionables y alcanzar la meta evitando caer en agujeros.

El proyecto combina:
- Generación procedural
- Física con Rigidbody
- Diseño de niveles dinámicos
- Sistema de puntuación y vidas
- Progresión de dificultad
- Controles para PC y dispositivos móviles

## Generación procedural del laberinto:

El tablero se genera completamente por código utilizando una adaptación del algoritmo de Prim para laberintos.
Características implementadas:
- Generación aleatoria en cada partida
- Camino válido garantizado entre inicio y meta
- Tamaño configurable del laberinto
- Colocación procedural de:
  - Muros
  - Agujeros
  - Coleccionables
  - Meta final

## Jugabilidad

El jugador controla una pelota mediante físicas utilizando un `Rigidbody`.

El movimiento se basa en:
- Rotación del tablero
- Inclinación mediante teclado (PC)
- Compatibilidad con giroscopio en móvil

Objetivos del jugador:

- Recoger todas las esferas
- Evitar agujeros
- Llegar a la meta
- Superar los 5 niveles

## Sistema de puntuación

Existen 3 tipos de coleccionables:

| Tipo | Puntos |
|---|---|
| Coin1 | 10 |
| Coin2 | 20 |
| Coin3 | 50 |

El sistema de puntuación se gestiona desde `GameManager`.

# Sistema de vidas

El jugador dispone de 3 vidas.

Se pierde una vida cuando:
- La pelota cae al vacío
- La pelota entra en un agujero

Cuando las vidas llegan a 0:
- Se muestra pantalla de derrota
- El juego se pausa

## Sistema de niveles

El juego cuenta con 5 niveles progresivos.

La dificultad aumenta mediante:

- Mayor tamaño del laberinto
- Más agujeros
- Mayor sensibilidad del tablero
- Mayor densidad de trampas

El tamaño del laberinto se calcula con: math  size = 5 + (nivel * 2)

# Implementación del algoritmo de Prim

El núcleo del proyecto es la generación procedural del laberinto.

## Funcionamiento general

1. Se crea una matriz llena de muros.
2. Se selecciona una celda inicial.
3. Se añaden las fronteras vecinas.
4. Mientras existan fronteras:
   - Se selecciona una frontera aleatoria.
   - Se conecta con un vecino válido.
   - Se elimina el muro intermedio.
5. El proceso termina cuando no quedan fronteras.

## Representación del laberinto

El laberinto se almacena mediante una matriz 2D de enteros.

| Valor | Significado |
|       |        
| 0     | Muro 
| 1     | Camino
| 2     | Agujero 
| 3     | Coleccionable 
| 4     | Meta 

# Arquitectura del proyecto-Scripts principales

### `MazeGenerator.cs`

Responsable de:
- Generación procedural
- Algoritmo de Prim
- Colocación de elementos especiales
- Validación de caminos posibles
- Instanciación del tablero

Funciones destacadas:

- `GenerateMaze()`
- `PlaceSpecialElements()`
- `DrawMaze()`
- `EsPosibleGanar()`
- `GameManager.cs`

Gestiona:

- Estado general del juego
- Sistema de puntuación
- Sistema de vidas
- Cambio de niveles
- UI
- Sonidos
- Reinicio de partida

Implementa patrón Singleton:

```csharp public static GameManager instance; ```

### `BallMovementController.cs`

Controla el movimiento físico de la pelota mediante:

- `Rigidbody`
- Fuerzas físicas
- Limitación de velocidad
- Gravedad adicional

### `BoardTilter.cs`

Controla la inclinación del tablero:

- Input por teclado
- Compatibilidad con giroscopio
- Rotación suave del escenario

### `BallHandler.cs`

Gestiona:
- Colisiones
- Recolección de monedas
- Detección de muerte
- Interacción con meta y agujeros

### `RotateItem.cs`
Añade rotación visual continua a los coleccionables.

# Prefabs utilizados

El proyecto utiliza instanciación dinámica mediante `Instantiate()` para generar:
- Muros
- Suelo
- Agujeros
- Coleccionables
- Meta

Todo el tablero se construye proceduralmente durante la ejecución.

# Controles PC y Móvil

| Tecla | Acción |
|       |    
| WASD / Flechas | Inclinar tablero |

## Móvil

El juego soporta giroscopio utilizando:

```csharp Input.gyro.gravity ```

# Aspectos técnicos utilizados: Física
Uso de:
- Rigidbody
- Fuerzas físicas
- Collision Detection
- Interpolation

## Generación procedural

Uso de:
- Matrices 2D
- Random.Range()
- Instanciación dinámica
- Algoritmo de Prim

## UI

Interfaz realizada con TextMeshPro:
- Puntuación
- Vidas
- Nivel actual
- Monedas restantes
- Pantallas de victoria y derrota

# Problemas encontrados

## 1. Física inestable de la pelota

Problema:
- La pelota atravesaba objetos o rebotaba incorrectamente.

Solución:
- Uso de:
  - `Continuous Collision Detection`
  - `Interpolation`
  - Gravedad extra

## 2. Generación de agujeros bloqueando el camino

Problema:
- Algunos agujeros impedían llegar a la meta.

Solución:
- Implementación de verificación BFS mediante:
  - `EsPosibleGanar()`
Esto garantiza siempre un camino válido.

## 3. Muertes múltiples instantáneas

Problema:
- La pelota podía perder varias vidas seguidas.

Solución:
- Uso de:
  - `Coroutine`
  - Variable de seguridad `isDead`

# Mejoras futuras

Posibles ampliaciones:

- Minimapa
- Cámara dinámica
- Animaciones avanzadas
- Efectos visuales
- Nuevos tipos de trampas
- Comparación con DFS o Kruskal
- Generación visual paso a paso

# Recursos y referencias:

## Algoritmo de Prim

- https://weblog.jamisbuck.org/2011/1/10/maze-generation-prim-s-algorithm
- https://en.wikipedia.org/wiki/Maze_generation_algorithm
- https://en.wikipedia.org/wiki/Prim%27s_algorithm

## Unity

- https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Random.Range.html
- https://docs.unity3d.com/Manual/InstantiatingPrefabs.html

# Autor