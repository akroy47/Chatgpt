# The Last Bellway — full-game roadmap

## The game we are making

Tavi, an apprentice railway mechanic, boards a train from a town that disappeared thirty years ago. A ticket punched for tomorrow carries a warning in her mother’s handwriting. By dawn, that train will reach the capital. Each district Tavi reconnects brings passengers home and draws the engine closer to disaster.

Aim for a complete, replayable single-player adventure with a 4–6 hour first journey, five districts including the finale, a changing locomotive hub, and a short playable epilogue. These are proposed scope targets. Version 0.3 covers the Flooded Depot with real-time movement, a directional wrench and charged strike, a quickstep, a magnetic coupler, an autonomous shield drone and a charging Inspector. Keyboard, standard gamepad and touch controls are implemented. The wider campaign and station checkpoints are still planned.

## What a journey feels like

In the dining car, a conductor keeps setting a place for a passenger nobody remembers. At the next station, Tavi finds a chipped cup inside a signal cabinet. Bringing it back unlocks a conversation, puts its owner aboard the train, and adds a second instrument to the carriage music. The reward is something the player can see and hear on every return trip.

Each stop follows a legible rhythm: hear a passenger’s problem, spot a landmark from the carriage, explore on foot, learn a machine’s behavior, use that knowledge under pressure, then return to a visibly changed train. Put crucial clues on the route. Let optional conversations deepen them. The approaching dawn advances at story milestones so players can explore at their own pace.

## Campaign and encounters

| Stop | Dramatic turn | Playable centerpiece | What comes back aboard |
| --- | --- | --- | --- |
| Flooded Depot | Mother’s ticket opens a track sealed before Tavi was born. | Strip a drone’s shield, swing across a gap, then bait the six-legged Inspector into a siding and pull its hatch. | A signal lamp and the first passenger, who recognizes the handwriting. |
| Cinder Quay | A dockworker remembers a child who never boarded the evacuation train. | The counterweight winch moves freight and exposes the Kiln Hauler’s cooling vents. Rescue a trapped crew before leaving. | A working galley and a crew member who knows the lost town’s original track layout. |
| North Relay | Two versions of Mother’s final transmission arrive thirty years apart. | Tune a signal fork by matching visible pulse patterns. Break the Relay Choir’s linked defenses while moving between antenna shadows. | A radio bench that lets the player replay and compare both messages. |
| Lost Terminus | Mother held the brake while the town repeated its last departure. The timetable erased a relief line to keep the capital moving. | Explore the same concourse before and after its evacuation. Use equipment from both branches to restore the missing route. | Mother answers live for the first time. The train fills with the people Tavi brought back. |
| Capital Junction | Someone must take the engine through the relief line while the passengers uncouple. | Cross moving carriages, release the evacuation train, and operate the brakes with Mother. The runaway engine itself is the final encounter. | Walk through the reopened station and meet the passengers again. Optional rescues change the reunions. |

Cinder Quay and North Relay can be visited in either order. Their critical paths must work with the starter kit plus the tool earned locally. The first stop changes dialogue at the second. Both clues unlock Lost Terminus. The route choice matters without doubling the campaign’s production cost.

## Action, traversal and progression

- **Wrench.** Give the first strike a quick recovery. A heavier follow-up commits Tavi for longer and can stagger an exposed machine. A shielded hit should sound and look different from armor breaking.
- **Magnetic coupler.** Use a single aim-and-release action. Light objects come to Tavi, fixed anchors pull Tavi across gaps, and exposed heavy parts tear free. Highlight the selected target before firing. Prototype both directional aim and touch-assisted targeting.
- **Quickstep.** A short dodge crosses a firing lane but cannot cross a rail gap. Enemies show intent through pose, sound and ground markings. Keep retries close to the lesson the player missed.
- **Build enemy combinations around decisions.** A shield porter blocks the direct path while a signal drone marks the tile under Tavi. The player can pull the shield for cover, interrupt the drone, or dodge around the porter. Teach each enemy alone before pairing them.
- **Progress through capabilities.** Required tools come from story encounters. Optional salvage buys sidegrades such as faster coupler recovery or wider targeting. Use the locomotive workbench to swap them freely. Avoid mandatory grinding.
- **Save and recover.** Save at station entrances, before bosses, after route decisions and on returning to the train. Show when a save completes. Defeat returns Tavi to the latest safe checkpoint with her permanent discoveries intact. Test Android suspension in the middle of a transition.

## Pixel art, sound and atmosphere

Use a 320 × 180 reference frame and a 16-pixel tile grid. Test integer scaling, camera framing and readable silhouettes on a desktop monitor and a small phone before producing every district. Give Tavi an amber coat and an asymmetric coupler silhouette so facing direction reads at a glance.

The Depot gets blue-green floodwater, brass switches and amber work lamps. Cinder Quay gets soot silhouettes and furnace light. North Relay gets indigo skies and pale signal pulses. Lost Terminus uses the same architecture in two states, letting wear, signage and missing objects carry the passage of time. Reserve the brightest moving marks for danger or interaction. Pair colors with distinct shapes.

Start with one polished room. Draw floor, walls, rails, water edges, foreground occluders and signal props. Animate Tavi’s idle, run, wrench, coupler, quickstep and hit reactions. Build the Inspector’s anticipation, charge, skid, exposed hatch and defeat around readable poses. Review gameplay footage at native size before multiplying the asset list.

Give each machine a recognizable voice: two ticket punches before the Inspector charges, a high cable twang when the coupler locks, a falling ratchet when armor comes loose. Caption essential cues and duplicate them visually. Let the wheel rhythm continue under the train’s score and briefly stop when Mother answers.

## Delivery milestones

| Milestone | Deliverable | Gate before moving on |
| --- | --- | --- |
| 1. Prove the action | A separate real-time Depot test room with a wrench, coupler, quickstep, one enemy, keyboard and touch controls. Keep the published chapter playable during development. | First-time players can identify their target, avoid a telegraphed hit and explain why a wrench strike bounced. Check movement and touch on real hardware. |
| 2. Finish one complete station | A 15–25 minute Depot slice from the opening carriage through the Inspector and the first passenger reunion. Include final-quality sample art, sound, pause, remapping and checkpoints. | Observe five new players. Target four reaching the reunion without coaching. Record each missed cue, unintended hit and abandoned interaction. Revise before expanding. |
| 3. Build the branching middle | Cinder Quay and North Relay, their bosses, tools, passenger stories and train upgrades. | Complete both orders from clean saves. Reload at each branch boundary and verify inventory, passenger dialogue and route history. |
| 4. Finish the story | Lost Terminus, Capital Junction, the final braking sequence, credits and playable epilogue. | A fresh save reaches the ending on Windows and Android. Players can explain Mother’s warning and see the outcome of at least one rescue. |
| 5. Ship and maintain | Difficulty and assist settings, captions, reduced flash and shake, final mix, performance work, installer and APK upgrades, downloadable builds and browser release. | Test clean install, update from the previous build, offline launch, save migration, touch interruption and controller reconnect. Verify the public browser build and both release downloads. |

## Production decisions

After milestone 2, measure how much work it took to finish one station and use that to schedule the remaining districts. If scope grows, cut optional rooms, cosmetic variants and extra enemies before cutting the ending, touch controls, checkpoints or clarity of combat. Keep multiplayer and procedural generation outside this campaign.

The first implementation ticket is small enough to judge in one sitting: stand Tavi, a shield porter and a magnetic post in a flooded room. Let the player pull the shield, dodge the returning machine and swing to safety. If that minute feels good on both keyboard and touch, build the station around it.
