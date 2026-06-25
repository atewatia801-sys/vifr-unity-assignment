# Unity Interaction Assignment

This project was created as part of the Unity Developer Internship assignment.

The goal was to build a simple interaction system where the player identifies the correct object by looking at it. While the gameplay is simple, I focused on keeping the project organized so it would be easier to extend later.

## Unity Version

* Unity 2022.3 LTS
* Built-in Render Pipeline

## Features

* Three colored cubes are placed in the scene.
* One cube is selected randomly when the game starts.
* Looking at the correct cube changes its color to white.
* Looking at a wrong cube briefly changes its color to red before returning to its original color.
* A UI message is shown after every interaction.
* Different sound effects are played for correct and wrong interactions.
* Once the correct cube is found, it cannot be interacted with again.

## Project Structure

I separated the project into different folders so that related scripts stay together.

* **Managers** – Handles game flow, UI and audio.
* **Player** – Handles player interaction using raycasting.
* **Interactable** – Contains scripts for objects that the player can interact with.
* **Interfaces** – Contains the common interaction interface.

## Design Choices

Instead of putting everything in one script, I separated the interaction, UI and audio logic into different scripts. This made the project easier to manage while developing.

I also used an interface for interactable objects so that adding new object types later would require very few changes to the existing code.

## Controls

Simply look at the cubes.

No keyboard input is required to interact.

## Things I would improve

If I had more time, I would probably add more interactable objects to better demonstrate the interaction system. I would also improve the visuals, add smoother UI animations and make some gameplay values configurable from the Inspector instead of keeping them fixed.

Thank you for taking the time to review my submission.
