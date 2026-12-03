# Operación 8: Villa devs(ODS 8)

Videojuego educativo y arcade desarrollado en **Unity 2022** con estética actual y arte estilo moderno, inspirado en el **Objetivo de Desarrollo Sostenible 8 (Trabajo Decente y Crecimiento Económico)**.

En esta historia encarnas a un joven recién egresado que acaba de terminar su carrera universitaria y se enfrenta por primera vez al mundo laboral, teniendo que identificar oportunidades dignas, evitar abusos contractuales y defender sus derechos en su primera entrevista y negociación salarial.

---

## 🎯 Propósito del Proyecto (ODS 8)

El juego busca concientizar de forma interactiva a jóvenes recién graduados sobre la importancia de reconocer condiciones laborales justas desde su primer contacto con el mercado de trabajo:

* **Identificación de empleo digno:** Aprender a revisar contratos, horarios, salarios y prestaciones antes de aceptar una vacante.
* **Prevención de abusos laborales:** Detectar ofertas engañosas o condiciones precarias ocultas en las "letras chiquitas".
* **Habilidades de negociación:** Tomar decisiones asertivas frente a un empleador para acordar condiciones justas y profesionales.

---

## 🎮 Minijuegos Incluidos

### 1. Filtro de Ofertas (`Minigame`)
Ponte frente a tu monitor retro para revisar solicitudes de empleo a contrarreloj antes de que expire el tiempo o caigas en bancarrota:
* **Ofertas Legítimas (Clase S y Clase A):** Vacantes con salarios y prestaciones justas que suman puntos y activan rachas frenéticas (acelerando dinámicamente el ritmo de la música).
* **Ofertas Trampa (Clase C):** Contratos abusivos escondidos en las letras chiquitas que restan puntos y reinician tu racha si los aceptas.
* **Ventanas Emergentes (Pop-ups):** Anuncios invasivos aparecen en pantalla en momentos críticos; ciérralos rápidamente para no perder visibilidad ni segundos clave.

### 2. Negociación Laboral (`juego 2`)
Una vez superado el filtro inicial, entras a la fase de negociación directa para asegurar tu puesto:
* **Toma de decisiones (3 opciones):** Ante cada planteamiento o propuesta del empleador, dispones de **3 respuestas posibles**.
* **Sistema de puntuación:** Elegir la respuesta asertiva y justa suma puntos hacia tu meta de contratación; elegir opciones pasivas, agresivas o desinformadas te resta puntos.

---

## 🕹️ Flujo del Juego y Controles

La campaña cuenta con guardado automático de progreso mediante `PlayerPrefs`:

1. **Menú Principal (`MainMenu`):** Inicio de partida, control de volumen global, botón de salida y un **Selector de Niveles** bloqueado que se habilita permanentemente al completar el juego por primera vez.
2. **Cinemática Introductoria (`IntroCutscene`):** Presentación en diapositivas automáticas (con opción *Skip*) sobre tu graduación y entrada al mercado laboral.
3. **Nivel 1 — Filtro de Ofertas (`Minigame`):** Clasificación rápida de vacantes contra reloj.
4. **Nivel 2 — Negociación (`juego 2`):** Ronda de decisiones de 3 opciones para cerrar tu contrato.
5. **Créditos (`Credits`):** Cierre del juego que desbloquea el acceso libre a ambos niveles desde el menú principal.

### Controles
* **Mouse (Clic Izquierdo):** Seleccionar solicitudes, cerrar ventanas emergentes (`X`), elegir opciones de negociación y navegar por los menús.

---

## 🛠️ Tecnologías y Arquitectura

* **Motor:** Unity 2022 (`2D / UI`)
* **Lenguaje:** C#
* **Interfaz:** `TextMeshPro` y `Grid Layout Group` para layouts dinámicos.
* **Audio Dinámico:** Sistema de `AudioSource` dual (`RetroAudioManager`) con variación de *pitch* en tiempo real según la racha o estado de peligro.
* **Persistencia:** `PlayerPrefs` para el volumen maestro (`MasterVolume`) y el desbloqueo del selector de niveles (`JuegoCompletado`).

---

## 🚀 Cómo Ejecutarlo

### lo que que se encuentra aquí es el código fuente
para ejecutar el programa lo puede descargar desde el link que esta en la encuesta, ahí se encuentra el punto exe y todo lo necesario para ejecutarlo



---

## 👤 Autores
**Diana Paola Nieto Arjona**
**Roberto Gabriel May Barrera**
**Camila Robles Toledo**
**Jose del Carmen Villarino Caamal**
Universidad Autónoma del Carmen (UNACAR)
