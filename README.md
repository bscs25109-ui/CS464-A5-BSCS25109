# CS464 Assignment 05 · Muhammad Abu Bakar · BSCS25109
 
**Video (90–180 s):** https://drive.google.com/file/d/1qUcGa3QogZLm7usEYVGTa9nURQUjg_F0/view?usp=sharing
 
<p>
<img src="Docs/level-1.png" width="320" alt="Level 1 in its own light">
<img src="Docs/level-4.png" width="320" alt="Level 4 in its own light">
<img src="Docs/build-framestats.png" width="240" alt="FrameStats on the HUD of a build">
</p>

Additional performance screenshot:
<img src="Docs/profiler-after.png" width="320" alt="Unity Profiler after optimization">


I started from my Assignment 04 repo (the five levels) and copied its history. Scenes: MainMenu 0, Level_1 to Level_5 at 1 to 5, Credits 6. The code from before the fix is saved in the git tag `a5-before`.
 
## The lights
 
| Level | Mood | Sun · intensity | Ambient | Fog · density | Lamps · range | Lamp mode | Why |
|---|---|---|---|---|---|---|---|
| Menu (0) | A room with the lights on | #FFFFFF · 0.60 | #4A5568 | None | — | — | Bright and flat, so the buttons and text are easy to read. |
| 1 | Morning | #FFF1D6 · 1.10 | #8096A8 | #DCE7EC · 0.000 | 1 · 6 m | Baked | Warm, bright sun feels like morning. No fog, so the level is clear. The lamp never moves, so baking it costs nothing while playing. |
| 2 | Afternoon | #FFF4DF · 0.95 | #AAB8C4 | #E7DCCB · 0.004 | 2 · 5 m, 4 m | Mixed | Bright daylight with a light warm haze. Two lamps help the darker corners. Mixed lets them light the player and still give soft baked light. |
| 3 | Night fire | #FFB36B · 0.28 | #34313D | #59443D · 0.010 | 1 · 9 m | Realtime | The darkest level. The lamp is the fire and its light changes, so it has to be realtime. |
| 4 | Ice cavern | #B9DDFF · 0.55 | #607D9B | #A9D7E8 · 0.020 | 1 · 7 m | Baked | Blue light and blue fog feel cold. The lamp never moves, so it is baked. |
| 5 | The storm | #9AA9C0 · 0.50 | #39475B | #52647A · 0.030 | 1 · 12 m | Realtime | Dark colours and the thickest fog (0.030) make it tense. The lamp is realtime so it can change. |
 
## The door
 
| Setting | Value | Why |
|---|---|---|
| Clips · swing | Door_Open, Door_Close reversed · 0.6 s · 92° | Two clips give a smooth open and a smooth close. |
| The curve | Ease with a small overshoot: 68.7° at 0.15 s, peak 96.9° at 0.38 s | The door starts fast, goes a little past its stop and settles, so it does not move like a robot. |
| Close delay · range | 1.5 s · 3 m | The player has time to walk through before it closes. |
| Blend · exit time | 0.08 s · at a clip's end only | A short blend looks smooth, and the door only finishes a state when the clip ends. |
| Animation Events | Door_Open 0.02 s: door-open · Door_Close 0.58 s: door-shut | The latch and the thud play on the exact frame, so the clip owns the sound. |
 
## The frame, in a development build
 
Measured in a development build, on my own computer, with the same level and the same 60 seconds of play before and after.
 
| Reading | Before | After | Cause |
|---|---|---|---|
| Average frame | 20.23 ms | 11.437 ms | 	Coin pooling can reduce the repeated allocation and garbage-collection overhead caused by creating and destroying coins. An actual frame-time measurement is needed to quantify the change. |
| Worst frame | 1945 ms | 1233.294 ms | Before the fix, repeatedly creating and destroying coins could cause garbage-collection spikes. The pool reuses coins and is intended to reduce those spikes; the size of any improvement was not measured. |
| Batches | 20| 90 | Props that never move were marked Batching Static, and props of the same kind share one material. |
| GC Allocated In Frame | 100 KB | 22.8 KB | The coin pool reuses coins, so nothing new is made while playing. |
 
## Answers
 
1. **Which mode my sun and one lamp use, and what that costs me:** My sun is a Directional Light set to Realtime, because my script changes its colour and brightness when a level starts. In Level 1 my lamp is Baked because it never moves. Baked costs almost nothing while playing, but it only lights objects that never move, so the player needs light probes. Realtime costs more every frame.
2. **What my Animator Controller's parameter does, and why the swing is not in the script:** The `Open` bool is the only thing my script sets. When the player presses E, the script sets it, and the Animator plays Door_Open or Door_Close. The swing is not in the script because the clips hold the ease, the overshoot and the sound events at exact frames. I can change how the door feels without changing any code.
3. **What allocated in my Update, and what the fix was:** My PickupStress test script created and destroyed coins in Update. Every coin made garbage, and the garbage collector had to clean it up. I fixed it with a CoinPool that makes 15 coins at the start. A collected coin is switched off and reused, so nothing is created or destroyed while playing.
4. **My worst frame before the fix: what it was, what caused it, what it became:** Before the fix, my worst frame was  1945 ms. It was a spike caused by repeated allocation and garbage-collection. After the coin pool and static batching it became 1233.294 ms. I measured both in a development build, in the same level, for the same 60 seconds.
5. **What I cut, and why (Part D):**  I left out camera shake on purpose. My camera follows and looks at the player in the arena. Camera shake could make it harder to follow the player's movement and see hazards and coins clearly. I kept the camera steady so the gameplay remains easy to follow. The lighting, door animation and sounds already provide enough feedback.
## Credits
 
- `sfx_door_open.wav`, `sfx_door_shut.wav` · made with a short Python script (wave module) · this repository · CC0
- Assignment 04 sound effects · made from sine waves with help from AI · this repository · CC0
