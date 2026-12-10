# 🍄 Vías de Micelio (Mycelium Tracks)

> *Un juego indie de sigilo acústico y atmósfera subterránea donde el silencio es tu única herramienta de supervivencia.*

![Estado del Proyecto](https://img.shields.io/badge/Estado-En%20Desarrollo%20(Prototipo%20Jugable)-brightgreen)
![Motor](https://img.shields.io/badge/Motor-Unity%203D%20(URP)-blue)
![Lenguaje](https://img.shields.io/badge/C%23-Scripts-purple)
![Target Hardware](https://img.shields.io/badge/Hardware%20Objetivo-Gama%20Media%20%2F%20AMD%20Vega%208-orange)

---

## 📖 Acerca del Juego

**Vías de Micelio** es un título de terror psicológico y sigilo en primera/tercera persona ambientado en las profundidades de una red de cavernas bioluminiscentes abandonadas. 

A bordo de una vieja dresina ferroviaria de bombeo manual, el jugador debe navegar por oscuros túneles infestados de hongos parasitarios y evitar despertar a **"El Ciego"**, una criatura subterránea altamente sensible a las vibraciones mecánicas y al sonido.

### 🎯 Mecánicas Principales (*Core Loop*)
* **Propulsión por Inercia:** Bombea la palanca de la dresina para ganar impulso y deja que la física te deslice en silencio a través de zonas de peligro.
* **Gestión de Ruido Dinámico:** Cada golpe de palanca, frenado brusco o fricción genera vibraciones acumulativas reflejadas en tiempo real en la interfaz.
* **Navegación sobre Rieles (Splines):** Sistema de desplazamiento fluido en curvas y cambios de vía estratégicos mediante agujas ferroviarias interactivas.
* **Zonas de Riesgo Ambiental:** Tramos de vías cubiertos por micelio crujiente que disparan el nivel de ruido al ser atravesados a alta velocidad.
* **IA Acústica:** Enemigos que reaccionan estrictamente a los umbrales de decibelios y proximidad mediante detección espacial 3D.

---

## 🎮 Controles (Prototipo Actual)

| Tecla | Acción | Impacto en Sigilo |
| :--- | :--- | :--- |
| **`Espacio`** | Bombear palanca (Impulso) | Genera un pico alto de ruido inmediato. |
| **`Shift Izquierdo`** | Aplicar freno mecánico | Disipa velocidad; genera fricción sonora leve. |
| **`A` / `Flecha Izq.`** | Preparar desvío a vía izquierda | Silencioso. |
| **`D` / `Flecha Der.`** | Preparar desvío a vía derecha | Silencioso. |

---

## 🛠️ Stack Tecnológico y Optimización

El proyecto está diseñado bajo estrictos estándares de rendimiento para funcionar de manera fluida (60 FPS) en equipos de gama media y gráficos integrados (como **AMD Radeon Vega 8**):

* **Motor:** Unity 3D (Universal Render Pipeline - URP).
* **Navegación:** Paquete oficial `Unity Splines` con proyección de coordenadas locales.
* **Iluminación y Atmósfera:** Iluminación ambiental oscura, niebla lineal de distancia (*Distance Fog*) para oclusión lejana, materiales con emisión HDR y post-procesamiento *Bloom* ligero.
* **Arte 3D:** Modelado *Low-Poly* optimizado en Blender con pivotes alineados a escala real ($1\text{ unidad} = 1\text{ metro}$).

---

## 📂 Estructura del Proyecto

La arquitectura de carpetas dentro de `Assets/_Project/` sigue una separación modular clara:

```text
Assets/
└── _Project/
    ├── Art/
    │   ├── Materials/       # Materiales URP y shaders bioluminiscentes (M_Micelio_Glow)
    │   └── Models/          # Modelos 3D importados en formato .fbx desde Blender
    ├── Audio/
    │   └── SFX/             # Efectos sonoros posicionales 3D y de fricción metálica
    ├── Prefabs/             # Objetos reutilizables (Vías, Enemigos, Zonas de riesgo)
    ├── Scenes/              # Escenas de prototipo y niveles subterráneos
    └── Scripts/
        └── Mechanics/
            ├── DresinaController.cs   # Físicas de impulso, inercia, ruido y UI
            ├── RielFollower.cs        # Enganche y desplazamiento sobre Splines
            ├── Bifurcacion.cs         # Sistema de agujas para cambio de vía
            ├── EnemigoCiego.cs        # IA de detección sonora y lógica de Game Over
            ├── ZonaMicelio.cs         # Modificador ambiental de ruido por fricción
            └── ZonaVictoria.cs        # Condición de escape y cierre de nivel
```

---

## 🗺️ Hoja de Ruta (Roadmap)

- [x] **Fase 1: Prototipo Jugable (*Core Loop*)**
  - [x] Físicas de dresina con impulso e inercia.
  - [x] Barra de ruido dinámica en UI.
  - [x] Sistema de navegación por curvas con Splines y cambio de vías.
  - [x] IA de enemigo ciego con detección por umbral de sonido y Game Over.
  - [x] Zonas de peligro de micelio y zona de victoria.
- [x] **Fase 2: Atmósfera Base (URP)**
  - [x] Iluminación subterránea, niebla lineal y materiales bioluminiscentes con Bloom.
- [ ] **Fase 3: Arte 3D y Entorno (En Progreso)**
  - [ ] Modelado *Low-Poly* de la dresina con palanca articulada en Blender.
  - [ ] Kits modulares de túneles de cueva, durmientes y rieles.
  - [ ] Modelos de flora fúngica y diseño de la criatura.
- [ ] **Fase 4: Interfaz (UI/UX) y Menús**
  - [ ] Menú principal, pantalla de Game Over y pantalla de Victoria.
  - [ ] Indicadores diegéticos en la vagoneta.
- [ ] **Fase 5: Pulido Sonoro (Audio Pass)**
  - [ ] Integración completa de audio 3D posicional, eco de caverna y SFX dinámicos.

---

## 🚀 Instalación y Ejecución Local

1. Clona este repositorio:
   ```bash
   git clone https://github.com/tu-usuario/MyceliumTracks.git
   ```
2. Abre **Unity Hub** y selecciona **Add project from disk**, apuntando a la carpeta clonada.
3. Asegúrate de contar con el paquete **Splines** y **Input System** instalados desde el *Package Manager*.
4. Abre la escena principal ubicada en `Assets/_Project/Scenes/` y presiona **Play**.

---

## 📄 Licencia

Este proyecto se encuentra en desarrollo activo. Todos los derechos reservados sobre el código y diseño conceptual de **Vías de Micelio**.