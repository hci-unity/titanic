# Titanic VR

A VR experience set in the Grand Staircase of the Titanic. You stand in front of a mirror as Jack or Rose, the reflection follows your head, hands and fingers, and after a calm opening the ship hits an iceberg and sinks: the room shakes and tilts, lamps and the mirror fall, the sea floods in, and the experience ends on a closing title card.

Built for an acting class.

## Unity version

- Unity 6 (`6000.4.0f1`)
- Universal Render Pipeline (URP) 17.4.0

## Packages and plugins

| Package                | Version | Used for                                              |
| ---------------------- | ------- | ----------------------------------------------------- |
| XR Interaction Toolkit | 3.5.0   | XR rig, locomotion                                    |
| OpenXR Plugin          | 1.17.0  | VR runtime (Meta Quest Touch Plus controller profile) |
| XR Plugin Management   | 4.6.0   | XR loader                                             |
| XR Hands               | 1.8.0   | Bare-hand tracking                                    |
| Input System           | 1.19.0  | Controller, keyboard and mouse input                  |

Notes:

- **No Meta XR SDK.** Everything goes through OpenXR.
- **No external IK package.** The avatar is driven by Unity's built-in Humanoid IK (head + two hands) and our own scripts. Finger posing, the first-person body and the planar mirror (custom shader) are also our own code.
- **Characters:** Jack and Rose were generated with Meshy.ai, rigged with AccuRIG (full finger bones), and imported as Unity Humanoid avatars.

## Install and run

This is a **Windows PCVR build**, not an Android APK. It runs on the PC and is streamed to the headset, so SideQuest and Meta Quest Developer Hub are not needed.

Requirements: a Windows PC that can run PCVR, a Meta Quest 3, and the Meta Quest Link app set as the active OpenXR runtime.

1. Unzip `Titanic.zip` on the PC.
2. Connect the Quest 3 to the PC with Air Link (or a Link cable).
3. Start `Titanic Launcher.exe` and choose:
   - **Mode:** VR (headset + controllers) or PC (keyboard + mouse, no headset)
   - **Character:** Jack or Rose
   - **Length:** short (~1.5 min), mid (3 min) or long (5 min)
4. Press **Run**.

Without the launcher: edit `settings.txt` next to `Titanic.exe` and start `Titanic.exe` directly.

```
mode = vr          # vr or pc
character = jack   # jack or rose
length = mid       # short, mid, long, or a number of minutes (e.g. 4)
```

To open the project itself, use Unity `6000.4.0f1` and the scene `Assets/Scenes/GrandStaircase.unity`.

## Controls

### VR (Quest controllers)

| Input                       | Action                                                                   |
| --------------------------- | ------------------------------------------------------------------------ |
| Left thumbstick             | Walk                                                                     |
| Turn your body              | Turn (physical only — there is no stick turning)                         |
| Move your hands and fingers | The avatar's hands and fingers follow, in the mirror and in first person |
| Y (left controller)         | Quit                                                                     |
| Esc (PC keyboard)           | Quit — for the operator                                                  |

The character is chosen in the launcher before starting and cannot be changed inside the experience.

Putting the controllers down switches to bare-hand tracking: the avatar's hands and fingers keep following, but you cannot walk.

### PC mode (no headset)

| Input                | Action |
| -------------------- | ------ |
| W A S D / arrow keys | Walk   |
| Mouse                | Look   |
| Shift                | Run    |
| Space                | Jump   |
| Esc                  | Quit   |

## Known issues

- **PCVR only.** There is no standalone build (APK) that runs on the Quest without a PC.
- **Tested only on Meta Quest 3 over Air Link.**
- **No walking with bare hands.** Walking needs the left thumbstick, so the player must hold the controllers to move.
- **No leg tracking.** Only the head and hands are tracked; the walking animation seen in the mirror is synthesized.
