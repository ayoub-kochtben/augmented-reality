# 🪐 Aqua Space AR — Solar System in Augmented Reality

An educational **Augmented Reality** app built with **Unity 6** and **Vuforia Engine**.
Point your camera at a planet card and a rotating **3D model** of that planet appears on top of it, together with an interactive information panel (description, diameter, temperature, rotation period, main moon) and a narrated audio clip.

## 🎬 3D Demo

[![Aqua Space AR demo](docs/demo-preview.gif)](docs/demo.mp4)

▶️ **[Watch the full demo video (2 min)](docs/demo.mp4)**

<p align="center">
  <img src="docs/thumb.jpg" alt="Planet information panel for Earth" width="720">
</p>

## ✨ Features

- **Image Target recognition** — 8 planet cards (Mercury → Neptune) detected with Vuforia.
- **3D planet models** spawned on the detected card, **auto‑rotating** on their axis.
- **Planet name overlay** shown at the top of the screen while a card is tracked.
- **Toggleable detail panel** — one button shows/hides the description, diameter, surface temperature, rotation period, main moon and a 2D picture of the planet.
- **Per‑planet audio** — the narration for the current planet plays when the panel opens and stops when it closes.
- **Smart reset** — switching to another card hides the panel and stops the previous sound automatically.

## 🛠️ Tech Stack

| Component | Version |
|-----------|---------|
| Unity Editor | `6000.0.38f1` (Unity 6) |
| Vuforia Engine | `11.4.4` |
| Language | C# |
| UI | Unity UI (uGUI) |
| Target platforms | Android / iOS (webcam in the Editor) |

## 🧠 How It Works

```
ARCamera (Vuforia)
   └── ImageTarget × 8  ──(on found / lost)──►  KangAtur  (AturDeskripsiPlanet.cs)
          └── Planet prefab                       ├── SetMarkerOn / SetMarkerOff (index)
               ├── Planet.cs  (data)              ├── SetPlanet(gameObject)
               └── Rotate.cs  (spin)              └── updates Canvas UI + AudioSource
```

| Script | Role |
|--------|------|
| [`AturDeskripsiPlanet.cs`](Assets/Scripts/AturDeskripsiPlanet.cs) | Central manager: tracks visible markers and the current planet, fills the UI texts/image and toggles the panel + sound (`TombolTutup()` button handler). |
| [`Planet.cs`](Assets/Scripts/Planet.cs) | Data component on each planet prefab: name, description, diameter, temperature, rotation, moons, 2D sprite and audio clip. |
| [`Rotate.cs`](Assets/Scripts/Rotate.cs) | Continuously rotates a model around a configurable axis and speed; can be paused or changed at runtime. |

Vuforia target databases live in `Assets/StreamingAssets/Vuforia/` (`AquaSpaceDB`, `Planetaqua`).

## 📁 Project Structure

```
Assets/
├── 3D Planets/                  # 3D planet models & materials
├── Aqua (2)/                    # Planet card images (Image Targets)
├── planets/                     # 2D planet pictures for the UI panel
├── sons/                        # Planet narration audio clips
├── Scripts/                     # C# scripts
├── UI/, Fonts/                  # UI sprites and fonts
├── StreamingAssets/Vuforia/     # Vuforia target databases
└── unity-realityaugmenté.unity  # Main AR scene
docs/                            # Demo video, GIF and screenshot
```

## 🚀 Getting Started

1. **Clone** the repository
   ```bash
   git clone https://github.com/ayoub-kochtben/augmented-reality.git
   ```
2. **Add Vuforia Engine** — the package archive is not versioned (too large).
   Download `com.ptc.vuforia.engine-11.4.4.tgz` from the [Vuforia Developer Portal](https://developer.vuforia.com/downloads/sdk) and place it in the `Packages/` folder.
3. Open the project in **Unity Hub** with Unity **6000.0.38f1**.
4. Set your **Vuforia license key**: `Window ▸ Vuforia Configuration ▸ App License Key`.
5. Open the scene `Assets/unity-realityaugmenté.unity` and press **Play** (uses your webcam), or build for Android/iOS from `File ▸ Build Profiles`.
6. Print or display the planet cards from `Assets/Aqua (2)/` and point the camera at them.

## 🎯 Learning Objectives

- Fundamentals of marker‑based AR with Vuforia **Image Targets**.
- Building an interactive 3D mobile experience in Unity.
- C# scripting for GameObject manipulation, UI management and audio.

## 🙏 Credits

- [Vuforia Engine](https://developer.vuforia.com/) by PTC — AR tracking and sample resources.
- *JazzCreate Bubble* font by JazzCreates.
- Planet audio narrations belong to their respective owners and are used for educational purposes only.
