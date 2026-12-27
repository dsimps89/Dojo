# Macaw Dojo

Rio is a stylized blue-and-gold macaw in a Unity 3D virtual pet prototype. Care for Rio, try a three-beat routine and inspect the wing motion in a rotating view. The art and movements are generated locally. There are no accounts, external assets or network calls in the game.

## Run in Unity

1. Extract the project. In Unity Hub, add the folder containing Assets, Packages and ProjectSettings. Target editor is 2022.3.62f1 with the built-in render pipeline. Allow Unity to generate missing default settings.
2. Open Assets/Studio.unity and press Play. The scene starts empty. Dojo.Launch creates the bird, stage, camera and interface at runtime. Keep Active Input Handling on Input Manager (Old) or Both.
3. Choose **Dojo → Validate routines** to check the runtime decoder and shader resource. Try 1, 28027 and 46656. Each routine lasts 2.82 seconds. Allow it to finish before starting another.

## Care and movement

Tap Rio to raise bond or use Pet. Feed restores food. Rest until the energy meter fills and tap Wake. The bird blinks, breathes, leans toward gestures, chews and sleeps. Food, energy and bond decay with time. Offline simulation is limited to 24 hours per absence. State is local to the device. A routine costs 2 food and 5 energy and requires at least 4 food and 5 energy to start.

Drag to orbit, pinch to zoom, swipe up to start a random routine or enter an ID and tap Train. Previous and Next wrap at the ends. Glow adds a cyan rim and scan lines to the plumage. Phase shows the right shoulder's opening angle (red X), angular velocity (mint Y) and normalized routine progress (yellow Z) in a small 3D plot. Orbit to inspect it from different angles. The last trace remains until the next session.

## Motion catalog

Moves.csv lists each routine in playback order. The 18 original, fictional martial-arts-inspired poses each have two lead sides. Ordered triples with repetition give 36 × 36 × 36 = 46,656 routines. These share poses and include repeats within a routine. They are procedural combinations, not 46,656 independent techniques or motion-capture clips.

Form.cs maps ID minus one to three base-36 digits. Macaw.cs applies a smooth attack and recovery envelope to local joint rotations, with a continuous full turn for Wheel. The visible bird is layered geometry parented to a transform skeleton. There is no imported skinned mesh, collision solver or anatomical simulation. Change pose targets in Form.cs and regenerate the index with `python3 Tools/catalog.py --write`. Run `python3 Tools/catalog.py` to check the index. The GitHub workflow runs this data check only.

## Install a development build on iPad

On a Mac with Unity iOS Build Support and Xcode installed, switch the build platform to iOS. Run **Dojo → Configure iPad**. Set a unique bundle identifier in Player Settings. Confirm Studio is enabled in Build Settings, build to Builds/iOS and open the exported project in Xcode. Select your signing team and connected iPad, then run.

Before distribution, test touch and keyboard input, safe areas in both orientations, resume after sleep, and animation clearance at full wing extension. The project has not been compiled in Unity or tested on hardware in the authoring environment.
