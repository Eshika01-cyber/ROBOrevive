<div align="center">

# 🤖 ROBOrevive

### AR- and Voice-Assisted Assembly of a 6-DOF Robotic Arm Using CAD-Based Component Recognition and Intelligent Guidance

Mixed-reality assembly guide for Meta Quest 3 that recognises real 3D-printed robot parts with Vuforia Model Targets and walks the user through building a 6-DOF robotic arm, step by step, hands-free with voice commands.

![Unity](https://img.shields.io/badge/Unity-6.5-black?logo=unity)
![Vuforia](https://img.shields.io/badge/Vuforia_Engine-11.4.4-green)
![Meta Quest 3](https://img.shields.io/badge/Meta_Quest-3-blue?logo=meta)
![URP](https://img.shields.io/badge/Render_Pipeline-URP-lightgrey)
![License](https://img.shields.io/badge/license-MIT-yellow)

<!-- TODO: replace with a 10–20 s GIF of the headset view (keep under ~10 MB) -->
![Demo](docs/images/demo.gif)

▶️ **[Watch the full demo on YouTube](https://youtu.be/TODO)**

</div>

---

## 📌 Overview

Assembling a robotic arm from loose 3D-printed parts usually means switching between a paper manual, a CAD viewer and the parts on the table. **ROBOrevive** puts the instructions directly on top of the real parts:

1. The Quest 3 camera view is analysed by **Vuforia Engine**, which recognises each physical part from its CAD model (Model Targets).
2. The app shows the **next part to pick up**, highlights it, and overlays a virtual model showing where and how it fits.
3. The user moves through the steps **by voice** ("next step", "go back", "repeat", "restart") so both hands stay free for assembly.

## ✨ Features

- **CAD-based part recognition** — 11 arm components tracked via Vuforia Model Targets trained from the CAD files
- **Step-by-step guided assembly** with virtual overlays and a glow highlight on the current part
- **Voice control** via Meta Voice SDK (Wit.ai) — 4 trained intents
- **Runs on Meta Quest 3** (OpenXR + XR Interaction Toolkit, XR Hands)

## 🎥 Demo

| Part recognition | Guided assembly | Voice commands |
|---|---|---|
| ![](docs/images/recognition.gif) | ![](docs/images/assembly.gif) | ![](docs/images/voice.gif) |

Demo video link:-https://horizon.meta.com/shares/HVGcAQVK2kRUFLNsraeFQctKFv2QXy/?hwsh=FLYo0MZcQC&utm_source=whatsapp&utm_medium=SHARE&utm_parent=SHARING&utm_cohort=ORGANIC_UNKNOWNf

## 🦾 The Robotic Arm

The arm consists of 11 3D-printed components, assembled in this order:

| Step | Part | Unity model |
|---|---|---|
| 1 | Base link | `BaseLink_VirtualModel` |
| 2 | Upper base link | `base_link_upper_VirtualModel` |
| 3 | Arm link 1 | `ArmLink1_VirtualModel` |
| 4 | Arm link 2 | `arm_link_2_VirtualModel` |
| 5 | Arm link 3 | `arm_link_3_VirtualModel` |
| 6 | Gripper base | `gripper_baseVirtualModel` |
| 7 | Gripper link | `gripper_linkVirtualModel` |
| 8 | Gripper gears (L / R) | `gripper_gear_left/rightVirtualModel` |
| 9 | Gripper fingers (L / R) | `gripper_part_left/rightVirtualModel` |

<!-- TODO: correct the order to match your real assembly sequence -->

- 3D-printed parts: see [`hardware/`](hardware/) (STL / STEP files)
- Electronics & wiring: see [`hardware/circuit/`](hardware/circuit/) <!-- TODO: microcontroller, servos, power supply -->

## 🧠 How It Works

```mermaid
flowchart LR
    A[Quest 3 camera] --> B[Vuforia Model Target<br/>recognises physical part]
    B --> C[PartTargetEventHandler]
    C --> D[StageManager<br/>tracks current assembly step]
    D --> E[Virtual overlay +<br/>CurrentPartGlow highlight]
    F[User voice] --> G[Meta Voice SDK / Wit.ai]
    G --> H[VoiceCommandHandler]
    H --> I[TutorialManager<br/>next / previous / repeat / restart]
    I --> D
```

| Script | Folder | Responsibility |
|---|---|---|
| `ModelTargetEventHandler.cs` | `Scripts/AR` | Handles Vuforia tracking found / lost events |
| `PartTargetEventHandler.cs` | `Scripts/AR` | Per-part recognition logic |
| `CurrentPartGlow.cs` | `Scripts/AR` | Highlights the part the user should pick up |
| `StageManager.cs` | `Scripts` | Controls assembly stages |
| `TutorialManager.cs` | `Scripts/Core` | Step navigation and instructions |
| `VoiceCommandHandler.cs` | `Scripts/Voice` | Maps Wit.ai intents to tutorial actions |

<!-- TODO: check these descriptions against your code -->

### Voice commands

| Intent | Example phrase | Action |
|---|---|---|
| `next_step` | "Next step" | Advance to the next part |
| `previous_step` | "Go back" | Return to the previous step |
| `repeat_step` | "Repeat that" | Replay the current instruction |
| `restart_tutorial` | "Start over" | Restart the assembly |

### Training the Model Targets

<!-- TODO: describe how you exported the CAD files, used the Vuforia Model Target Generator, chose guide views, and imported the database into Unity. Add screenshots to docs/images/. -->

## 🛠 Tech Stack

| Component | Version |
|---|---|
| Unity | 6.5 (URP 17.5.0) |
| Vuforia Engine | 11.4.4 |
| Meta Voice SDK (Wit.ai) | 85.0.1 |
| XR Interaction Toolkit | 3.5.1 |
| OpenXR | 1.17.1 |
| XR Hands | 1.8.1 |
| Input System | 1.19.0 |
| Target device | Meta Quest 3 |

## 📁 Repository Structure

```
ROBOrevive/
├── Assets/
│   ├── *_VirtualModel.fbx   # FBX virtual models of each arm part
│   ├── *.unity              # Test scenes (see Scenes below)
│   ├── Models/
│   ├── Prefabs/
│   ├── Resources/           # Vuforia & Meta XR configuration
│   ├── Scenes/
│   │   ├── Mainscene.unity             # Final AR assembly scene
│   │   └── assemblyscene_backup.unity  # Test scene
│   ├── Scripts/
│   │   ├── AR/              # Vuforia target handling & highlighting
│   │   ├── Core/            # Tutorial flow
│   │   ├── Voice/           # Voice command handling
│   │   └── UI/ Input/ Audio/ Animation/ Data/
│   └── StreamingAssets/     # Vuforia Model Target database
├── Packages/                # Unity package manifest
├── ProjectSettings/
├── docs/                    # Images, GIFs, paper
└── hardware/                # 3D-print files and circuit
```

## 🎬 Scenes

`Mainscene` is the final, complete experience. The other scenes are kept on purpose: each one isolates part of the system, so if a feature breaks in the main scene it can be tested on its own.

| Scene | Purpose |
|---|---|
| `Scenes/Mainscene.unity` | ✅ **Final scene** — full AR + voice guided assembly |
| `Scenes/assemblyscene_backup.unity` | <!-- TODO --> e.g. assembly sequence without voice |
| `arrobo.unity` | <!-- TODO --> e.g. Vuforia part-recognition test |
| `MainScene_Clean.unity` | <!-- TODO --> e.g. minimal XR setup for headset testing |
| `MainScene_Backup.unity` | <!-- TODO --> e.g. earlier stable version of the main scene |

All paths are relative to `Assets/`.

## 🚀 Getting Started

### Requirements

- Unity **6.5** with Android Build Support
- Meta Quest 3 with Developer Mode enabled
- A free [Vuforia developer account](https://developer.vuforia.com/) (for a license key)
- A [Wit.ai](https://wit.ai/) app (for voice commands)

### Setup

1. **Clone the repo** (Git LFS is required for the 3D models):
   ```bash
   git lfs install
   git clone https://github.com/<your-username>/ROBOrevive.git
   ```
2. **Add Vuforia Engine 11.4.4.** Download `com.ptc.vuforia.engine-11.4.4.tgz` from the Vuforia developer portal and place it in `Packages/`. (It is not included in this repo.)
3. **Open the project** in Unity Hub → *Add project from disk*.
4. **Add your Vuforia license key:** `Assets/Resources/VuforiaConfiguration.asset` → *App License Key*.
5. **Add your Wit.ai client token:** `Assets/RoboticArmVoiceConfig.asset`, and create the four intents listed above in your Wit.ai app.
6. Open `Assets/Scenes/Mainscene.unity`, switch platform to **Android**, connect the Quest 3 and **Build And Run**.
7. To test a single feature, open one of the test scenes listed under **Scenes** instead.

## 📄 Documentation

The full project report — 3D-printed parts, assembly sequence, process flow, CAD recognition, voice integration, Unity–Vuforia integration, Model Target training and circuit design — is in [`docs/paper/`](docs/paper/).

## 🔮 Future Work

To build this AR assembly for industrial robotic arm along with dynamic user interaction panel including live control of robotic arm by hands or fingers of the user.

## 👤 Author

**Eshika Gupta** — [LinkedIn](https://www.linkedin.com/public-profile/settings/?trk=d_flagship3_profile_self_view_public_profile&lipi=urn%3Ali%3Apage%3Ad_flagship3_profile_view_base%3BjBLVcBS1QJC98n0y%2FzyXMg%3D%3D#:~:text=www.linkedin.com,Vanity%20URL%20name) · [Email](mailto:eshikaguptamg111@gmail.com)

## 📜 License

Code is released under the MIT License — see [`LICENSE`](LICENSE). Vuforia Engine, Meta XR SDKs and Unity packages are subject to their own licenses.
