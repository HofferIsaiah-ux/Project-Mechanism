# What is This? 
This file describes my first time design a game system. This was before I started `Project Mechanism` and one of the main reasons I started this project. This document helps show where I started and where I am now. 

The scripts and methods I have written here are not apart of `Project Mechanism`. They were from a separate team game at UCCS called `LabBash`. 

**Will add the link to the game once it is released.**

# What I Built 
For a team game course at UCCS, I built a finite state machine for enemy AI. The game was a 2D metroidvannia, so the system was build in a 2D mindset. 

Each enemy has the basic states: `Idle`, `Patrol`, `Alert`, `Chase`, `Attack`, and `Death`
- Idle: Enemy does not move 
- Patrol: Enemy walks for a set time
- Alert: Enemy saw the player 
- Chase: Enemy chases the player 
- Attack: Enemy attacks the player 
- Death: The enemies dies and goes away 

Each state script had a constructor to define the `enemy` variable - need a reference to what called the state - and what animation to play. 
```C#
public Enemy{StateName} (EnemyController enemy, string animationName) 
```
The states inherited from a base script to hold all universal information. This script was called `EnemyBaseState` 

Each state is only made if the behavior or action of the enemy changes. This why why `Hurt` does not exist. When the enemy is hit, it plays a "flash" to show hit, but the enemy should still be allowed chase or attack it is playing. if `Hurt` did exist, then movement code would have to be repeated to allow this behavior. 

Each state has its own animation, and that played using Unity's animator and `EnemyBaseState.Enter` and `EnemyBaseState.Exit`. When an enemy changes state, `Exit` is called first and uses the animation's name to turn the actual animation off. `Enter` is called next and turns on the new animation. 
```C#
public void ChangeState(State newState)
{
    if (currentState == newState) return; 
    currentState.Exit();

    currentState = newState; 
    currentState.Enter(); 
}
```

So far it it pretty simple. Enemy goes into a state and plays and animation. But now we get into the behavior of each state, which is where things started to go wrong. 

## What Went Wrong

After I made each state the enemy would have, I started to work on what each state actually did. In can be summarized to this: 
- `Idle` and `Patrol`: 

    The enemy starts in `Patrol` and will wake for a set time before stopping and changing to `Idle`. In `Idle`, the enemy will stand still and do nothing, then go back to `Patrol`. These two states loop with each other until a player is detected. 
- `Alert`:

    The enemy uses a `BoxCast` to find the player using the `player` layer. This "box" acts like the enemy's eyes. Once a player is inside this box, the enemy leaves `Idle` or `Patrol` (whatever one it was in at the time) and enters `Alert`. `Alert` is a very sort state, and is only used to stop the enemy and play an "I saw you" animation then leave to `Chase` state. 
- `Chase`: 

    This is where a lot of time was spent as `Chase` it the made hub of enemy behavior after the player is detected. `Chase`, as you would assume, makes the enemy chase the player. However, it cannot stop there, as it needs logic to determine when it can chase, when to stop chasing, how to chase, and most importantly when to attack. 

    Determining when to the enemy can chase is based on what you allow you enemy to do. Can it jump ledges? Should it fall down ledges? Can it jump up ledges? There are countless questions you need to ask before you can even start to work on it, but since I was completely new to this, I answered none of them and just coded in a simple if there is a wall or ledge in the way of the player, do not chase and stand still. A very simple method to a section of chase that could have added much more dynamics to my enemies. 

    The next part, when to stop chasing, means when should the enemy completely give up on the player and go back to `Patrol` or `Idle`. There is not too much you could add here as I understand right now, the only other option is to just not have a way back and the enemy is reset after it is unrendered. However in my system I did add a way back, and that was based on a `RayCast` pointing from the enemy to the player. If the `RayCast` ever hits a wall or something blocks the path from the enemy to the player, it decides the player has left and it should give up. Now, this could be improved by not immediately going back to `Patrol` and the enemy tries to get as close as possible to where the `RayCast` hits the wall to make sure its not a corner or some object it could actually get around, but since my enemies could not go down ledges, it was not a thought I had at the time. 

    Before I get to how to chase, I need to explain how attacks work as they are involved in how the enemy moves. There are a few ways I thought of how this could be done, and the first one and most simplest is to just call `Attack` state when the enemies attack is at the correct range and then your done. `Attack` finished and you are back in `Chase`. However I wanted better attack calls, I did not want the enemy to just do whatever "fit the moment" but whatever "is the best choice". So to do this I made the enemy select attacks based on how likely it could do it (considering other factors like probability and cooldowns). This means that each attack the enemy had was given a weighted probability and even if the enemy was out of range it could still choose that attack. Now this does not change how `Attack` is called, it just chases when the attack is chosen.  

    Now to finish up the chase state, we need to determine how to chase. When I originally made the system I thought a simple move towards and away form the player would work. But I realized if you end it there and the enemy only moves in back and forth then the you get a very simple and in my opinion a boring enemy. There is never a "what is this enemy going to do" in that kind of system. So to get around this, I added the attack system I mentioned earlier. This way, depending of what attack was selected, the enemy would move differently. The enemy would never do the same movement during `Chase` and sometimes it would rush at the player, while others it would back away. Now it should be noted that while this sounds good and this is what I made part of me feels there is something missing from it and this is also something I want to learn as I develop `Project Mechanism`. 

- `Attack`: 

    `Attack` is called in chase once the player is in range. I used `ScriptableObject`s to keep `Attack` as the call, but any of the attack logic was stored in the `ScriptableObject`. Doing it this way made the state itself fairly simple, but I should note that attack animations used event calls to call a function on the enemy to call a function in the `ScriptableObject`. The two calls were `StartAttack` and `EndAnimation`. `StartAttack` was called when the attack should actually happens, so there could be a windup to the actual attack to allow the player to see an attack is coming before it is actually happening. `EndAnimation` is when the attack animation is completely finished and the enemy should go back to `Chase`. 
- `Death`: 

    This script is also fairly easy. All this script does is stop movement and plays the animation until `EndAnimation` is called and the enemy object is destroyed. 

This is the gist of the FSM. Throughout the development I made a lot of changes as I thought as I went. But in all of the changes I did, the worse one was my very first design of the FSM. Now, so far the way I described the FSM is that any enemy with any attack can use the same scripts — that did exist in my original FSM. The original design had a idle state for each enemy, same for patrol, chase, and so on. This resulted in a huge amount of duplicated code. Now luckily when I can back to the game after Summer break, I learned a few things and quickly removed that system and replaced it to be modular. After that change, I tired to make sure all my states and functions could run with any enemy, but I think my desire for less scripts and more functions made the system harder to read and update as development continued. And the state that gave me the most trouble was `Chase` as in 2D, there are only so many ways to move and how and when to call attacks was easy to think about, but much harder to actually implement. 

## How Would I Improve 
- Ask questions first and before any coding
    - What my enemies can and cannot do?
    - What kind of enemies will I have?
    - etc. 
- Design or think about what the system will need to fulfil those questions 
    - I did not ask questions first, so I was making stuff as I went. This required me to remake something I just did or one cases, remake the entire system.  
- Have a clear understanding of what tools the system will use 
    - I did not use `ScriptableObjects` before this and a lot of work went into using them correctly. Even as they are now, I would still change a lot based on what I know now. 

My main advice to myself, and others, would be to plan ahead. Know what the enemies will do, know exactly what you need to build, and know how to implement it effectively. I went through a lot of changes during development and if I had the time to start over, I could 100% create a better system in the fraction of the time it took me to build the one I have now. 


## State Diagram 

This is a diagram I made near the of my second semester working on the game. The diagram shows mechanics i did not explain as something like the `Specific Enemy Behavior` was not worth mentioning. The idea was to help create enemy personalities in a way, but I did not work out like I imagined. Also I do have a dodge mechanic but is is barely used and only happens when any enemy hits a wall behind them. 

![FSM Diagram](FirstFSMDiagram.png)

For each phase of `Project Mechanism`, if enemy AI was involved, I plan to write a new diagram to show where mine excelled at and where it did not. 
