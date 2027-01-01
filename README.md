# Townfolk 2D | Character placeholder guide

**Start with a working NPC, then replace the artwork one state at a time.** The placeholder is a small animated character included with the Unity package. It lets you test patrols, shopping, eating and resting before you have final art.

The agent decides **what to do**. Its current state determines **what to draw**. For example, choosing **Buy apple** makes a villager use `Walking` on the way to the market and `Purchasing` at the counter. Changing either picture leaves the price, route and transaction timing intact.

| I want to… | Start here |
| --- | --- |
| Try a character without installing Unity | [Browser preview](#try-a-sprite-in-the-browser) |
| Make my first change with the supplied artwork | [Swap Pip's appearance in Unity](#swap-pips-appearance-in-unity) |
| Set up an NPC in my own game | [Create a route and agent](#add-a-placeholder-npc-to-your-own-scene) |
| Use my own PNGs or sprite sheet | [Replace the artwork](#replace-the-artwork) |
| Check a purchase or add another action | [Test the states](#test-the-states) · [Add a custom action](#add-a-custom-action) |
| Fix a missing, blurry or frozen sprite | [Troubleshooting](#troubleshooting) |

![Pip patrols Willowbrook, buys an apple, eats and returns to patrol](Preview/Willowbrook.gif)

## Try a sprite in the browser

1. Extract the full project ZIP, then open [Preview/index.html](Preview/index.html) in your browser. Keep the **Preview** and **Assets** folders together. If you have the single-file build, you can open `Builds/Townfolk.html` by itself.
2. Select **Pip** on the map or in the row below it. Click the **pencil on the portrait**. The village pauses while the sprite window is open.
3. Choose **Walking**. Watch the default animation, then click **Replace sprite**.
4. Pick a PNG for **that state only**. Use one square image for a fixed pose or a horizontal row of 1–32 equal square frames for animation. For example, four 32-pixel walk frames make a **128 × 32** strip. The browser plays the strip at 8 frames per second. The limit is 8 MB and 8192 pixels wide.
5. Click **Done**, turn **Auto** off and choose **Patrol**. If the simulation was already paused, press **Play**. Pip should use your walk while Mira and Ash keep their original art.
6. Open the pencil again and choose **Walking → Use default** to undo your change.

**What gets saved?** Browser replacements last for the current tab session. Restarting the village keeps them. Reloading the page clears them. To keep the art in your game, import it into Unity using the steps below. The browser treats every frame in a strip as one animation, so reserve the complete eight-pose sheet for Unity's **Sheet** field.

## Swap Pip's appearance in Unity

Try this first if you have no artwork yet. You will give Pip a different outfit while keeping Pip's name, money and route.

1. In Unity Hub, add the extracted **Townfolk2D** folder containing `Assets`, `Packages` and `ProjectSettings`. The sample targets Unity **6000.3.10f1** and the built-in renderer.
2. Open [Assets/Willowbrook.unity](Assets/Willowbrook.unity) in the Project window. Press **Play** and look in **Game** view. The sample creates the map, camera and character renderers when it starts.
3. Watch Pip walk, then **stop Play mode**. In the Hierarchy, select **Pip** and find **Npc Agent** in the Inspector.
4. In the Project window, open `Assets/Resources/Willow`. Drag [Ash.png](Assets/Resources/Willow/Ash.png) onto Pip's **Sheet** field. Leave **Map Profile** at `0` and **Pixels Per Unit** at `1`.
5. Scroll to **Animation preview → State**. Select **Walking**, then **Purchasing**. You should see Ash's blue outfit on the preview character.
6. Save the scene and press **Play**. Pip should still be named Pip and start with 12 coins. The character now wears blue.
7. To restore Pip, stop Play mode, drag [Pip.png](Assets/Resources/Willow/Pip.png) back into **Sheet** and save. To try the package's green placeholder instead, clear **Sheet** while the renderer has no original sprite and the animation frame lists are empty.

The demo agents use profiles `0`, `1` and `2` from [VillageConfig.json](Assets/Resources/Willow/VillageConfig.json). Changing a profile changes behavior. Changing a sheet changes appearance.

## Add a placeholder NPC to your own scene

If you're using the Willowbrook demo, its route and agents are already set up. You can skip to [Replace the artwork](#replace-the-artwork).

### 1. Install the package in a Unity 6 project

1. Open your 2D project and choose **Window → Package Manager**.
2. Use the **+** menu. Choose one of the following installation methods.
   - **Install package from disk** — select `Townfolk2D/Packages/com.reinforce.townfolk2d/package.json` from the extracted project. Keep that folder in place because the project references it.
   - **Install package from tarball** — select `com.reinforce.townfolk2d-0.1.0.tgz` if you downloaded the standalone package.
3. Wait for compilation to finish. Verify that **Townfolk 2D** appears in Package Manager. If you opened the full Townfolk2D project, the package is already embedded.

### 2. Create a route

1. In the Hierarchy, choose **Create Empty**, name the object `VillageRoute` and reset its Transform.
2. Select **Add Component**, search for `NpcRoute` and add it.
3. Leave **Configuration** empty so the component uses **Settings**. Expand **Settings → Points**. The defaults give you a complete two-stop route.

| Point index | Label | Local position | Links |
| --- | --- | --- | --- |
| `0` | Home | (0, 0) | `1` |
| `1` | Market | (4, 0) | `0` |

4. Leave **Shop** at `1` and **Price** at `3`. The Market point is the transaction location. A shop sprite is optional.
5. Enable **Gizmos** and select `VillageRoute` in Scene view. Look for a line between the two stops. Each connection needs a return link.

### 3. Create the character

1. Create a second empty GameObject named `Villager`. Keep it separate from `VillageRoute` so moving the agent leaves the route in place.
2. Add `NpcAgent`. Drag `VillageRoute` from the Hierarchy into **Route**.
3. Leave **Map Profile** at `-1` to use this agent's **Profile**. Keep **Automatic** enabled, **Start** at `0`, **Speed** at `2` and **Patrol** at `[1, 0]`. These numbers refer to the point indices above.
4. Leave **Character** and **Sheet** empty, **Pixels Per Unit** at `32` and all five **Frames** lists empty. Keep the default **Key** values.
5. In **Animation preview → State**, select **Walking**. You should see the green placeholder step through its walk cycle in the Inspector.
6. Set a camera to **Orthographic**. With the default route and no camera rotation, try position `(2, 0.5, -10)` and size `3`. Save the scene and press **Play**.

**Expected result** — the agent creates a SpriteRenderer on its GameObject, walks from Home to Market, pauses for a second and walks back. At the default starting hunger of 15, hunger rises by two points per second. After about 25 seconds, the agent should seek food. Select it during Play mode to see **Live state** and **Goal**.

To reuse the setup, drag the configured `Villager` into the Project window to create a prefab. Assign the scene's **Route** to each new instance. Change its start point, patrol order and artwork independently.

## Replace the artwork

**Stop Play mode before editing.** Choose the method that matches your artwork. Save the scene or apply your prefab change afterward.

| What you have | Where it goes | Best use |
| --- | --- | --- |
| No artwork yet | Leave **Character**, **Sheet** and each **Frames** list empty | Test movement and decisions immediately |
| One character image | **SpriteRenderer → Sprite** | Keep one pose while the agent moves |
| A complete eight-cell texture | **Npc Agent → Sheet** | Replace the whole character at once |
| Separate poses or animation frames | **Npc Agent → Animations** | Replace one state or give each state a different frame count |

**Character** takes a SpriteRenderer component. **Sheet** takes a Texture2D asset. **Frames** takes individual Sprite assets. This distinction matters when Unity refuses a drag-and-drop assignment.

### Option A. Use one static sprite

1. Drag a transparent PNG into a folder such as `Assets/Characters`.
2. Select the PNG. Set **Texture Type** to **Sprite (2D and UI)**, **Sprite Mode** to **Single** and **Pivot** to **Bottom Center**. Set the scale using the table below and click **Apply**.
3. Add a **Sprite Renderer** to the agent or to a child object. Assign the imported sprite to its **Sprite** field.
4. If the renderer is on a child, drag that renderer into **Npc Agent → Character**. Otherwise the agent can find it on its own GameObject.
5. Clear **Sheet** and leave the animation frame lists empty. Enter Play mode. The image should follow the route and flip horizontally when the agent turns.

### Option B. Use one complete character sheet

Use the [built-in placeholder sheet](Packages/com.reinforce.townfolk2d/Runtime/Resources/Townfolk2D/Placeholder.png) as a template. Make a copy in your own Assets folder so other agents can keep using the original.

![Eight placeholder frames, from the first idle pose through resting](Packages/com.reinforce.townfolk2d/Runtime/Resources/Townfolk2D/Placeholder.png)

1. Prepare a single horizontal row of **eight equal square cells** without margins or gaps. The supplied texture is **256 × 32 pixels**, with eight **32 × 32** cells. For 64-pixel cells, use **512 × 64**.
2. Draw the character facing right with its feet at the same bottom-center point in every cell. The agent mirrors it when moving left.
3. Arrange the cells in the following order. Indices start at zero.

| Index from left | Draw this pose | How the sheet plays |
| --- | --- | --- |
| `0` | Neutral stance | First idle frame and first walking frame |
| `1` | Alternate idle stance | Idle alternates `0, 1` at 2 frames per second |
| `2` | Left step | Walking plays `0, 2, 3, 4` at 8 frames per second |
| `3` | Mid-stride | Third walking frame |
| `4` | Right step | Fourth walking frame |
| `5` | Offer a coin | Purchasing |
| `6` | Hold food to mouth | Eating |
| `7` | Sit or close eyes | Resting |

4. Import the PNG with **Texture Type → Default**. For pixel art, use **Filter Mode → Point**, **Compression → None** and disable mipmaps. Keep the imported dimensions intact. Click **Apply**.
5. Drag the whole texture into **Npc Agent → Sheet**. The agent cuts the eight frames automatically using a bottom-center pivot.
6. Set **Npc Agent → Pixels Per Unit**. Clear any state-specific **Frames** lists that should use the sheet. Preview all five states, then press **Play**.

### Option C. Replace only one animation

This example gives the NPC a four-frame walk while keeping the remaining poses from the sheet.

1. Prepare four **32 × 32** transparent PNGs named `Walk_0.png` through `Walk_3.png`. Import them as **Sprite (2D and UI) → Single** with **Bottom Center** pivots. Apply the same pixels per unit to all four.
2. If your frames are already in one **128 × 32** strip, import it as **Sprite (2D and UI) → Multiple** instead. In **Sprite Editor**, choose **Slice → Grid By Cell Size**, enter **32 × 32**, select **Bottom Center**, slice and apply. Expand the texture in the Project window to access its four sprites.
3. Select the NPC and expand **Npc Agent → Animations**. Open the element whose **Key** is exactly `Walking`. The initial array places it at **Element 1**.
4. Set **Frames Per Second** to `8` and **Frames → Size** to `4`. Drag the sprites in playback order into elements `0` through `3`. Keep the other slots unchanged.
5. Choose **Walking** under **Animation preview → State**. Four frames at 8 frames per second produce one loop every half second.
6. Switch the preview to **Purchasing**. The original coin pose should still appear. Save and test a patrol.

For a single purchase pose, follow the same steps with `Purchasing` and a **Frames** size of `1`. To undo an override, set its **Frames** size to `0`. An array containing an empty element can make the character disappear.

### Match the character size to the scene

Pixels per unit (PPU) determines how much space the artwork occupies. Divide the height of **one frame** in pixels by the desired height in Unity units.

| Example | Frame height | Desired height | PPU |
| --- | --- | --- | --- |
| A typical new 2D scene | 32 px | 1 unit | `32` |
| Higher-resolution art in that scene | 64 px | 1 unit | `64` |
| Willowbrook demo | 32 px | 32 units | `1` |
| Higher-resolution art in Willowbrook | 64 px | 32 units | `2` |

Set PPU on **Npc Agent** for the sheet and built-in placeholder. For imported Sprite frames, set it on the **texture importer**. If the character changes size between walking and buying, check both places.

### How the agent chooses a sprite

The agent checks these sources in order each time it draws a frame.

1. The first matching **Animations** key with a nonempty frame list. Names are case-sensitive. The list loops at its configured frame rate.
2. The assigned **Sheet**, using the table above. An unknown custom key uses the sheet's idle cycle.
3. With no sheet, the first sprite in a populated `Idle` slot stands in for missing states.
4. Otherwise, the sprite already assigned to the renderer at startup is used. If the renderer had no sprite, the built-in placeholder supplies the frames.

To keep the built-in walk and add your own idle pose, explicitly assign the placeholder texture to **Sheet**, then fill only the `Idle` slot. This keeps step 2 available for the other states.

## Test the states

An **action** is a request such as `Buy`. A **state** is the part of that action happening now. Use the exact state names below as animation keys. There is no separate `Patrol` animation slot.

| Action | Animation key | What to look for |
| --- | --- | --- |
| Wait | `Idle` | Stands still, including a one-second pause at a patrol stop |
| Patrol or travel to the shop | `Walking` | Moves along the connected route and flips when heading left |
| Buy at the shop | `Purchasing` | Trades for two seconds, then pays the price and receives one apple |
| Eat | `Eating` | After 1.6 seconds, consumes one apple and lowers hunger by 55 points, down to a minimum of zero |
| Rest | `Resting` | Stays in place for four seconds |
| Run a custom action | The key passed to `PlayAction` | Plays the named frames for the requested duration |

### Check the art separately from the transaction

1. Outside Play mode, select the NPC and change **Animation preview → State**. Check that every pose appears at the same scale and the feet stay aligned.
2. In Play mode, **Play selected animation for 2 seconds** interrupts the current action and plays the chosen pose on the NPC. Previewing `Purchasing` this way spends no coins and awards no apple.
3. To test a real purchase, issue **Buy apple** in Willowbrook or call `agent.Brain.Command(NpcAction.Buy)` in your game. Let the agent finish. Interrupting the trade before it completes cancels the exchange.

Changing **Frames Per Second** changes how quickly the pictures cycle. The action duration comes from the brain. A two-frame purchase animation can loop several times during one purchase.

### Verify the full loop in Willowbrook

1. Choose **Restart**, select **Pip** and switch **Auto** off before Pip shops. Keep the simulation running at **1×**. Starting values should be **12 coins and 0 apples**.
2. Choose **Buy apple**. Watch `Walking` change to `Purchasing` at the stall. Wait for **9 coins and 1 apple**.
3. Choose **Eat**. After the animation, expect **9 coins and 0 apples** and a lower hunger reading.
4. Choose **Rest**. The villager should sit for four seconds and return to idle.
5. Choose **Patrol**. The villager keeps following the route until interrupted. During a patrol, arriving at a stop earns one coin up to the demo limit of 12.
6. Turn **Auto** back on. At 65% hunger, a patrolling villager checks for food, buys an apple if needed and affordable, eats and resumes patrol. With Auto off, you control when shopping and eating happen.

The demo uses a rule-based state machine and Dijkstra's shortest-path algorithm. You can compare manual patrol with Auto by watching how long hunger stays above 65%. There is no training step or reward to configure.

## Add a custom action

Use a custom slot for a gesture such as waving, reading or fishing. This example creates a two-second wave you can trigger from the component menu.

1. Stop Play mode. In **Npc Agent → Animations**, increase the size from `5` to `6`. Expand the new element, change **Key** to `Wave` and replace any copied frames with your wave sprites. Set **Frames Per Second** to `6`.
2. Select **Wave** under **Animation preview** to check the order. Save the scene.
3. Create `Assets/VillagerCommands.cs` with the following contents. Attach the script to the **same GameObject** as `NpcAgent`.

```csharp
using Townfolk;
using UnityEngine;

[RequireComponent(typeof(NpcAgent))]
public class VillagerCommands : MonoBehaviour
{
    [ContextMenu("Wave for two seconds")]
    private void Wave()
    {
        if (!Application.isPlaying) return;
        var brain = GetComponent<NpcAgent>().Brain;
        if (brain != null) brain.PlayAction("Wave", 2);
    }

    [ContextMenu("Buy one apple")]
    private void Buy()
    {
        if (!Application.isPlaying) return;
        var brain = GetComponent<NpcAgent>().Brain;
        if (brain == null) return;
        brain.SetAutomatic(false);
        if (!brain.Command(NpcAction.Buy))
            Debug.Log("This villager needs more coins.");
    }
}
```

4. Press **Play**, wait for the scene to start and open the **⋮** menu on **Villager Commands**. Choose **Wave for two seconds**. The NPC should stop, wave and then follow its automatic routine or return to manual idle.
5. Choose **Buy one apple** from the same menu to test a real trade. This example turns off automatic decisions so you can inspect the purchase before the agent eats. In your own controller, call `brain.SetAutomatic(true)` to resume the routine.

A custom slot supplies the picture. Your game decides when to trigger it and what it means. For example, a fishing action can award a fish in **CustomCompleted** after checking that the completed key is `"Fish"`. An interrupted action never fires that callback.

### Useful hooks for game code

| API | When to use it |
| --- | --- |
| `brain.Command(NpcAction.Patrol)` | Start a looping patrol |
| `brain.Command(NpcAction.Eat)` | Eat an apple, returning `false` if the inventory is empty |
| `brain.Command(NpcAction.Rest)` | Trigger a timed rest |
| `brain.SetAutomatic(false)` | Interrupt the current action and wait for manual commands |
| `brain.StateChanged` and `brain.Activity` | Update a state label or activity log |
| `brain.Purchased` | React once the trade finishes and inventory has changed |
| `brain.CustomCompleted` | Apply the outcome of a finished custom action |

Read `agent.Brain` after the agent has initialized. Calling `agent.Restart()` creates a new brain, so attach event listeners again afterward.

## Troubleshooting

| Symptom | Check |
| --- | --- |
| I cannot drag a PNG into Character | Drag the SpriteRenderer component there. A full texture goes in **Sheet**, individual sprites in **Frames**. |
| The NPC glides without moving its feet | Check the exact key `Walking`. A single frame is a still pose. With no sheet, a populated `Idle` slot or an existing renderer sprite can replace the animated fallback. |
| My new sheet appears only for some actions | A matching **Frames** list overrides it. Set the relevant list size to zero. |
| I see “Use a row of eight square frames” | The imported width must equal eight times the height. Use separate Sprite frames for other layouts. |
| The character flickers or disappears | Fill every frame entry, check the renderer's sorting layer and ensure the camera covers the route. |
| The feet slide, jump or look blurry | Match pivots, foot placement and PPU across frames. Use Point filtering for pixel art. |
| The agent ignores my profile edits | A nonnegative **Map Profile** selects the route's villager array. Use `-1` for local settings. A route's **Configuration** file overrides its Inspector settings. |
| Patrol fails on startup | Assign **Route**. Check that the spawn, shop and patrol indices exist, every link has a return link and all stops are reachable. |
| My changes disappeared | Exit Play mode before assigning assets. Save the scene or prefab. Browser sprite changes are temporary. |

In Willowbrook, check the character **on the map** when testing overrides. The Unity demo portrait displays the first cell of the assigned sheet. The browser portrait displays the first idle frame.

For package-only setup and code examples, see the [Unity package README](Packages/com.reinforce.townfolk2d/README.md).

## Development

The [village configuration](Assets/Resources/Willow/VillageConfig.json) holds waypoints, links, shop settings and agent profiles. Unity runs the C# brain. The browser uses a separate JavaScript implementation and the same art and configuration. The timeline comparison checks both implementations.

Run these commands from this folder with Node.js 18 or newer.

```sh
node Tools/pack.cjs
node Tests/preview.cjs
```

The first command refreshes the browser data after configuration changes and creates a portable, single-file preview at `Builds/Townfolk.html`. The second exercises buying, cancellation, hunger, manual control, automatic behavior and scene references. To redraw the artwork, run `python Tools/art.py` with Pillow installed before packing.

On Windows, the verification script uses the installed Editor assemblies, .NET SDK and Node.js. Adjust the Editor path for your machine.

```powershell
./Tools/verify.ps1 -Editor 'C:\unity\6000.3.10f1\Editor\Unity.exe'
```

This compiles the runtime, Inspector and scene scripts, runs C# tests and compares each agent with the browser simulation once per second for two minutes. It does not launch Play mode.

The code and original pixel art in this directory are available under the [MIT License](LICENSE).
