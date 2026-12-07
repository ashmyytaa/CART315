## 19-11-2026
Today we got introduced to the final prototype. I really liek the conccept. I got to think about what I want to do as a project, but I am not sure yet, as I dont feel completely satisfied with my ideas. When I do projects, I always try to aim for portoflio worthy projects, which is why I guess I put myself standards. In class i voiced how I would want to do the theme "stuck in a loop", where theres a first person character and they jump through a jumping rope that is going back and forth in a loop and the user has to jump and avoid touching the rope. As points are collected, the jumping rope will have increased speed and be harder to jump, until the user looses. Im not sure tho if this is the idea I will go for.

## 22-11-2026
I took the past few days to look at inspiration and concepts I can reinmagine for my prototype. I decided I wanted to recreate a kids playground, as I took inspiration from the Squid Games series that I was rewatching with my sibling. I will do a terrain with kids toys and have a color palette that ressembles a kids's aethetic. For the stuck in a loop aspect, I will think about it more, maybe I can do a walking sim where the walking persona is a little child. For the loops, it will have to be with my objects around. 

## 24-11-2026
I started working on my environnement. I created my terrain and added 3D assets of kids's toys from Adobe Stock. Thee walking sim capsule is the same one as prototype 3 and 4. Will credit my assets at the end of the journal. 

## 25-11-2026
I finalized my terrain with all the main compoenents which are the kids toys. I added all the necesarily amounts of assets for a first round. I will now proceed to implement the game technicalities. I have also decided that for my gameplay that reflects the concept of stuch in a loop, I will make my player be stuck in a loop, and the only way to escape the loop is to detect the anormal objects. My field of toys will contain an anormal object, and the goal is for the capsule to reach the anormal object and collide with it. Once collided, it will spawn back to the inital position and now another object is anormal and needs to be catched. I will go on about 4-5 rounds for now and then the game is done and the user has escaped the loop. The anormal toys are the ones that are weridly places and have anormal colors on it. 

## 26-11-2026
I finalized my terrain with all the main compoenents which are the kids toys. I added all the necesarily amounts of assets for a first round. I will now proceed to implement the game technicalities. 

## 29-11-2026
Started implementing my gameplay elements. I strarted off by detected the anormal toys from the normal toys and have it anormal by changing its color. I decided to make my anormal toys into a primariy all blue color, to be able to distinct it from all the other toys. It will require the capsule to really walk around and try to spot the anormal toys as they are not visible from the default position on where the capsule starts at. I also dont want it to make too flashy or obvious obvious so that the user just dosent sprint towards it from the first glance. I think blue is a good color, as it blends with the sky color + somewhat blends with the normal looking toys. 

I also implemented the capsule to spawn each time it collides with the anormal toy. It spawns back to the default initial position. I have implemented a counter to help the user know how many instances of loop they are stuck in. I makde 4 loops in total, in which each loop, each of my 4 toys are anormal. The reason why I wanted to do four loops is to match with the amount of type of toy I have and also because I think 4 is a decent loop number. Added a loopManager sript to handle all the elements regarding the loop as well as a trigger script to handle the the collision of the anormal toy with the capsule.

 A challenging aspect was having to match the indexes with each object, as I didnt know the anormal and normal toy needed to have the same index. This made me have complications when testing out the game, as when I would collide with the anormal object, my capsule dosent spawn back to the default position and the next anormal toy dosent appear. After a few research and testing, I was able to figure it out. 

 I added a counter as well on the UI to have the user know at which loop they are. The reason for such is because my environnement ans toy placement are the same, which can confuse the user if they have even ever catched an anormal toy and if that got registeres. Putting a counter definetly helps the user know their progress. 

## 04-12-2026
I did alot of debugging today where I renamed all my files proerly, cleaned up code, tried to find new ways of enhancing my game, removed some toys as they were getting dense on my terrain.

## 06-12-2026
Added my final elements on my game. Added ambiant music for the overall background for while playing the game, as well as added a sound for each time the player spawns back to the default position after it catches an anormal toy. 

Also added a message at the end where it says that the user succesfully escaped the loop to indicate that they have espcaped from the loop and have went through all the 4 loops that are composed in the game. This will help the user know when to stop, as the consistent enivronnement, music, toy placement can make it seem that things are infinite. Also added more deco objects to make it more polished my kids playground.


**External assets used for my game:**

**Ambiant music:** Music by Mikhail Smusev - SigmaMusicArt from Pixabay titled *Kids Happy Background Music*. This track is registered with Youtube Content ID

**Spawn music:** Sound Effect by Universfield from Pixabay titled *Appearance*

**3D toy assets:** 
Baby Toy Blocks - Adobe Stock Royalty Free 3D Assets File#: 405272523
Xylophone For Kids - Adobe Stock Royalty Free 3D Assets File#: 134638328
Wooden scores toy - Adobe Stock Royalty Free 3D Assets File#: 293633707
Abacus toy - Adobe Stock Royalty Free 3D Assets File#: 179146036

**Ground texture color:** Adobe Image File#: 106267755

My game had a goal of showcased the concept of being stuck in a loop where a first-person is stuck in a somewhat kids playroom and the only way to get out is to detect the anormal toys and catch them, to get out of the loop. If I were to develop my game further, I wouls definetly add more levels to it such as going into another piece of a household like a kitchen, bathroom, bedroom and in each room to escape the loops by catching the anormal objects, to eventually escape the home and succesfully win the game. I would also want to add like challenges when if you collide with the wrong object, everything restarts and you have to try escaping it again, etc. Theres definetly different directions where my game can go and I am glad I was able to like atleast know where my game could ended up being if I developped it more. 

Overall, I really enjoyed making this game I know that I am a person that focused more on like simulation, animation and like interactive aesthetic experiences as I am kinda weak in making actual gameplays with like a win and loose compoenent, intrusctions, multitple algortithms but this final prototype really helped me dive deeper into it. I actually do enjoy making like low energy simple games, althought I wish to explore in the future how to make a full stack game developping experience. I realized I can blend my own aethetics and art practices in a playful gaming way without stripping away from the gameplay concept. T