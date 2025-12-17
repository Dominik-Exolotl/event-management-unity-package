# Event System Demonstration: The Pasture

This scene serves as a technical demonstration of the **Unity Behavior Event System**. It simulates a small ecosystem containing a herd of sheep, a wolf, and a player to showcase how the system handles event orchestration, priority overrides, and complex NPC interactions.

## Scene Overview

The scene consists of several key components interacting via the Event Manager:
* **NPCs:** A herd of sheep (some unique, some generic), rams, and a wolf.
* **Player:** A simple controllable character with primitive movement.
* **Environment:** A pasture with a shelter structure and dynamic ground coloring.
* **System:** An `EventManager` handling logic cycles and multiple `Event` prefabs.

## Controls

* **W / A / S / D:** Move the Player.
* **L:** Force trigger the **Secret Event**.
* **K:** Force end the **Secret Event**.
* **P:** Force trigger the **Spawning Wolf Attack**.
* **R:** Force trigger the **Rain Event**.
* **Alt + F4:** Close the game.

---

## Demonstrated Events

The demo showcases eight distinct events, sorted here by **Priority** (High to Low). This demonstrates how high-priority events (like a predator attack) can interrupt lower-priority behaviors (like grazing or socializing).

### 1. Secret Event (Ritual)
* **Priority:** 11 (Highest) 
* **Trigger:** Pressing **'L'** or triggered by random low chance.
* **Participants:** All 8 Sheep.
* **Description:** A global event where all sheep ignore their current needs and surroundings to form a circle. Each of the 8 sheep has a unique position and behavior assigned for this event.
* **Ending:** The event ends after a set time or if the player presses **'K'**.

### 2. Wolf Attack
* **Priority:** 10 
* **Trigger:** Automatically occurs when the Wolf NPC "smells" a sheep (enters a specific distance).
* **Participants:** Wolf, Sheep, Rams.
* **Description:** The Wolf attempts to hunt the sheep. If the Wolf touches a sheep, the sheep is instantly killed (deleted). Simultaneously, the Rams in the herd attempt to hunt the Wolf to protect the flock.
* **Ending:** The event ends if the Rams successfully catch the Wolf.

### 3. Spawning Wolf Attack
* **Priority:** 9 
* **Trigger:** Pressing **'P'** or triggered by random chance via the Manager.
* **Participants:** A newly spawned Wolf instance.
* **Description:** This event demonstrates the `SpawnerEvent` capability. It spawns a new Wolf object into the scene hierarchy. Once spawned, this Wolf behaves identically to the wolf in the standard attack event. The event logic relies on the existence of this specific spawned agent.

### 4. Sheep Escape
* **Priority:** 5 
* **Trigger:** Random decision by **Sheep #3** if it dislikes the environment.
* **Participants:** Sheep #3 and 2 other random Sheep (Generic NPCs).
* **Description:** Sheep #3 decides to leave and recruits two nearby generic sheep to join it.
* **Technical Note:** This event demonstrates behavior that **cannot be queued**. If the escape is interrupted by a higher priority event (like a Wolf Attack or Rain), the sheep will revert to normal behavior and will *not* attempt to finish escaping later.

### 5. Rain Event
* **Priority:** 4 
* **Trigger:** Random request by the Event Manager.
* **Participants:** All Sheep (Global).
* **Description:** The environment changes visual state (ground darkens) via event effects. All sheep interrupt their grazing to run into the shelter. They remain there until the timer expires, the rain stops, and the ground color is restored.

### 6. Player Encounter
* **Priority:** 3 
* **Trigger:** Player proximity to the herd.
* **Participants:** Any Sheep near the player.
* **Description:** If the player gets close, sheep will notice them and follow them. The interest lasts for 50 seconds, after which the sheep get bored and return to lower-priority behaviors like grazing.

### 7. Sheep Courtship
* **Priority:** 0 (Lowest) 
* **Trigger:** Random chance when a Sheep and Ram are in close proximity.
* **Participants:** Two specific sheep (Opposite sex).
* **Description:** A social interaction event where one sheep requests courtship and a partner is selected based on distance. The two approach each other. This demonstrates low-priority "ambient" behavior that is easily interrupted.

### 8. Fully Generic Sheep Courtship
* **Priority:** 0 
* **Trigger:** Similar to standard courtship.
* **Participants:** Two specific sheep.
* **Description:** Visually identical to the standard courtship, but implemented specifically for **non-default behavior trees**. It exists to demonstrate that the system can handle identical logical problems via different implementation strategies (Generic vs. Specific).