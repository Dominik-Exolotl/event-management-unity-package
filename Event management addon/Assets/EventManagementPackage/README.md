# Unity Behavior Event System

A dynamic event orchestration system built on top of the **Unity.Behavior** package. This package allows NPCs to request, participate in, and manage complex gameplay events through a centralized priority-based manager.

## Features
* **Centralized Event Manager:** Handles concurrency, priority, and instantiation of game events.
* **Behavior Graph Integration:** NPCs request events directly from their Unity Behavior Graphs using custom Actions.
* **Dynamic Roles:** Assign specific NPCs to events based on logic predicates (e.g., "Find nearest valid target").
* **Queue System:** Events can be queued, postponed, or interrupted based on priority.
* **Spawning Support:** Support for events that spawn new actors into the scene.

## Prerequisites
* **Unity 6** (or compatible version)
* **Unity.Behavior** package installed.

---

## Setup Guide

### 1. The Event Manager
The core of the system requires a manager to exist in the scene to handle requests and logic cycles.

1. Create an empty GameObject in your scene.
2. Name it `EventManager`.
3. Add the `EventManager` component.
4. Configure `Handled NPCs` to register NPCs (unregistered NPCs are not considered to be a part of the system by the manager).
**Note:** There can be more than one manager at a time, but they cannot share NPCs.

### 2. Setting up NPCs
For an NPC to participate in this system, it needs to be able to communicate with the manager and execute behavior trees.

1. Select your NPC GameObject (or Prefab).
2. Add the **Unity.Behavior** `BehaviorGraphAgent` component.
3. Add the `NPCScript` component.
   * **Note:** The `NPCScript` acts as the bridge between the Behavior Graph and the Event Manager. It manages the NPC's "Behavior Queue" (adding tasks and resuming previous tasks).

### 3. Creating Event Prefabs
Events in this system are GameObjects that are instantiated when a request is approved. It is advised to create them as GameObjects in the scene, not prefabs (BehaviorGraphs don't behave that unintuitively this way).

1. Create a new GameObject.
2. Add one of the Event components depending on your needs:
   * **BaseEvent:** Standard event involving existing NPCs in the scene.
   * **GenericEvent:** An event specifying NPCs to be picked via predicates.
   * **SpawnerEvent:** An event that spawns new entities (e.g., a raid or reinforcement).
   * **GenericAndSpawnerEvent:** Combines both functionalities.
3. **Configure the Event:**
   * **Priority:** Used to discern whether this event should be started and to order NPCs' behavior queue.
   * **Can Be Postponed:** If checked, this event stays requested after not being started.
   * **Can Queue Behavior:** If checked, NPCs will be able to return to this behavior after doing something else.
   * **PredicateScripts:** Drag and drop `PredicateScript` components here to define:
     * *Start Predicate:* Conditions required to launch.
     * *End Predicate:* Conditions required to finish.
     * *Denial Predicate:* Conditions that cause immediate rejection.
   * **List parameters:**
     * *NPC Names:* Pseudonyms for NPC used within the event
     * *NPC GOs:* Actual GameObjects of the NPCs within the scene. Keep null if they are to be picked (generic) or spawned (spawner).
     * *NPC Behavior Trees:* Behavior to be assigned to NPCs when event starts running.
     * *Essential NPCs:* Specify without which NPCs the event should run.
     * *Event Effects:* MonoBehavior scripts to be run alongside the event.
     * *Predicates:* Only in generic events, used to specify conditions to pick NPCs under.
     * *Unspawned NPCs:* Hidden NPC which are to be unhidden (*spawned*) during the event.

---

## Usage

### Requesting Events (Unity Behavior Graph)
NPCs request events using the custom Action node provided by the package.

1. Open the **Behavior Graph** for your NPC.
2. Add the **Request Event** node (Category: `Action`).
3. **Configuration:**
   * **Self:** The NPC GameObject (usually `Self`).
   * **EventRequest:** Assign the **Event GameObject** you created in the previous step.
4. When this node is triggered, the `EventManager` will evaluate the request against current priorities and predicates.

## Scripting API Overview

### Custom Predicates
- To create custom logic for starting/stopping events, inherit from `PredicateScript`
- To create custom logic for the picking of generic NPCs, inherit from `NPCPredicateScript`
- To create custom effects to run during the event, use Start() + OnDisable() or Update() in a `MonoBehavior`