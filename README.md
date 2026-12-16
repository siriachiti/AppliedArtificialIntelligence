# The Vintage Shop: Restoring Memories

A short, cozy 2D restoration game made in Unity 6 for the Applied Artificial Intelligence final project.
All code was written by a coding agent (Cline in VS Code, connected to Unity through the Coplay Unity MCP), and all images were generated with AI (Google Gemini).

Arthur, an elderly customer, brings a damaged vinyl record: the record of the song he and his late wife Eleanor danced to every anniversary. The player restores it with the mouse before Arthur's patience runs out.

- **Repository:** https://github.com/siriachiti/AppliedArtificialIntelligence
- **Starting point:** *Your own game.* A small vertical slice of my own game briefing, with my own prompts written in the class format. 
- **Scope:** one level (one customer, one vinyl), played from start to finish in about 2 minutes, with a win state, a lose state and a restart.

---

## How to run (from a clean clone)

1. Install **Unity 6** (version `6000.x`, the one shown in `ProjectSettings/ProjectVersion.txt`) with Unity Hub.
2. Clone the repository:
   ```
   git clone https://github.com/siriachiti/AppliedArtificialIntelligence.git
   ```
3. In Unity Hub choose **Add → Add project from disk** and select the cloned folder. Open it and wait for the first import to finish.
4. Open the scene `Assets/Scenes/Main.unity`.
5. Press **Play**. The game is played with the mouse only.

**Packaged build:** `Build/` (zipped). Unzip it and run the executable.

### How to run the tests
1. Open **Window → General → Test Runner**.
2. Select **EditMode** and click **Run All**.
3. Expected result: **33 tests, all green** (CustomerBrain 9, GameSession 14, RestorationJob 9, Smoke 1).

---

## How to play

1. **Title screen:** click **Play**.
2. **Intro:** Arthur tells his story. Click **Start**.
3. **Restore the vinyl:**
   - pick the **Sponge** and click the 5 dust spots;
   - pick the **Glue** and click the 2 cracks;
   - pick the **Spray** and click the 3 scratches.
   The steps must be done in this order; the status bar shows the current step, mistakes and progress.
4. Press **Play** (the play button): the record spins on the turntable.
   Pressing Play before all defects are fixed is a mistake: the button flashes red.

- **Win:** all defects fixed and Play pressed. The turntable spins for 2 seconds, then the result screen shows "Restored!", Arthur's thank-you line and the memory illustration.
- **Lose:** Arthur's patience reaches 0. The result screen shows "The customer left" and his goodbye line.
- **Restart** plays again from the intro; **Main menu** goes back to the title screen.

Patience starts at 120, drops by 1 every second and by 15 for every mistake (wrong tool, wrong target or Play too early). Arthur's face changes with his mood: waiting, impatient (patience below 100, so after about 20 seconds or right after 2 mistakes), leaving, thankful.

---

## The system built with the agent: CustomerBrain

`Assets/Scripts/CustomerBrain.cs` decides how the customer reacts. Each frame it receives what it senses (time passed, number of mistakes, restoration progress) and its own previous action, and returns its patience and its next action: **Wait, Impatient, Leave or Thank**.

**Agent type: model-based reflex agent.** Why, in one line: it does not react only to the current percept, because it keeps an internal state (patience built from elapsed time and mistakes, and its previous action, so Leave and Thank are final) and chooses its action with condition-action rules on that state.

The logic is plain C# with no UnityEngine types, so it is fully covered by EditMode tests. `SessionController` only reads its decision and swaps Arthur's sprite.

### A test that fails when a number is broken
All game numbers live in `Assets/Scripts/Tuning.cs`, and the tests use literal expected values.
Example: change `ImpatientThreshold` from `100f` back to `30f` and run the tests. These two tests turn red, because after 10 seconds and 2 mistakes (patience 80) Arthur would wait instead of being impatient:
- `CustomerBrainTests.TenSecondsTwoMistakesProgressHalfWait_Patience80_ActionImpatient`
- `GameSessionTests.StartThenTwoMistakesAndTickTen_ElapsedTen_Mistakes2_Patience80_Impatient`

Changing `PatienceLostPerMistake` (15) or `MaxPatience` (120) breaks several patience tests in the same way.

---

## Project structure

| Path | What it is |
|---|---|
| `Assets/Scenes/Main.unity` | The only scene |
| `Assets/Scripts/Tuning.cs` | Every game number, as `public const` |
| `Assets/Scripts/CustomerBrain.cs` | The customer agent (pure C#) |
| `Assets/Scripts/RestorationJob.cs` | Steps, defects, mistakes and progress (pure C#) |
| `Assets/Scripts/GameSession.cs` | Phases (Intro, Playing, Won, Lost), timer, patience, restart (pure C#) |
| `Assets/Scripts/SessionController.cs` | Screens, clock, patience bar, Arthur's sprite, result screen |
| `Assets/Scripts/RestorationController.cs` | Tool buttons, defect clicks, Play button, status text |
| `Assets/Scripts/DefectSpot.cs` | One clickable defect on the vinyl |
| `Assets/Scripts/VinylSpinner.cs` | Spins the vinyl on the turntable |
| `Assets/Sprites/` | AI-generated images used in the game (final versions) |
| `Assets/Tests/EditMode/` | 33 EditMode tests |
| `AGENTS.md` | The game, the files and the rules for the coding agent |

---

## AI tools and workflow

- **Code:** Cline (VS Code) with the Coplay Unity MCP. Every prompt was drafted with Google NotebookLM, reviewed and corrected with Claude, run in Plan mode, checked, then run in Act mode. After each prompt I checked git, ran the tests myself, played the game and committed. See `Vibe_coding_log.pdf`.
- **Images:** Google Gemini, using a fixed seven-part prompt with one shared style ("hand-painted 2D cozy game art with soft cel shading and a clean dark brown outline") and palette. Backgrounds were removed in Photoshop. Every version, including rejected ones, is in `Assets_generated/`. See `Image_log.pdf`.
- **Manual work:** purely visual Inspector adjustments (sizes, colours, positions, draw order) and a few fixes, all declared in the vibe coding log.

---

## Placeholders and known limits

- **One customer only.** The "Next customer (coming soon)" button on the result screen is a disabled placeholder.
- **No sound or music** (optional in the brief).
- **No animation** except the spinning vinyl. Arthur's expressions are sprite swaps, and defects simply disappear when fixed.
- **Simple menus:** the title, intro and result screens use plain Unity UI panels and the default Unity font (LegacyRuntime), not a custom font.
- **Fixed-size layout** designed for 1920x1080 (16:9). Other aspect ratios are not tuned.
- `Tuning.Gravity` is a leftover constant from the project setup, kept only for the smoke test. It is not used in gameplay.
