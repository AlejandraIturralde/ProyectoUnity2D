<div align="center">

# 🧟 La Aventura del Zombi

### Videojuego de plataformas en Unity 6

Ayuda a un zombi a volver a casa. Salta entre plataformas, recoge monedas y gemas y encuentra la llave que abre la puerta de salida.

**`Unity 6` · `C#` · `Plataformas 2D` · `Guardado JSON`**

[Presentación](#presentación) · [Galería](#galería) · [Ejecución](#ejecución) · [Conceptos aplicados](#conceptos-aplicados) · [Equipo](#equipo-de-trabajo)

</div>

---

## Presentación

Proyecto en equipo de **Lenguajes de Programación (2026)**. El juego conecta dos niveles mediante un gestor común que conserva las vidas, el puntaje, el tiempo y los objetos recogidos.

| Escena | Qué sucede |
|---|---|
| `MenuPrincipal` | Iniciar, continuar una partida guardada, consultar los créditos o salir. |
| `Escena1` | Recorrer las plataformas del bosque, esquivar robots y llegar a la bandera para continuar. |
| `Escena2` | Atravesar el campo y la nieve, sortear enemigos y recoger la llave que abre la puerta de salida. |
| `EscenaFinal` | Consultar el puntaje, el tiempo, las vidas restantes y los objetos recogidos. |

## Galería

<div align="center">

### Menú principal

<a href="screenshots/menu-principal.png">
  <img src="screenshots/menu-principal.png" alt="Menú de La Aventura del Zombi con las opciones Jugar, Continuar, Créditos y Salir" width="850">
</a>

*Pulsa cualquier captura para verla en tamaño completo.*

</div>

### Del bosque al campo

| Primer nivel | Tramo de campo |
|:---:|:---:|
| [<img src="screenshots/nivel-bosque.png" alt="Zombi saltando junto a una gema en el nivel del bosque" width="420">](screenshots/nivel-bosque.png) | [<img src="screenshots/nivel-campo.png" alt="Tramo con plataformas, monedas y obstáculos sobre el agua" width="420">](screenshots/nivel-campo.png) |
| Plataformas, robots y objetos recolectables de camino a la bandera. | Monedas, espinas y plataformas en la segunda escena. |

### Nieve y pausa

| Tramo nevado | Menú de pausa |
|:---:|:---:|
| [<img src="screenshots/nivel-nieve.png" alt="Escenario nevado con monedas, plataformas y bandera de control" width="420">](screenshots/nivel-nieve.png) | [<img src="screenshots/menu-pausa.png" alt="Menú con opciones para continuar, reiniciar o volver al inicio" width="420">](screenshots/menu-pausa.png) |
| El recorrido continúa por la nieve hasta la llave y la puerta de salida. | Permite continuar, reiniciar o volver al menú. |

### Resultados de la partida

| Llegada a casa | Game Over |
|:---:|:---:|
| [<img src="screenshots/resumen-final.png" alt="Resumen final con puntaje, tiempo, vidas y objetos recogidos" width="420">](screenshots/resumen-final.png) | [<img src="screenshots/game-over.png" alt="Pantalla Game Over con puntaje final y opciones para reintentar o volver al menú" width="420">](screenshots/game-over.png) |
| El resumen desglosa el progreso de la partida. | Al perder, puedes reintentar o regresar al menú principal. |

## Ejecución

1. Clona el repositorio.

   ```bash
   git clone https://github.com/AlejandraIturralde/ProyectoUnity2D.git
   cd ProyectoUnity2D
   ```

2. En Unity Hub, agrega la carpeta que contiene `Assets/`, `Packages/` y `ProjectSettings/`.
3. Usa la versión del editor indicada en `ProjectSettings/ProjectVersion.txt` y espera a que Unity importe los recursos.
4. Abre la escena `MenuPrincipal`, pulsa **Play** y selecciona **Jugar**.

| Control | Acción |
|---|---|
| **← / →** o **A / D** | Moverse. |
| **Espacio** | Saltar. |
| **Esc** | Abrir o cerrar el menú de pausa durante la partida. |

## Conceptos aplicados

| Concepto | Aplicación en el juego |
|---|---|
| **Encapsulamiento** | Campos privados serializados y propiedades para controlar el acceso a los datos. |
| **Herencia y polimorfismo** | Clases base de enemigos con comportamientos de patrulla y disparo. |
| **Interfaces** | `IRecolectable` define un contrato común para los objetos que recoge el jugador. |
| **Enumeraciones y estados** | `EstadoEnemigo` representa los estados que gobiernan el comportamiento de los enemigos. |
| **Eventos y delegados** | `GameManager` notifica cambios de la partida al HUD. |
| **Corrutinas** | Controlan secuencias como las ráfagas de disparos y el parpadeo tras recibir daño. |
| **Colecciones y LINQ** | `DatosPartida` almacena el inventario en una lista y permite consultar sus elementos. |
| **Persistencia y excepciones** | `SistemaGuardado` conserva el progreso en JSON y maneja fallos de lectura. |

## Organización del proyecto

| Ruta | Contenido |
|---|---|
| `Assets/NivelAlejandra/Scenes/Escena1.unity` | Primer nivel. |
| `Assets/Scripts/Escena 1/` | Robots, plataformas móviles, objetos de vida y cambio de escena. |
| `Assets/Scripts/Marcos/` | Enemigos, proyectiles, llave y puerta del segundo nivel. |
| `Assets/Scripts/Comun/` | Gestor de partida, HUD, movimiento, cámara, colisiones, inventario y guardado. |
| `screenshots/` | Capturas de la galería. |

## Equipo de trabajo

| Integrante | Aporte |
|---|---|
| [Alejandra Iturralde](https://github.com/AlejandraIturralde) | Primer nivel, gestor de partida con eventos, interfaz común de recolección y HUD. |
| [Marcos López](https://github.com/Marcuscode-pro) | Segundo nivel, inventario con colecciones y LINQ, y guardado JSON con manejo de excepciones. |
| **Trabajo conjunto** | Menú principal, escena final, integración y pruebas. |

## Aprendizajes

- **Integración de niveles.** Compartir el gestor de partida permitió conservar los datos del jugador al cambiar de escena.
- **Interfaz y lógica.** Los eventos permiten actualizar el HUD cuando cambian el puntaje o las vidas.
- **Validación pendiente.** Comprobar el recorrido completo desde el menú hasta la llegada a casa y verificar que el puntaje y las vidas se conservan entre niveles.

## Créditos de recursos

- **Gráficos.** Kenney, *Pixel Platformer* y *Platformer Characters*.
- **Sonidos.** Pixabay (edr y freesound_community), QuickSounds.com y efectos de *Super Mario* (Nintendo), utilizados en el proyecto académico.

## Registro de cambios

| Fecha | Cambio |
|---|---|
| 2026-12-11 | Creación del repositorio y carga de la base del proyecto. |
| 2026-12-12 | Incorporación del segundo nivel, el menú principal, la escena final, el gestor de partida, el HUD y el guardado JSON. |
| 2026-12-13 | Integración del primer nivel y conexión del recorrido desde el menú hasta la pantalla de resultados. |

### Componentes compartidos entre los niveles

- **Estado de la partida.** Los dos niveles usan el mismo `GameManager` para administrar las vidas, el puntaje, el tiempo y el inventario.
- **Movimiento y cámara.** Ambos niveles usan `PlayerMovement` y `CamaraSeguimiento`, con ajustes de movimiento y seguimiento propios de cada escena.
- **Daño y caídas.** Los dos niveles usan `PlayerCollision` para gestionar el daño, el parpadeo y las caídas. La segunda escena conserva sus banderas de control y la reaparición.
- **Recolección.** Los objetos de ambos niveles utilizan la interfaz `IRecolectable`.
- **Transición entre niveles.** Al llegar a la bandera de la primera escena, `CambioEscena` guarda el progreso y carga `Escena2`.

<div align="center">

**La Aventura del Zombi · Portafolio académico**

[Ver portafolio](https://alejandraiturralde.github.io/)

</div>
