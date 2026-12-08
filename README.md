# Montaro's Adventure

Videojuego de plataformas 2D con un nivel completo, desarrollado con **Unity 6** y **C#** como Trabajo de Fin de Grado del ciclo de Desarrollo de Aplicaciones Multiplataforma (DAM).

## Capturas

<table>
  <tr>
    <td><img src="capturas/menu.png" alt="Menú principal"></td>
    <td><img src="capturas/nivel.png" alt="Inicio del nivel"></td>
  </tr>
  <tr>
    <td><img src="capturas/combate.png" alt="Combate contra un slime"></td>
    <td><img src="capturas/entorno.png" alt="Pinchos, rocas y setas de rebote"></td>
  </tr>
</table>

## Descripción

El jugador controla a Montaro, un guerrero que debe llegar al final del nivel superando obstáculos, enemigos, pinchos y huecos en el suelo. El nivel se puede completar al 100 % recogiendo todas las gemas (25).

## Características

- Movimiento lateral y salto con físicas 2D (`Rigidbody2D`) y detección de suelo mediante `Raycast`.
- Combate con espada: la animación de ataque activa, mediante un evento de animación, una detección de área (`OverlapCircleAll`) que derrota a los enemigos.
- Sistema de vida con interfaz de corazones, daño, curación, efecto de parpadeo y secuencia de muerte.
- Enemigos (slimes) que detectan al jugador, lo persiguen y atacan según la distancia.
- Elementos del entorno: pinchos con retroceso, setas de rebote y zonas de muerte.
- Coleccionables: gemas flotantes con contador y efecto especial al llegar a 25, y corazones de curación.
- Menú principal, opciones de volumen, pausa y pantalla de victoria.
- Música, efectos de sonido y volumen que se conserva entre sesiones.

## Controles

| Tecla | Acción |
|---|---|
| A / D (o flechas) | Moverse a la izquierda / derecha |
| W | Saltar |
| K | Golpear con la espada |
| Esc o P | Pausa |

## Aspectos técnicos

- **Físicas 2D:** `Rigidbody2D`, `Raycast`, triggers y colisiones.
- **Animator y Animation Events:** parámetros y disparadores desde código; el daño del ataque y el sonido de la espada se lanzan desde eventos de animación.
- **Patrón Singleton y `DontDestroyOnLoad`:** `GameManager` y `MusicaFondo` (la música no se duplica al cambiar de escena).
- **Corrutinas:** parpadeo al recibir daño, secuencia de muerte y desaparición de enemigos.
- **Persistencia:** el volumen se guarda con `PlayerPrefs`, sin base de datos externa.
- **Cámara:** seguimiento suavizado con `Vector3.Lerp` en `LateUpdate`.
- **Interfaz:** Canvas, TextMeshPro y `Slider`; efecto de hojas al viento en el menú con movimiento sinusoidal.

## Estructura de los scripts

| Carpeta | Scripts | Qué hacen |
|---|---|---|
| `Scripts/` | `GameManager`, `MusicaFondo`, `ControladorVolumen` | Estado global (cambios de escena, reinicio), música de fondo y volumen |
| `Scripts/Menu/` | `MenuSystem`, `EfectoVientoMenu`, `SincronizarViento` | Menú principal (jugar, salir) y efecto de viento |
| `Scripts/Nivel/` | `MovimientoMontaro`, `MontaroAtaque`, `DeteccionAtaque`, `EntidadVida`, `SonidoEspada` | Jugador: movimiento, salto, ataque, vida y sonido de la espada |
| `Scripts/Nivel/` | `SlimeScript`, `SlimeContacto` | Comportamiento de los enemigos e interacción con el jugador |
| `Scripts/Nivel/` | `ColeccionableGema`, `ItemCorazon`, `MetaNivel` | Gemas, curación y final del nivel |
| `Scripts/Nivel/` | `PeligroPincho`, `SetaRebote`, `ZonaMuerte` | Peligros y elementos de impulso del entorno |
| `Scripts/Nivel/` | `GestionPausa`, `CameraScript`, `IDamageable` | Pausa, cámara e interfaz de daño |

## Contenido de este repositorio

Este repositorio contiene el **código fuente (scripts de C#)** y capturas del juego. No es un proyecto de Unity completo: los recursos gráficos y sonoros no se incluyen porque pertenecen a sus autores (ver Créditos).

Versión de Unity del proyecto original: **6000.3.11f1**.

## Créditos

**Gráficos**

- didigameboy, [Chibi Warrior Pack](https://didigameboy.itch.io/chibi-warrior-pack) (sprites del protagonista), itch.io.
- didigameboy, [Jambo Jungle - Free Sprites Asset Pack](https://didigameboy.itch.io/jambo-jungle-free-sprites-asset-pack) (tileset del nivel), itch.io.
- pixelsnorf, [Platformer Slimes](https://pixelsnorf.itch.io/platformer-slimes) (enemigos), itch.io.
- vnitti, [Taiga Asset Pack](https://vnitti.itch.io/taiga-asset-pack) (decoración del entorno), itch.io.
- Interfaz y logotipo: elaboración propia con Adobe Photoshop y apoyo de herramientas de IA generativa.

**Audio**

- Carlos Finch, *Montaro's Adventure - Main Theme* (composición original), [YouTube](https://www.youtube.com/watch?v=EjuewMvVl9g).
- Efectos de sonido: [Pixabay](https://pixabay.com/es/sound-effects/).

## Autor

Javier Martínez López · [GitHub](https://github.com/jmldam92)
