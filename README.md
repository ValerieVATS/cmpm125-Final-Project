# cmpm125 Final Project

## Space Run — sky photo credit

The game's Milky Way skybox uses a resized 2048 × 1024 version of *The Milky Way panorama*, a composite of real night-sky photographs.

- **Photo:** ESO/S. Brunier
- **Source:** https://www.eso.org/public/images/eso0932a/
- **License:** [Creative Commons Attribution 4.0 International](https://creativecommons.org/licenses/by/4.0/)

The photograph was resized for use as a skybox. Its use does not imply endorsement by ESO.

## Background music

The menu and levels loop a three-minute excerpt from the team-provided MP3 *Travel the Universe While Relaxation ★ Space Ambient Music - Relaxation Ambient Music*. It was converted to a smaller OGG file for the WebGL build (`Space Run/Assets/Resources/SpaceAmbient.ogg`); the original MP3 in Downloads was not changed. **Confirm you have permission to redistribute this recording before publishing the game.**

## Run and build

Open `Space Run` with Unity 6.0 or later (tested with 6000.3.12f1). Start from `Assets/Scenes/MainMenu.unity` or use the main menu as the first scene in Build Profiles. In Unity, **Tools > Space Run > Build WebGL for Submission** validates the player art/camera, puzzle references and increasing item counts across the campaign and creates `Space Run/Builds/WebGL/` (ignored by Git). The original, reusable cosmonaut visual is `Assets/Models/CosmonautVisual.prefab`; it is installed in each playable scene. To regenerate missing model assets use **Tools > Space Run > Build Cosmonaut Player**. The original chime WAV files can be recreated with `python tools/make_sfx.py`.

Game controls: WASD/arrows to move, Space to jump, mouse to select constellation stars, Esc to pause, Enter for the next level. Collect the scene's required stars, complete the constellation puzzle and reach the exit portal. Checkpoints update the respawn point; three deaths in a run show the lose screen. Finish a level to unlock the next; unlocks survive restarting the game. Other stats carry across levels until a new run.

## Campaign progression

There are **22 enabled playable scenes**. Level 1 and Level 2 retain their stars and checkpoints (three stars and two checkpoints). `Assets/Scenes/Level3.unity` through `Level22.unity` are separately saved, increasingly long routes. For each generated **Level N** (3–22), there are exactly **N checkpoints, N − 1 glowing alien hazards and N + 1 collectible stars**. The final level has 22 checkpoints, 21 aliens and 23 stars; all stars are required before its constellation opens the exit. Alien contact freezes the player briefly for a red/orange particle explosion before a checkpoint respawn. With movement speed 6, jump height 2 and gravity −13, the calculated same-height jump range is 6.656 world units; consecutive platform **edge-to-edge** gaps are targeted at 65% of that jump (4.326 units) across all levels, within the requested 50–80%. The editor command **Tools > Space Run > Apply Aliens and Jump Spacing** updates and validates existing scenes; **Create 20 More Levels** creates missing scenes without overwriting existing edits. Level Select uses the enabled scene list and completion-based unlocks automatically.

## Submission hand-off

See [`submission/README.md`](submission/README.md) for the WebGL zip, storefront icon/credits, screenshot and 3–5 minute showcase checklist. The music's public redistribution rights are **not verified**. Do not publish the audio without permission or replace it with licensed audio first.
