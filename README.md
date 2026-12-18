# GED-Final Exam

Singleton/Factory:
For Singleton I made a WaveManager. This manages wave spawns like spawning the wave and managing the wave increase like increased enemy spawns, dificulty(which ties to their speed) and restarting the spawn process, as well as updates the players score text. For Factory I made an EnemySpawner. This code was referenced fro my group's Final GED Project. It  basically takes in the 3 enemy variants (cube, triangle and rhombus) and creates the spawn function that allows for one of 3 types to be chosen, then spawned. If the type is out of bounds it throws an error. The manager then takes the spawn function and spawns it in.

Observer/State:
I made an observer that observes when the wave is complete. Calling out to the ManageWave Function in the WaveManager Script after successfully meeting the requirements. For State I gave the player an Alive and Dead state. Alive lets the player move around while Dead forces the player to remain deactivated for a few seconds before being able to move and shoot again.

Dirty Flag/Object Pooling:
Dirt flag was used to check if the player score updated. I had a int called old score and the player script had a playerscore. if the 2 variables didn't match then it updated the old score, thus putting the new score on the UI. For Object Pooling I added it to the bullets that the player shoots. This was implemented so that the bullets that fly off the screen and miss the enemies don't stay in the scene forever and clog up space.

Plugin/DLL:
For the Plugin/DLL I added a Plugin that let me move the object's pivot point. I used this mainly to line up the edge of my spawner to the edge of the map precisely by putting the pivot point to a corner of the emptyobject that was just a little bigger than the max enemy size.
