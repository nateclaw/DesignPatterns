# DesignPatterns
Assignment 3 - Beginning Design Patterns in Unreal
## Details:
For this assignment, you will be expanding your collection game. The focus will be on making the game using solid design patterns (and C++).

## Goals:

After completing the project, students should be able to:

+ Create new object types that can be added to the world.
+ Separate functionality into classes for the frontend and backend.
+ Utilize the observer pattern to communicate between objects in the game.

## Overview:

In this assignment, you will be adding to your world from the last assignment to add more functionality. As part of this, you will be creating objects to collect and implementing them in C++. You will be using good design patterns (MVC, Observer, Dependency Injection, etc.) in the process.

## Project Specifications:

### Important Note: Almost all of the work done in this assignment should be done in C++.

You will be creating a minimum of 5 different C++ classes/structs. More details are below, but you will need to have a class for:
+ The collectible’s model (data for the collected item)
+ The collectible’s view (what will be displayed in world)
+ The character’s inventory (a way to hold several instances of the collectible’s model)
+ The character’s model (this will just be modified to include the inventory)
+ The character’s view (how the character will be displayed in the world)

Note that these classes are separate from (and a base for) the blueprint objects of the collectible and the character created in the previous assignment.

### <ins>Collectible</ins>:

Create two C++ classes to act as the backend to the collectible game object. (The object that will be collected as the player touches it.) One class will store the values of the object to be collected (the model) and the other will implement more of the visual representation of the object (the view).

#### <ins>Collectible Model</ins>:
Create a class or struct to hold the data for the collectible (the model). Make sure that the class is marked with UCLASS or USTRUCT, as appropriate. You will want to be able to modify this in the engine.

The class will need to store at least:
+ A type (use an FName)
+ A value (an int32 is fine)
+ An id (an int32 is also fine here)

You are, however, not limited to just those. When adding collectibles to the world, make the ids unique.

This should be a very simple class.

#### <ins>Collectible View</ins>:
Create a C++ class as the parent class for your collectible blueprint object (the view). This class should have a variable that stores the model (the last C++ class you created). Make sure it can be changed in the editor so it will be easier to modify as you add them to the world.

Modify the view C++ class to add a collider. When the player enters the collider, the collectible’s model value should be added to the player’s inventory (see below) and then the collectible should be destroyed. (You may need to explicitly destroy the collectible’s static mesh and collider). (You will want to build most of the character classes first before you try to finish implementing this.)

Put a few of these collectible items around your world where the player will have to find them.

### <ins>Character</ins>:

Create 3 C++ classes to act as the backend for the character. One class will act as the inventory for the character, another will be the character’s model and the final class will be an implementation of the character’s view.

#### <ins>Inventory (Part of the Character's Model)</ins>
Create a class to hold the player’s inventory. It is recommended that this inherit from UObject. The class will need to store multiple values of your collectible data (the C++ class for the collectible’s model that you just created). A TArray type would be useful for this.

Provide functions to:

+ Add elements
+ Access elements
+ Get the number of elements
+ Remove all elements

It is recommended that the class and functions would be available in blueprints.

This should be a relatively simple class.

Add a delegate to the inventory class. It is suggested that it be a dynamic multicast delegate that, at least, takes an int as a parameter (the number of objects in the inventory). You can have other parameters, as desired.

Create a variable for the delegate in the inventory class. When something is added or removed from the inventory, broadcast the change.

#### <ins>PlayerState (Character Model)</ins>
+ Create a class for the character’s model. It should inherit from APlayerState. Modify the GameMode class to look up your new class and use that to update the PlayerStateClass variable.

Modify this class to have a pointer to the inventory class. Make sure to create the inventory class in the constructor. (Using NewObject would be appropriate when creating the inventory.) Create a function to provide access to the inventory.

This will be a very simple class.

#### <ins>Character View</ins>
Create a C++ class for your character. Depending on how you set up your project, you may already have one. If not, reparent your character’s blueprint.

Add a function that accesses the player’s state and gets the inventory. Return that inventory. (This is just to make accessing the inventory more convenient.)

Create a function/blueprint that you can add to the delegate in the inventory class. Have it display a message (to the log or the screen) indicating the number of collectibles collected. (This could also be done as part of the collection area [see below]).

If done with blueprints, you will need to create a custom event and then get the player character to get the inventory so that you can bind the custom event to the delegate. When that custom event happens, you can use Print String to display the message. This could be in the level blueprint.

You could also use the delegate’s AddUniqueDynamic method to add a C++ method to print to the log.

### <ins>Collection Area</ins>
Modify your world to add functionality to the area where the collected items will be deposited (from the last assignment).

Add a collider. If the player enters the area and has all of the collectibles, empty the player’s collectibles and print a message that says the player has deposited them. This could be to the log or as a message displayed on the screen (through blueprints).

This part could be done with blueprints, if desired.

