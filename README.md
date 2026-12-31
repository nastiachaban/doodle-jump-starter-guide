# Unity 2D Starter Guide - Sample Project

This repository accompanies Anastasiia Chaban's technical paper, **Unity 2D: Doodle Jump**. It contains a complete Unity example of a vertical platform game, the six C# scripts used in the paper, reusable prefabs, and seven PNG sprites.

The example uses the same gameplay scripts, Inspector setup and sprite files as the paper. The player and platform files are named player.png and platform.png to match the tutorial.

## Requirements

- Unity Hub
- Unity Editor **6000.3.23f1** (Unity 6.3)
- Internet access for the first import of Unity packages
- A C# editor, such as Visual Studio, for code editing

## Option 1: Open the complete example

1. Download this repository as a ZIP and extract it, or clone it using:

       git clone https://github.com/nastiachaban/doodle-jump-starter-guide.git

2. In Unity Hub, choose **Projects > Add > Add project from disk**.
3. Select the extracted/cloned folder that directly contains Assets, Packages and ProjectSettings.
4. Open it using Unity 6000.3.23f1. Wait for the initial asset and package import.
5. In the Project window, double-click Assets/Scenes/SampleScene.unity.
6. Press Play. Use the Game tab with Free Aspect or a ratio of approximately 4:3.

You do not need to configure the prefabs or write the scripts again to use this example.

## Option 2: Build the project yourself using the paper

1. Create a new Universal 2D project in Unity Hub.
2. Install and enable Unity's Input System package.
3. Copy the contents of Assets/Sprites into your project's Assets/Sprites folder. They are ready to import as sprites, including their Unity metadata.
4. Follow the starter guide to create the scene and components.
5. Copy the six C# files from Assets/Scripts into the project before configuring the script components. This preserves the dependencies between classes.
6. Build your own scene and prefabs using the Inspector settings described in the paper.

The complete prefabs in Assets/Prefabs are also available for reference. If you reuse them in a different project, preserve their .meta files and configure the Platform tag, Input System and scene list as described in the paper.

## Controls

| Key / UI | Action |
| --- | --- |
| A / D or arrow keys | Move left / right |
| Space | Shoot |
| Escape or pause button | Pause / resume |
| Restart button | Restart the scene |

The player automatically bounces when landing on platforms. The camera follows upward, the score measures maximum climb height, and falling below the view or colliding with an enemy reloads the scene.

## Repository structure

    Assets/
      Scenes/    SampleScene.unity
      Scripts/   Six complete C# scripts
      Prefabs/   Platforms, monsters, and projectiles
      Sprites/   Seven PNG graphics + Unity metadata
      Settings/  Universal Render Pipeline and Input System configuration
    Packages/    Unity package dependencies
    ProjectSettings/  Editor, physics, tag and build settings

Unity generates Library, Temp, Logs and other cache folders on first opening. They are deliberately excluded from version control.

## Troubleshooting

- If Unity reports missing packages, open Window > Package Management > Package Manager and wait for dependency resolution.
- If keyboard controls do not respond, click the Game view and check that Active Input Handling is set to Input System Package (New).
- If the scene seems empty, make sure SampleScene is open.
- If you import only the individual assets into a different project, create the Platform tag, verify the Inspector assignments, and add your scene to Build Profiles.
