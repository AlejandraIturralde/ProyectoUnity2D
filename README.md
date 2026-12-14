# La Aventura del Zombi

Videojuego 2D de plataformas hecho en Unity 6 con C# para **Lenguajes de Programación (2026)**.

**Hilo conductor:** un zombi quiere volver a casa. En la Escena 1 recoge todas las monedas para abrir el camino. En la Escena 2 consigue la llave que abre la puerta de salida, esquivando enemigos que patrullan y que disparan.

## Flujo del juego

`MenuPrincipal` → `Escena1` (Alejandra) → `Escena2` (Marcos: campo + nieve) → `EscenaFinal` → `MenuPrincipal`

| Escena | Contenido |
|---|---|
| MenuPrincipal | Jugar, Continuar (carga la partida guardada), Créditos y Salir |
| Escena1 | Nivel de Alejandra: recoger 10 objetos y llegar a la bandera, con robots resistentes y dos plataformas de nubes moviles. Archivo: `Assets/NivelAlejandra/Scenes/Escena1.unity` |
| Escena2, parte campo | 3 pantallas con cámara que sigue al jugador (los tubos solo en la primera): monedas que dan puntos, espinas y bandera de control |
| Escena2, parte nieve | Sigue sin cortes después del campo, decorada al estilo del campo (montículos, plataformas con tallo, islas de nieve flotantes, nubes, cajas con bloque "!", muchas monedas en el aire, pinos, muñecos de nieve, rocas y pájaros): enemigos que patrullan y disparan (se pueden pisar), bandera de control, llave y puerta que lleva a la EscenaFinal |
| EscenaFinal | Resumen: puntaje, tiempo, vidas y objetos recogidos; volver al menú |

**Controles:** flechas o A/D para moverse, Espacio para saltar y Esc para salir.

## Distribución del trabajo (grupo de 2)

| Rol | Integrante | Responsabilidades |
|---|---|---|
| Estudiante A | Alejandra Iturralde | Escena 1 + GameManager con eventos (5) + interfaz común (3) + HUD |
| Estudiante B | Marcos López | Escena 2 + colecciones y LINQ (7) + guardado JSON con excepciones (8) |
| Todos | Ambos | Menú principal, escena final, integración y pruebas |

## Dónde está cada concepto

| # | Concepto | Archivos |
|---|---|---|
| 1 | Encapsulamiento y propiedades | `Scripts/Marcos/*` (campos `[SerializeField] private` y propiedades validadas) |
| 2 | Herencia y polimorfismo | `Enemigo` (abstracta) → `EnemigoPatrulla`, `EnemigoTirador` |
| 3 | Interfaces | `IRecolectable`, implementada por `Collectible` (Escena 1) y `Llave` (Escena 2) |
| 4 | Enum y máquina de estados | `EstadoEnemigo` y el `switch` de `Enemigo.Update()` |
| 5 | Eventos y delegados | `GameManager` (`OnPuntajeCambiado`, `OnVidasCambiadas`, `OnGameOver`) y `HUD` (se suscribe en `OnEnable` y se desuscribe en `OnDisable`) |
| 6 | Corrutinas | `EnemigoTirador.RafagaDeDisparos()`, `EnemigoPatrulla.Aplastarse()` y `PlayerCollision.Parpadear()` |
| 7 | Colecciones y LINQ | `DatosPartida` (`List<ObjetoInventario>` con `FirstOrDefault`, `Any`, `Where`, `Sum` y `OrderByDescending`) |
| 8 | Persistencia y excepciones | `SistemaGuardado` (JSON con `JsonUtility` y `File`, y `try/catch` para archivo inexistente o dañado) |

## Estructura de scripts

```
Assets/Scripts/Comun/    GameManager, HUD, IRecolectable, MenuPrincipal, ResumenFinal, CamaraSeguimiento, BanderaControl,
                         DatosPartida, ObjetoInventario, SistemaGuardado, PlayerMovement, PlayerCollision
Assets/Scripts/Marcos/   Enemigo, EnemigoPatrulla, EnemigoTirador, EstadoEnemigo, Proyectil, Llave, Puerta
Assets/Scripts/          Collectible, Moneda, Trampa (Escena 1)
```

## Créditos de recursos

- Gráficos: Kenney, Pixel Platformer y Platformer Characters (kenney.nl).
- Sonidos: Pixabay (edr, freesound_community), QuickSounds.com y efectos de Super Mario (Nintendo), con uso educativo.

## Registro de cambios

- 2026-12-11: se crea el repositorio y se sube la base del proyecto.
- 2026-12-12: se agregan la Escena 2, el menú, la escena final, el GameManager persistente, el HUD y el guardado.

## Integracion de niveles (2026-12-13)

- La escena y los recursos de Alejandra estan en `Assets/NivelAlejandra/`. Sus scripts estan en `Assets/Scripts/Escena 1/`, conservando el espacio de nombres `AlejandraNivel1` para evitar conflictos. Los componentes generales y las interfaces estan en `Assets/Scripts/Comun/`.
- Ambos niveles usan el unico `Scripts/Comun/GameManager.cs` para vidas, puntaje, tiempo, inventario y guardado.
- Los objetos de Alejandra implementan la interfaz comun `IRecolectable`, tambien utilizada por las monedas y la llave del nivel de Marcos.
- La salida de Escena1 guarda la partida con destino Escena2. El menu ahora comienza en Escena1.
- Se conserva la escena Escena2 original. El proyecto de origen Lenguajes se conserva por separado.
- Prueba completa pendiente en Unity: MenuPrincipal > Jugar > Escena1 > recoger 10 objetos > bandera > Escena2 > llave y puerta > EscenaFinal; comprobar que se mantienen puntaje y vidas.


## Limpieza de scripts

- Escena 1 usa nueve scripts propios en `Assets/Scripts/Escena 1/`.
- El HUD y la recoleccion usan `HUD.cs` y `Collectible.cs` de `Assets/Scripts/Comun/`.
- `VidaJuego` concentra el dano, las colisiones peligrosas y las caidas; las vidas se guardan en el GameManager comun.
- La bandera usa `CambioEscena.cs` para guardar y cargar `Escena2` por nombre. En esta version sencilla no exige diez monedas.
- Se retiraron HUDJuego y Collectible antiguos de Escena 1, los componentes separados LimiteCaida y PlayerCollision de ese jugador y los scripts generales Moneda y Trampa que no tenian referencias.
- Se conserva la clase base EnemigoAventura y sus dos subclases para herencia y polimorfismo.

## Componentes comunes unificados

- Ambos jugadores usan `Scripts/Comun/PlayerMovement.cs`; cada escena conserva sus valores de velocidad y salto y su parametro de animacion.
- Ambas camaras usan `Scripts/Comun/CamaraSeguimiento.cs`; los limites y la anticipacion se configuran por escena.
- Ambos jugadores usan `Scripts/Comun/PlayerCollision.cs` para dano, parpadeo y caidas. En Escena1 los robots siguen siendo resistentes y no hay reaparicion automatica tras un golpe; Escena2 conserva sus banderas de control y reaparicion.
- Las versiones anteriores PlayerController, SeguimientoCamara y VidaJuego de Escena1 se retiraron despues de migrar las referencias.
- La carpeta Escena 1 contiene ahora CambioEscena, EnemigoAventura, ObjetoVida, PlataformaMovil, RobotPatrulla y RobotVolador.
