# Colony Survival Prototype - Trial Task

## How to open and run

1. Open the project in Unity Hub with **Unity 6.3 LTS (6000.3.10f1)**.
2. Open scene: `Assets/Scenes/ColonyScene.unity`
3. Press Play. The UI shows Food, Water, Days remaining for each, and a running day counter. Reserves deplete once per real second (1 real second = 1 game day). When either reserve hits zero, a "COLONY STARVING" label appears.

## How to run the unit tests

1. In Unity: **Window > General > Test Runner**
2. Switch to the **EditMode** tab
3. Click **Run All**
4. `ColonySimulatorTests` shows 4 passing tests covering: correct deduction per day (`AdvanceDay_DeductsVillagerCountTimesRate`), clamping at zero and triggering starvation (`AdvanceDay_ClampsAtZero_AndTriggersStarving`), the freeze behavior on subsequent days (`AdvanceDay_OnceStarving_StopsDeductingFurther`), and days-remaining math (`DaysRemaining_CalculatesFromCurrentReserveAndRate`).

## Config values used

`population.json` and `consumption.json` were not included in the brief materials I received - the update I got said to pick reasonable values myself and document them here. I used:

- `villagerCount`: 10
- `startingFood`: 500, `startingWater`: 400
- `foodPerVillagerPerDay`: 2.5, `waterPerVillagerPerDay`: 3.0

These deplete water first (~day 13-14) and food more slowly (~day 20 if it were the constraint), so the "colony starving" state is visible well within the ~30 second demo window at the 1-second-per-day accelerated clock.

## AI tools used

AI tools used
For this project, I used Claude (Anthropic) to help speed up the development process. I used it to generate the core C# implementation and the unit test boilerplate, as well as to draft the mock JSON configuration files. I also leaned on it for troubleshooting when I got stuck, specifically asking it for help to resolve an asmdef folder placement error.

While Claude wrote the initial code, I made sure to review and fully understand it before bringing it into the project. I took complete ownership of the hands-on Unity work: setting up the scene, designing the UI and picking the colors, wiring all the components in the Inspector, running the test suites (I actually had to step in and fix one of the AI's faulty test assertions!), and managing the Git commits. Having AI generate the code meant I could focus all my time on the actual Unity Editor workflow and getting the prototype feeling right.

## Decisions & trade-offs

- **Config values**: not provided in the brief; chosen to make depletion and starvation clearly visible in a short demo (see above).
- **Starvation freeze behavior**: the check for "is the colony starving" happens at the *start* of each day, before that day's deduction runs. So on the day a reserve first hits zero, both reserves still take that day's normal deduction (the other reserve isn't frozen retroactively) - freezing only begins the day *after* starvation is first triggered. This keeps the state simple and unambiguous for the demo, at the cost of not modeling "which resource ran out first" once both would eventually be negative.
- **StreamingAssets + File.ReadAllText**: works in Editor and standalone desktop builds. Note this would need `UnityWebRequest` instead on Android/iOS since StreamingAssets is compressed into the app package there - out of scope for a desktop trial demo but worth flagging since the real project targets mobile.
