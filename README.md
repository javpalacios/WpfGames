# WPF Frog Game Collection

![Captura de pantalla](screenshoot.png)

Este repositorio contiene dos proyectos WPF que muestran distintas formas de animar y programar un juego simple tipo "Frogger" en WPF / C#:

---

## Proyectos

### 1. WpfFrogAnimations
- Animaciones simples en WPF usando **Storyboard**, `DoubleAnimation` y Transformaciones.
- Los coches se mueven automáticamente con animaciones basadas en el tamaño de la ventana.
- La rana se mueve al hacer clic en los botones de flecha.
- No es un juego, no puede controlarse el momento en el que hay colisiones.

### 2. WpfFrogGame
- Implementa un enfoque más realista de juego usando un **game loop** (`DispatcherTimer`) para mover los coches y detectar colisiones.
- No utiliza transformaciones, los coches cambian realmente su posición en cada frame.
- Permite controlar la rana con el teclado y detectar colisiones en tiempo real.

---

## Controles del juego
- Mover la rana: **flecha izquierda / flecha derecha**
- El objetivo: cruzar la carretera sin chocar con los coches.

---

## Créditos de iconos

Los iconos utilizados en los proyectos provienen de repositorios de iconos gratuitos:

- **Coches**: Vectors and icons by [Zest](https://github.com/32pixelsCo/zest-icons/blob/master/packages/zest-free/LICENSE.md?ref=svgrepo.com), MIT License via [SVG Repo](https://www.svgrepo.com/)  
  _Copyright © 2019-2021 32pixels, LLC_

- **Rana**: Vectors and icons by [Icons8](https://github.com/icons8/windows-10-icons?ref=svgrepo.com), MIT License via [SVG Repo](https://www.svgrepo.com/)

---

## Licencia del proyecto

Este proyecto está licenciado bajo **MIT License**.  

