# Topdown Game
#### Created with Unity 6 & C# v9
#### Sprites made by Maeve Devs - [Itch.io page](https://maevedevs.itch.io/farm-rpg)

## Introduction

This is a hobby project serving two purposes: learning to build scalable codebases and having fun with game development. The project is still under development, the focus therefore lies on building systems rather than content. <br/>
Some architectural highlights are data-driven progression, an A* pathfinding system and data-driven action controllers for entities.

There is a small playable demo of an older version available under Releases. This readme highlights some of the content actively being worked on.

> [!NOTE]
> _This repo does not contain the full game._

## Character Customisation
A custom character customisation system, tailor-made for sprite animations. For my use case, Unity's built-in system required too much manual work: referencing each sprite for every animation and appearance.

![Customisation sprites GIF](./Resources/CharacterCustomization.gif)

More customisation on the way!
> The [CustomisationController](/Scripts/EntitySystem/Entities/CustomizationController.cs) contains a minimal overview of how data-driven appearance visualisation is implemented.

## Quests
A whole heap of quest givers available with many quest types. Not only do these help you get started, the grumps behind them might help you out in the future...

![Questgiver GIF](./Resources/BillyQuest.gif)

> [The progression directory](/Scripts/Progression) shows how this data-driven progression system is implemented. <br/>
> New quests can be added from the Unity editor without ever touching the codebase.

## Jobs
Various available activities for you to enjoy. A worker system is in the works. Helping people out might just let you recruit them to elevate your business.

![Jobs GIF](./Resources/Jobs.gif)

> [The action system](/Scripts/EntitySystem/ActionSystem/CharacterAction.cs) shows how data-driven actions are executed (displaying to the screen simply reacts to this data.) <br/>
> Pathfinding has just been added using the A* system. The [Dog controller](/Scripts/EntitySystem/Entities/Dog.cs) shows how easy it is to add this system to entities, both humans and animals alike. <br/>
> Task system for NPCs coming soon!

## Roadmap
Where does this all lead? What is the point of it all? This is still being worked out, though there is definitely a plan behind the madness. These are some of the key things being worked on right now:
1. Worker system
    - NPCs are already able to perform small tasks. This will be vastly expanded so they can not only show you how to do things, but work autonomously under your command.
2. Combat
    - Although the aim is not to make this a survival/hardcore type game, there will be some forces trying to mess with your cosiness throughout the journey. Don't worry though, with the right companions (humans or otherwise) and some planning, the comfort of your home shall prevail.
3. Buildings and workshops
   - Expand your home with decorations, stables, farmhouses, bakeries, blacksmiths, windmills, ...
   - There will be more. 
4. Evil
   - Something will be lurking in the niceness of your greenery, be aware...