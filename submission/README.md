# Space Run hand-in

## What is in the project

- Unity 6 source under `Space Run/`, version-controlled in Git. The new player is an original low-poly cosmonaut prefab; its separate visual parts have no colliders and animate independently of the existing controller.
- Core mechanics: movement/jumping over asteroid platforms, star collection and ordered constellation puzzle. Goal: activate the exit after solving the puzzle; the final mission shows a victory state. Three deaths show a lose screen.
- Juicy interactions: collectible stars emit a particle burst and chime; glowing red alien hazards explode into particles on contact before the player respawns; checkpoints switch color, flash and chime; the exit has animated glowing particles.
- Four rubric options: **saving/loading** level unlocks through PlayerPrefs; **multiple scenes** (22 playable scenes) with total stars, deaths and time carried between levels; **unlockable content** through completion-based Level Select; **multiple save points** with 2 checkpoints in Levels 1–2 and increasing counts from 3 through 22 in Levels 3–22.
- Art: original poster/menu, original model and original synthesized chimes. The sky photograph and its CC BY 4.0 attribution are in the root README. The ambient MP3 excerpt is supplied by the team; **permission to redistribute it has not been verified.**

## Prepare the browser upload

1. Run `Tools > Space Run > Build WebGL for Submission` in Unity 6 or the equivalent batch method `SpaceRunSubmissionBuild.BuildWebGL`. This produces `Space Run/Builds/WebGL/` (not tracked in Git). Do not submit `Library/` or the raw Unity project as the playable upload.
2. Run `python tools/package_webgl.py` from the repository root. It creates `Space Run/Builds/SpaceRun-WebGL.zip` with `index.html` at the top of the zip. Test the zip by playing it in a browser (not by double-clicking `index.html`, which often blocks assets).
3. Create an Itch.io/Game Jolt page named **Space Run**, set it as a browser-playable HTML5 game, upload that zip, use `SpaceRunIcon.png` as the icon and `SpaceRunGameplay.png` (captured from the WebGL build) as a gameplay screenshot. Suggested description: `itch-page.md`. Credit **Daisy and Valerie / Team Nova**; include the ESO/S. Brunier sky-photo attribution and source link from the root README on the page. Assign individual roles accurately and add teammates as contributors if desired.
4. **Before publishing:** obtain permission for the supplied ambient music or replace it with distributable audio. A successful build does not grant publishing rights.

## Record the required 3–5 minute showcase

Record the **WebGL build**, not the Unity Editor Play window. Suggested sequence: title/credits/options, level select with Level 2 initially locked, gameplay and jumping across jump-sized gaps, star chime/burst, alien particle explosion and checkpoint respawn, both checkpoints activating on the route, constellation puzzle, glowing exit and victory, Level 2 unlocked with carried stats, then deliberately lose three lives to show the game-over screen. Finish on a short title shot. Keep the final video under five minutes, make both juicy interactions and at least three optional features visible, and submit the video before the class deadline.

`SpaceRunTrailer.mp4` is a ~52-second trailer edited from the earlier screen capture with **original synthesized music** in place of the unverified game recording's audio. It predates the new aliens, spacing and additional 20 levels, and is **not** a substitute for the class's separate 3–5 minute showcase. Record fresh footage to show the new gameplay. Source recipe: `python tools/make_trailer.py` (requires Pillow and imageio-ffmpeg).

### Still needs a person

- Play-test the entire browser run, including star pickup, checkpoint, constellation, win, unlock, and three-death loss; record the showcase video.
- Publish the browser zip and icon/screenshot using the team's own account after confirming music rights.
- Verify all members' code/content contributions and accurate role credits; do not make up contributions.
