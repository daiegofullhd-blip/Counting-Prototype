# Pachinko Gravity Drop — Design Document

## Concepto

Juego de pachinko 3D con cámara frontal ortográfica. El jugador desplaza un lanzador horizontal en la parte superior y deja caer 20 bolas doradas. Las bolas rebotan en una matriz de clavijas y terminan en uno de cinco receptáculos con distintas puntuaciones.

## Objetivo y ciclo de juego

1. Mover el lanzador con `A/D` o las flechas izquierda/derecha.
2. Pulsar `Espacio` para soltar una bola.
3. La gravedad y las colisiones conducen la bola por las clavijas.
4. Un receptáculo registra la bola una sola vez y suma su valor.
5. Tras resolver las 20 bolas aparece `Game Complete` con el resultado final.
6. `R` o el botón `Restart` reinician todos los contadores y permiten otra partida.

## Reglas

- Bolas disponibles por partida: 20.
- Valores de izquierda a derecha: 10, 25, 50, 25 y 10 puntos.
- Una bola puntuada no puede volver a contarse.
- Una bola que abandone el tablero o exceda su tiempo máximo se resuelve como perdida, sin puntos, para evitar partidas bloqueadas.
- El final sólo se activa cuando las 20 bolas fueron lanzadas y las 20 quedaron resueltas.

## Controles

| Acción | Entrada |
|---|---|
| Mover lanzador | `A/D` o `←/→` |
| Soltar bola | `Espacio` |
| Reiniciar | `R` o botón `Restart` |

## Interfaz

- Título: `PACHINKO GRAVITY DROP`.
- HUD permanente: `Count`, `Score` y `Balls Left`.
- Instrucciones de teclado visibles.
- Panel final con `Game Complete`, puntuación, bolas contadas y botón `Restart`.
- `Canvas Scaler` configurado para 1920×1080 y anclajes adaptables.

## Dirección visual

- Tablero azul marino/carbón.
- Bolas y acentos dorados.
- Clavijas blancas para máxima legibilidad.
- Receptáculos diferenciados por color; el centro de 50 puntos recibe el mayor contraste.
- Cámara ortográfica frontal para lectura clara del recorrido físico.

## Arquitectura

- `PachinkoGameManager`: estado, puntuación, resolución de bolas, HUD, fin y reinicio.
- `PachinkoLauncher`: movimiento, límites, entrada y creación de bolas.
- `PachinkoBall`: identidad de resolución única y recuperación de bolas perdidas.
- `PachinkoPocket`: sensor trigger con valor configurable.
- Prefab de bola con `Rigidbody`, `SphereCollider` y restricción del eje Z.

## Verificación prevista

- Compilación sin errores.
- Prueba de cada receptáculo: 10 + 25 + 50 + 25 + 10 = 120.
- Prueba de doble contacto: una bola sólo incrementa una vez.
- Prueba de 20 bolas: el final aparece únicamente tras resolverlas todas.
- Prueba de reinicio: puntuación, conteo y bolas restantes vuelven a 0/0/20.
- Ejecución en Play Mode y build Windows independiente.
