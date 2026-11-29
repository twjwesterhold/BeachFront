## Final Thoughts and Takeaways

### Description and Inspiration
Beach Front is a game development practice project intended to study more complicated game 
structure that has been difficult to glean from tutorials as well as to get experience with
dialogue and shop mechanics. I had completed several tutorial projects over the past few years
but realized I needed to develop a project that I had full control over to develop my skills
further. The game takes the form of a top-down "explorer" where the player controls "Tim"
(not actually named in-game but that's what I've been calling him!). The goal is for Tim to
buy, sell, and trade a sequence of items that leads to the purchase of a piña colada which 
Tim then enjoys in a lounge chair on the beach.

I chose the setting as I ultimately want to create a game that takes place on an island chain.
I was heavily inspired by the beach layout and sprite design in Stardew Valley's beaches.
Also, around the time I started this project, I took a trip to Kauai and swam at Lumahai Beach
and felt that it had a geography I really liked and tried to incorporate into the layout of
the beach. Of course, this project is stylistically simple, but pulling from real locations
as I move to more complex projects will become more relevant and meaningful.

The beach has 5 NPCs with varying degrees of interactivity. Dominique and Salvador run the 
Boutique and Bar respectively and both have shop mechanics. Dominique has a full buying and
selling design whereas Salvador only sells the piña colada as the win condition. Joe is an old
sea dog who will give you his hat if you talk to him with a lure and worms in your inventory.
Phil and Sally are a dad and daughter tourist pair who only have dialogue which hints at where
you can grab an important item. (It occurs to me that I should have included a trade for 
Sally's seashell since she is, of course, by the seashore, but I digress).

The full chain from start to finish is: grab the seashell on the far side of the beach and the
empty bottle from the bar -> fill the empty bottle with worms to the northeast and sell the 
seashell to Dominique -> buy the lure from Dominique -> trade the lure and worms to Joe for 
his hat -> sell the hat to Dominique -> buy the piña colada from Salvador -> sit in either of 
the two beach chairs to trigger the end game screen. As with many gamers, I've always had a 
soft spot for trading sequences having grown up acquiring the Biggoron sword. Unfortunately,
no eyeball frogs here.

### Feature analysis and ideas
Mechanically, I learned quite a lot during this project. Reflections coming in no particular
order.

I had never worked on scene switching before so I knew that it was a tool I was missing. I 
included a bootloader scene to understand how persistent managers hold onto state across scene
changes. My next practice project may only be one scene as I focus on building specific 
mechanics rather than scene related gaps in my knowledge.

I had worked with tilemaps before but this was a much more complex application with auto tiles
and rule tiles. I was surprised at how early I needed to reach for programmatic solutions to 
tile issues like water not being able to distinguish between sand and cliff tiles. I have done
a lot more studying about tilemap structures since starting and I know there are interesting 
solutions to tilemap interactions like having overlapping offset tilemaps. Interesting stuff!

UI was another point of focus I had little to no experience with. I've made projects with 
displays but never with variable dialogue and inventory and shop boxes. In my opinion, this
was particularly challenging and as I added complexity I had to continue adjusting and adding
paths so all the UI elements could interact and pull each other up. In the future, I think 
these need to be more abstracted so any UI element can pull up any number of other UI elements
without necessarily knowing what those elements are.

Input was fairly simple, but I DEFINITELY want to use the new Input System in the future. 
Having a dedicated "action" button would have made this much simpler and also, frankly, 
makes way more sense to me from a readability standpoint.

Lastly, animation was something I had no experience with and pixel art was where I spend most 
of my time. I haven't actually made a pixel art game (aside from a flappy bird tutorial where
I wasn't actually doing most of the work) so working with sprites and sprite sheets was new. 
I will admit, I did not enjoy it! Setting pivots and anchors and making sure presets were 
assigned was all pretty annoying and I found myself not wanting to continue working when I 
had more pixel art to make. It is possible that it's something I could learn to enjoy with 
more practice, but as a procrastination-prone perfectionist, having control of things to the 
pixel-level feels like more of a trap than anything. That said, there were sprites and 
animations that I was really happy with, but there were also ones that I was not. I'm 
considering 3D for my next project as a result but ultimately will go with whatever I feel is 
stylistically the most appealing/fitting. If I do go with top-down pixel art, I am going to 
do a lot more research into design and learn a lot more about asset packs for development and
if I end up with a fully-realized project I will likely consider connecting with an artist for
production.

That concludes my thoughts on this project. Next steps are to start building the next one! I 
may start working on Archipelago immediately and work on slices concurrently through the 
beginning with the goal of making a simple prototype, I may continue with another unrelated 
practice project, so I may go straight to a slice of Archipelago and stay there. I'm 
considering most heavily a slice that is just planting grass on an island and learning about 
cellular automaton. I have made a clone of Conway's game of life, so I understand that grass 
spreading is essentially just a more complex version of that. If I do start there, I may make
a version in 2D and a version in 3D to help decide on a stylistic direction. Thankfully, I 
have a good idea of how I want it to feel and look in either style, and Stardew Valley and 
other farming sims offer a grass growth mechanic that I can look to, to better understand how
to build my own.

That's all for now. Thanks for reading!

-Tommy

## ADDENDUM
Claude had the following to add:

### Architecture
The most useful lessons came from where the code fought me. DialogueManager 
started as a display layer and ended up owning shops, trades, and purchases through an 
enum-and-switch, so every new interaction meant editing it. Next time, dialogue choices will 
carry callbacks supplied by whoever starts the conversation, and the manager will only 
display. Persistent state (NPC inventories, collected items, quest flags) ended up in static 
fields added one at a time as bugs appeared; in the next project, I'll decide early where
state lives. Input had a similar problem: several scripts read the same key independently, 
which forced a pile of one-frame guard flags and points toward a single input layer that 
routes actions to whatever is active.
