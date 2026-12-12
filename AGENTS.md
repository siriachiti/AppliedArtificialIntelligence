# The Vintage Shop: Restoring Memories (Unity)
Cozy 2D restoration game, mouse only. Unity 6 (6000.x), C# 9. One scene: Assets/Scenes/Main.unity.
One customer brings a damaged vinyl. The player cleans dust, glues cracks, polishes scratches, then presses Play.
Win: the customer thanks the player and "Restored!" shows. Lose: patience reaches 0, the customer leaves.
A Restart button resets everything.

## Files
- Assets/Scripts/Tuning.cs: all game numbers.
- Assets/Scripts/CustomerBrain.cs: pure function, senses in, action out. No UnityEngine types.
- Assets/Scripts/RestorationJob.cs: steps, mistakes, progress. Plain C#, no UnityEngine types.
- Assets/Tests/EditMode/: one test file per script.

## Commands (Coplay MCP tools)
- Compile: read_console. 0 errors.
- Test: run_tests (EditMode), then get_test_job.
- Never run Unity from the command line or dotnet. A human presses Play.

## Rules
- All game numbers live in Assets/Scripts/Tuning.cs.
- Game logic stays in pure C# classes; MonoBehaviours only read input, call the logic and draw.
- Input is mouse only (clicks on objects and UI buttons). No keyboard controls.
- Never edit a test to make it pass.
- Keep changes small. Touch only the files named in the task. Ask before adding a package.
- Unity uses C# 9: block namespaces with braces only.
- After every change: read_console, then the EditMode tests.
- Same Console error twice: stop and report it.
- Never delete assets or scenes. Keep .meta files.
- Text on screen is drawn by Unity UI with a font, never baked into images.
- A human commits. Do not run git commit.

## Not now
No money, rewards, decorations, extra customers, save system, menus or sound unless the task asks.
