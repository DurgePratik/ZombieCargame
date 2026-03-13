# Zombie Car Game – Unity Technical Test

## Overview

This project is a **top-down mobile car game developed in Unity** where the player drives a car and attempts to hit as many zombies as possible within a countdown timer.

The objective is to demonstrate the ability to:

* Integrate third-party Unity assets
* Adapt control systems for mobile gameplay
* Implement physics-based character reactions
* Build a complete playable gameplay loop

The player controls the car using **swipe gestures** to steer left or right while the car automatically moves forward. When the car collides with zombies, they react using **ragdoll physics** and the score increases.

The game is designed for **Android mobile devices in portrait orientation** with a **top-down orthographic camera view**.

---

## Platform

Android (Portrait Mode)

---

## View

Top-Down Orthographic Camera

The camera is positioned above the car and follows the vehicle smoothly while maintaining an orthographic projection. This removes perspective distortion and keeps object sizes consistent, which is common in top-down mobile games.

---

## Target Performance

The game runs at **greater than 58 FPS**, ensuring smooth gameplay performance on mobile devices.

An FPS counter has been implemented to monitor performance during gameplay.

---

## Core Requirements Implemented

### 1. Car Controller Integration & Adaptation

The project integrates the **Prometeo Car Controller** from the Unity Asset Store.

Asset used:
https://assetstore.unity.com/packages/tools/physics/prometeo-car-controller-209444

The default keyboard input system was modified to support **mobile swipe controls**.

Controller behaviour:

* The car automatically moves forward on mobile devices
* Steering is controlled by swipe gestures
* Keyboard controls still work in the editor for testing

---

### 2. Swipe Gesture Steering

A custom swipe input system was implemented to mimic the steering behaviour of the reference game **Hot Slide**.

#### How it works

The script detects horizontal movement of the player’s finger or mouse drag and converts it into a steering value.

Key components:

**SwipeSteering.cs**
Handles swipe detection and calculates steering direction.

**SwipeCarAdapter.cs**
Connects swipe input with the Prometeo car controller.

Behaviour:

* Swipe left → Turn left
* Swipe right → Turn right
* No swipe → Reset steering angle

---

### 3. Top-Down Camera System

A follow camera system was implemented to keep the camera focused on the car.

Features:

* Smooth camera follow
* Orthographic projection
* Optimized for portrait aspect ratio

Script used:

**FollowCarCamera.cs**

The camera maintains a constant offset above the car and smoothly interpolates position to create stable tracking.

---

### 4. Zombie Spawning System

Zombies are spawned dynamically during gameplay using a spawner system.

Features:

* Zombies spawn at random positions
* Continuous spawning during gameplay
* Prevents the scene from becoming empty

Script used:

**ZombieSpawner.cs**

---

### 5. Physics-Driven Zombie Reaction (Ragdoll)

When the car collides with a zombie, the zombie reacts using **ragdoll physics**.

Implementation:

* Zombies contain rigidbody components
* Colliders detect collision with the car
* Physics forces simulate natural reactions

This provides a more realistic interaction compared to simple animations.

---

### 6. Scoring System

The player receives **one point for every zombie hit**.

Features:

* Real-time score updates
* Score displayed in UI
* Final score shown in Game Over screen

Script used:

**GameManager.cs**

---

### 7. Countdown Timer

The game runs on a **60-second countdown timer**.

Features:

* Timer displayed in UI
* Counts down every frame
* Game ends automatically when timer reaches zero

---

### 8. Game Over System

When the timer reaches zero:

* The game stops
* A **Game Over panel** appears
* Final score is displayed
* Player can restart the game

---

### 9. Restart Mechanism

The restart button reloads the scene and resets all gameplay values.

Function used:

```csharp
SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
```

This resets:

* Score
* Timer
* Zombie spawns
* Player state

---

### 10. UI System

The game UI includes the following elements:

* Score Counter
* Timer
* FPS Counter
* Game Over Panel
* Restart Button

The UI is implemented using **Unity Canvas with Screen Space - Overlay** mode and **TextMeshPro** for text rendering to ensure clear and scalable UI across different screen sizes.

---

## Controls

### Mobile Controls

* Swipe left → Turn car left
* Swipe right → Turn car right
* The car moves forward automatically

### Editor Controls (Testing)

* **W** → Move forward
* **S** → Reverse
* **Mouse drag** → Steering

---

## Project Architecture

### Main Scripts

**GameManager.cs**
Handles the main gameplay logic including score management, timer countdown, game over state, and scene restart functionality.

**SwipeSteering.cs**
Detects swipe gestures from the player and converts them into steering input values.

**SwipeCarAdapter.cs**
Acts as a bridge between the swipe input system and the Prometeo car controller, allowing the car to move forward automatically while steering using swipe gestures.

**FollowCarCamera.cs**
Implements smooth camera tracking to keep the car centered while maintaining a top-down orthographic view.

**ZombieSpawner.cs**
Manages the spawning of zombies in the environment to ensure continuous gameplay.

**PrometeoCarController.cs**
A third-party car physics controller used to simulate realistic vehicle movement and physics interactions.

---

## Performance Optimization

To maintain stable performance on mobile devices, the following optimizations were implemented:

* Minimal scene complexity
* Optimized physics interactions
* Orthographic camera for stable rendering
* FPS monitoring system

During testing, the game consistently runs **above 58 FPS**, meeting the assignment performance requirement.

---

## How to Run the Project

1. Open the project in **Unity**
2. Load the main scene
3. Build the project for Android
4. Install the generated **APK file** on an Android device

---

## Gameplay Objective

The objective of the game is to drive the car and hit as many zombies as possible before the countdown timer reaches zero.

---

## GitHub Repository

This repository contains the full Unity project including:

* Scripts
* Assets
* Scene files
* Project configuration

The project can be opened directly in Unity for testing or further development.

---

## Conclusion

This project demonstrates several core Unity development concepts including:

* Unity physics integration
* Mobile gesture controls
* Third-party asset integration
* Game state management
* UI system implementation
* Mobile performance optimization

The result is a functional **top-down mobile game prototype** built according to the assignment requirements.
