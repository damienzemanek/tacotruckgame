# GDIM32-Final
<hr>

## Check-In Milestone 1 - Nov 5
### Group Report
Put your group check-in Devlog here.
- Breakpoints Usage: When I (Damien) was refactoring the `Interactor` to work with the `Pickup` script I was running into a `NullReferenceException,` Originally I had though the NRE was caused by something I did to the `InteractEventCtx`. I used Breakpoints to debug specifically the `InteractEventCtx`'s member variables right before the `OnGrab` event invoke. (This was before Pub/Sub implementation). I was able to use Breakpoints to identify that all 3 member variables were `null` at this state. This informed me that the error was further up the stack trace and I had to go further toward the source. I stack traced the error all the way back into Unity and found that it was an unassigned refernce in the `Pickup` that I needed to assign which was causing the error. I chose this tool because I needed to identify the state of the member variables to determine how the `null` was propagating through the stack trace. The breakpoints helped me acheive this. After identifying what was `null`, I could narrow my search up the stack trace and eliminate more potential candidates for debugging purposes.

### Damien Zemanek
10/5/2026
What I contributed to the project at this stage: 
- `Interactable`: this script is a context based subscription holder that is lightly coupled to `Interactor`. Meaning its only logical use case is tied to `Interactor`. I designed `Interactable` so that changes to `Interactor` do not propagate tech-debt into `Interactable` due to `Interactable` being transiently event based and holding no `Interactor` logic. I accomplished this by using a form of Inversion Of Control called Dependency Injection. Normal dependency Injection injects the dependency to be stored on the dependent, however I inject the dependency into the context layer to be used by subscriber event definitions. This is where my Pub/Sub custom system comes in which supports transient context injection into subscribers. Which is specifically made for use cases like this. `Interactable` is tightly coupled to `Grabber` because grabbing only happens due to logic executed in `Interactor` There is no other logic that is executed using only a Rigidbody parameter outside of `Grabber` meaning I do not need to design unique outputs for Interaction besides the InteractionEventCtx
- `Grabber`: Grabber is a `FixedJoint` mutator that is injected with a Rigidbody from a reference holder that it 'grabs' onto by changing a `FixedJoint`s connectedBody variable. Every time the public business logic `StopGrab` is executed the `FixedJoint` null's its connected body. And when the Monobehaviour physics override `OnJointBreak()` occurs, the `Grabber` re-adds the `FixedJoint` because `FixedJoint`s remove themselves when they break.
- `PlayerController`: this script adds the functionality of WASD movement and Mouse Look w/ 90 -90 Y pitch and 360 degree seamless yaw. The MouseLook uses my own premade MouseLook from my `EMILTools` library in my `EMILTools.Extension` namespace called `MouseLookEX`. Where the body rotates laterally only and the head rotates vertically only. The WASD movement utilizes the `CharacterController` to quickly and simply move.
- `PickupSO`: this script is a ScriptableObject contains configuration data for Pickups. Most pertinent of the `PickupSO`'s member's are `pickupPrompt` as that is used by the `Interactor` and `InteractorEventCtx` The reason why I designed it this way is that `Interactor` doesn't have to rely on a specific `InteractableSO` and rather can use a string to get the prompt. And however the `Interactable` wants to give that string to the `Interactor` is up to it. The effect of this is that this decouples sending SO data to the `InteractorEventCtx`, giving it only what it needs, which is the prompt text.
- `CookwareSO`: currently only contains the `cookwarePrompt` string, continues de-coupled data to pass onto the `Interactor`
- `IngredientCombinationDb`: this is a ScriptableObject that contains a nested class serving as a storage data-type called `IngredientCombinationResult`. The databse contains a List of these combinations that when accessed through `TryGetResult()` outputs using the `out` keyword the outcome `PickupSO`
- `Ingredient`: this script is a collision detector for cross-ingredient collision detections. When an Ingredient collides with another it will check it against the `IngredientCombinationDb` for a potential result. If one is found, it optionally consumes both `Ingredients`. I designed it to allow for some ingredients to not be consumed when used. Like say a knife is used with a Tomato to make Pico, the knife obviously wouldn't be obliterated into the void. It would be optionally, not consumed. The outcome is Instantiated at the midpoint between the two ingredients that collided. There was an issue with having both ingredients call Destroy on eachother and themselves, which would be 4 Destroy calls on 2 objects. So I created a flag bool to mark if the outcome has been determined yet called `outcomeDetermined`, if true on both objects they have already had Destroy() called on them, so it exits early.
- `OrderTracker`: this script is a psuedo game manager that I made before having the customers because I can forsee how their state overall will be tracked to complete the level. This also gave me an oppertunity to give Logan some work. His initial iteration on the foreach he did not implement the if check, after a round of crit he implemented it properly.
- `Cookware` this script is an `abstract` stateful `Interactable` child class that contains direct coupling with its own progress bar. It also contains an outcome position to create the outcome each cookware will have. And of course its own configuration using `CookwareSO`. This script mainly serves as a base for children of itself to override `ProduceOutcome()`
- `MeatGrinder`: overrides `Cookware` to be a held down mouse event. Configured in the Inspector
- `Stove` overrides `Cookware` to be a start and stop mouse event with potential for burning an item. This introduces some time-management gameplay

My proposal has been utilized so far to help me reference what I need to do so I dont have to memorize too many things and I can focus on programming the systems.

Reflection Q Responses:
- Our project proposal was very detailed and served as a good baseline, but pretty soon after I made significant changes that made it out of date. I ended of modyfing the structure of the abstracts to remove uneccessary stuff and centralize more. For example `IInteractable` was changed to `abstract Interactable` which inherits from Monobehaviour. I needed to store the subscriber members directly on the interactable so I opted to not use the `interface` and start using a class. The reason I did this is because it started to hold "state." in the `subscribers`. And the "state" of the subscribers is transient in this case due to being able to unsubscribe and subscribe. Therefore when I saw transient state potentially living on an `interface` I knew this would violate the purpose of `interfaces` in general and make it hard to work with it. I know from experience that alot can be done with the tools I have in scripting, but trying to make certain tools do a job not meant for them will complicate the implementation to a high degree.
- Our tool-load is basically the same, but I have started to use my custom Pub/Sub system in my custom C# Library called `EMILTools`. It allows me to get around delegates being immutable and acting like valuetypes when I change them. That way I can unsubscribe to an eventhandler inside subscriber's event call which will modify the original location. This would be impossible with regular delegate types. I needed to do this for part of the `CookwareIngredientCombinationLoc` implementation's `OnHasAllIngredients` in order to alert the `Cookware` that it can be used.

### Logan Kane

As of 10/30/2026 I have contributed to the project in several ways, including but not limited to: Editing the Trello, Forming half-to-most-of the documentation necessary to start the project, Making a basic UI,  Programming the base of the interaction system (with Damien’s help) and contributed to the overall vision of the game. I feel the Proposal documentation was extremely helpful in getting my ideas down for the project. Without it, I would have needed a lot more time to think and iterate, this same principle goes for Trello and Github, due to their inherent utility for project management. As for how the game is built, the overall structure of the game has changed more in line with scalability, rather than the overall scope or mechanics of the game. The scalability is certainly a problem due to my limited knowledge and experience with coding, however, I am taking steps to rectify this issue with the help of my partner Damien. We have not imported any assets into our projects at this time, due to us wanting to work on the overall scope of the project and the code/mechanics first, before we move to the detailed work of art and making the game look pretty. This is not to say that we intend to leave the game a blank slate in the future, coding is simply a main priority at this time over art, given the subject of the class. We used scriptable objects for the different types of interactables, including the pickup items, which are polymorphed into their respective food items in the game. These food items will be combined with each other to make a new item, in which case we (assuming Damien and I are on the same page here) would simply just make a new item ID for that combination. As of now, we only have one-to-a-handful of items, however, we are continuing to expand and fulfill our scope from our proposal documentation.


<hr>

## Check-In Milestone 2 - Nov 26
### Group Report
Prompts for Milestone 2: Group

TEAM DEVLOG (Logan’s Part):

Prompt 1:
As stated prior, the project is a little behind at the moment, not for lack of trying. Some of the tasks that Damien assigns are rather nebulous in explanation, which doesn’t help with clear communication, however I have noticed his progress in that regard, which I applaud him for. I think the biggest part of the scope would be to eliminate as much “clutter” or “ fluff” as possible and only focus on making what is essentially a vertical slice of the game. It’s not really a matter of needing to work harder per-say, but it is a matter of delegating tasks that both of us can communicate with each other on, rather than just leaving a task exclusively to one person. Asking for help is important in almost every industry, after all.


Prompt 2:

The scriptable objects we use are the pickup objects that we have littered around the play area, and the cookware itself. These allow us to make progress on different combinations, as well as different objectives much faster than if we hard-coded them. In other words, it’s much more scalable. For example, the stove only works with the ground meat scriptable object, otherwise, the cooking process will fail.
Also, customers and IngredientCombinationDb both use SO's. These will be used to quickly create content through the variability associated with tweaking values to compose variety in similarly systemized components. This allows me to create diverse arrangements of slightly altered items in order to gameplay in different axis like pacing, associated linear steps, and, thought processes of the player. `IngredientCombinationDb` stores combinations of items that when placed and collided with another produce a different item with the option to preserve one, both ore none of the items invovled in the combination. This is iterative because I could extend the behaviour fairly easiely to other items just by adding their referencfes to the DB and assigning an outcome. For Instance a Spoon + Cream Cheese could = Spoonful of creamcheese very easily with no alterations to the codebase. 
Also for Customers I can easily associate an outcome pickup with them that they order and have their configurations propagate to the objectives in the `OrderTracker`'s check for correct items just from the SO inputs.


### Damien Zemanek

Prompt 1:
What I contributed:
- Cookware Traits: I abstracted out cookware stats into a composable system. For instance instead of having Meat coupled with its cookability mutation affordance, Meat is composed with the Cookware Trait of `Cookable` that way I can easier-ly compose future cookware interactions with certain Ingredients
- Pickup Changes: I changed `Grabber` to utilize a `Vector3.SmoothDamp` solution rather than a join based solution for holding objects. This was altered because of Playtester feedback as playtested said the Joint way felt too restrictive and finicky. I playtested this new `SmoothDamp` based solution and It already was feeling much better to playtesters.
- Customer Initial Blockout: I started the `Cusomter.cs` script to manage individual customer's and their orders. This is hooked up to the `OrderTracker` as `Customers` will pull their configuration from their `SO` but their state from the `OrderTracker`. Basicaly `Cusotmer` serves as a state-based instance middleman for Orders, which are tied to the `OrderTracker`
- Bell: I changed the ordering system that spawns the Customers to be bell based. Where the player must click a Bell to spawn the Customer. Rather than the customer auto spawning on startup. This change was made due to playtesting observations as playtesters continually missed the fact that there was even a customer present and clickable.
What I need to Prioritize the rest of the quarter:
- The Random Arrangement of the Cookware placements + I will likely add some sort of Combiner table to put more than 2 ingredients together (different form simple 1 to 1 combinations) 
- I will arrangeize the: Stove, Meat Grinder, Fridge (Spawning Perishables), (Cupboard (spawning non perishables)), Trash can, Knifes Holder for the arranger to arrange. This should take around a week of time

Prompt 2:
Reflection on my Ability to estimate how long it takes to complete programming tasks and How I plan to improve this skill: I'd say I'm pretty accurate when it comes to my estimations. The only thing that really ever extends my time is pivoting on my goals or creating abstractions that requiring refactoring multiple systems for internal re-use. I do like pivoting alot or adding flare when I can and that is usually the thing that extends my time estimates. Based on my last month of work, and on in-class activity devlogs form week 8 until now my estimates have been pretty accurate if not faster due to me being able to knock out certain things fairly quickly by just hunkering down for some amount of consecutive hours. For instance after the Playtest I knew I needed to alter the Pickup system. I estimated it would take the entire class time and it did. I was even done alittle early so I started working on something else in the project afterword. Some ideas to improve my estimation abilities could be marking down my task velocity. In Dev Team class one of our teachers went over tracking team velocity to help with workload estimates. I think a good way to improve would be to apply this to just myself to garner insight into my own speed on certain tasks over time.


### Logan Kane
Prompts for Milestone 2: Individual


Prompt 1:
I wrote several scripts including but not limited to: The Custom UI scripts, The trash Can functionality and prefab and The Cookbook UI and scripts. All of these things were made inside of unity in some way, shape or form and relate back to their respective scripts. For the trash can, it simply checks and destroys pickup objects in an area, nothing fancy. For the Cookbook, it detects a player input and then changes some UI features on the screen and allows the mouse to move instead of being locked and hidden. For the UI scripts, it was simply a matter of making and plugging in parameters, making a UI object in the scene, and writing the parameters to the UI object. It was a great learning experience, because I was able to further learn more about programming as a whole and how to do it properly. 


Prompt 2:

Programming isn’t my strongest skill, however, I intend to grow upon it with the help of the people surrounding me and the internet. The scripts that I made either took an extremely short amount of time (such as the trash can (30 minutes)) to the complex UI system (~5 hours). My Devlogs are accurate as for what I've learned and the tasks I have completed, as for time estimates, it is VERY hard to pin down such a wide ranging span of variables. The main problem I am facing right now is that not all of our tasks are done at the moment, which is very concerning to me. I have been doing my best to keep up with Damien, but that can be hard with his limited availability, which is one of the contributors to my stress at the moment. My best solution would be to put some of the less important tasks on the backlog until I can catch up.

# Final Submission
We used Inheritance and polymorphism with the scriptable objects and the cookware to make the game's various cookware elements function as intended, for example, the Stove class inherits from the cookware class, which will then transfer its respective variables. Our finite state machine is not only for animations, but the machine that determines the NPCs and the order they appear in, as well as determining the orders they place. For FSM the `Detector` class uses a `DetectionState`. These states have different effects depending on the state with callbacks to `UnityEvent`s. The Detectors are used for all player to object detections that do not require the `Interactor`. This helps segregate code better and isolate sections of the codebase. Our model view controller is prevalent, especially since the UI is heavily impacted by gameplay, without the model view controller, our game wouldn't be coherent. The UI is its own layer and is a `Singleton`. That way accessing the UI is very simply done with one call, and all mutations and side effects to the UI are handled by the UI Code controls the UI called `UserInterface`, which informs the player about changes to the model. (Because its the view). The data layer is all of the SO's like `IngredientCombinationDb` and `PickupSO`. Which are mainly the configuration and not runtime state.

### Damien Zemanek
`PickupTrait` : This is an abstract POCO class indented to be a container type for mutations. Pickup traits are intended to be given to a Pickup via a list. Such that I can dynamically add and remove potential mutations without modifying the internal class at all. This also moved into the realm of data-driven design. Pickup traits contain 3 virtual's which are OnStart,Hold,StopInterate() with an option Action callback. 
<img width="840/2" height="532/2" alt="image" src="https://github.com/user-attachments/assets/2e643ec0-f232-4124-b240-4074ca857813" />
Pickup trait is currently extended twice in sealed classes `Progressable` and `BurnableTrait`. A way to describe the extended classes are dynamic stateful mutation containers with intractability hooks that have optional callback args.
`Cookware.cs` : Abstracted out the previous linear progression to `PickupTrait`'s inheritor `Progressable`, Which was moved to the world pickups in `Pickup.cs`. Cookware contains a runtime dictionary of a list of pickup traits keyed with the type of pickup trait. In previous versions of the `PickupTrait` system, the Cookware would only operate on one `PickupTrait`, to keep scalability in mind, I allowed for multiple pickup traits to be operated on at the same time. This is important because say in the future I want to be able to cook multiple items on the save stove, The Cookware would be able to mutate multiple progressables at once. 
`Stove.cs`: Stove was included to have animations using an `Animator` and a stove on and off anim that causes the pan to jitter. Also `Stove` now uses the progressible's system to progress. Also uses the `BurnableTrait` to account for the burning.
`MeatGrinder.cs` : also altered to use the progressable system
`PeppersOffsetter.cs`: Starts the animators various offsets depending on the count of animators


### Logan Kane
I contributed a lot to the game over time, I not only added some of the final artwork, but I added the shuffling of the cookware, made the knives float when not picked up, changed the cookbook, Added a main menu, Added NPC art, Added sounds, Finished the level greybox, cited assets added, and probably, more, but I can't really remember right now... That said, i'm sure i did more than just those few things. (not to sound egotistical) The script that randomizes the cookware referces their respective prefabs. They are then distributed randomly on an list of points. the points that are blank do not have any cookware and are blank. 

# Open-Source Assets
Cite any open-source assets here. Put them in a LIST, and use correctly formatted LINKS.

# Open-Source Assets
Cite any open-source assets here. Put them in a LIST, and use correctly formatted LINKS.
- [Pico Image](https://stock.adobe.com/ch_fr/images/bowl-of-tasty-pico-de-gallo-salsa-on-white-background/439779240)
- [Tomato Image](https://www.istockphoto.com/photos/tomato)
- [Knife Img](https://www.istockphoto.com/photos/knife)
- [Ground Beef Cooked Img](https://www.recipevibes.com/how-to-cook-ground-beef/)
- [Ground Beef Img](https://hare-today.com/product/raw_ground/boneless_ground_beef_)
- [Beef Img](https://hare-today.com/product/raw_ground/boneless_ground_beef_)
- [Burnt Food](https://www.linkedin.com/pulse/frequently-burned-food-restaurant-kitchens-michael-niksic/)
- [Head Of Lettuce](https://stock.adobe.com/search?k=iceberg+lettuce+salad&asset_id=12192831)
- [Shredded Lettruce](https://stock.adobe.com/search?filters%5Bcontent_type%3Aphoto%5D=1&filters%5Bcontent_type%3Aillustration%5D=1&filters%5Bcontent_type%3Azip_vector%5D=1&filters%5Bcontent_type%3Avideo%5D=1&filters%5Bcontent_type%3Atemplate%5D=1&filters%5Bcontent_type%3A3d%5D=1&filters%5Bcontent_type%3Aimage%5D=1&k=shredded+lettuce&order=relevance&limit=100&search_page=1&search_type=usertyped&acp=&aco=shredded+lettuce&get_facets=0&asset_id=2089631241)
- [Fish ](https://stock.adobe.com/search?filters%5Bcontent_type%3Aphoto%5D=1&filters%5Bcontent_type%3Aillustration%5D=1&filters%5Bcontent_type%3Azip_vector%5D=1&filters%5Bcontent_type%3Avideo%5D=1&filters%5Bcontent_type%3Atemplate%5D=1&filters%5Bcontent_type%3A3d%5D=1&filters%5Bcontent_type%3Aimage%5D=1&k=Fish&order=relevance&limit=100&search_page=1&search_type=usertyped&acp=&aco=Fish&get_facets=0&asset_id=278451360)
-[ Fish Taco](https://www.istockphoto.com/illustrations/fish-taco)
- [Salad ](https://www.istockphoto.com/vector/kawaii-salad-gm2236110418-651417973)
- [Tortilla Texture] https://stock.adobe.com/search?k=tortilla 
- [Monster Animations and Rig] https://www.mixamo.com/#/?page=1&query=zombie&type=Motion%2CMotionPack
- [Monster Models and Textures] (modified) http://fab.com/listings/f81ffb7d-8983-4fba-a462-80fa685f587a
- [Model for Ground Beef and Diced Tomatoes and Cut letuce] https://www.fab.com/listings/f391f684-9eeb-4e7e-aa42-d83bf16aa9a2
- [Monster Sounds] (modified) https://freesound.org/people/Vladislav_Sazonov/sounds/865251/
- [Game Over Sound] (modified) https://freesound.org/people/Bikkit99/sounds/837802/ 
- [Ding Sound] https://freesound.org/people/Bikkit99/sounds/837802/ 
- [Night Ambiance] https://freesound.org/people/221098HariPotter/sounds/655589/ 
- [Title Screen Icons] https://game-icons.net/
- [Title Screen Font] https://www.dafont.com/horrors.font 
- [Sky HDR] https://polyhaven.com/a/qwantani_moonrise_puresky

