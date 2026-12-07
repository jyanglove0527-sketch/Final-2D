# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
In this milestone I made jumping and kicking, and I learned how to add animations and put them in my game.

The hardest problem was probably the design. I wasn't happy with how it looked, so I decided to finish it bit by bit later. The Player part was also complicated and took me a long time. At first my cat kept falling over, which surprised me, and I had a lot to fix in the Player part.

`HUD.SetRequiredItems()` takes the list of required items from the GameController and makes one checklist row for each item, showing that item's picture.

### Milestone 2
The biggest technical problem in this milestone was that my explosion did not show up. When I kicked an item, it hit the floor but nothing happened, and the Console showed `UnassignedReferenceException: The variable _explosionVfxPrefab of Kickable has not been assigned`. This was confusing because I had already dragged my explosion prefab into the `_explosionVfxPrefab` field of `Kickable` on my bacon1, bagel1 and burger1 prefabs. When I checked the items in my scene, I found out they were not instances of those prefabs. In Milestone 1 I had accidentally made duplicate prefabs (`bacon1 1`, `bagel1 1`, `burger1 1`), and the items in the scene came from the duplicates, so the changes I made to the originals never reached them. To fix it, I deleted the items in the scene, placed new ones from the original prefabs, and deleted the duplicate prefabs so it can't happen again. Since `Kickable.Explode()` now calls `Destroy(gameObject)`, I also changed the Required Items list on my `GameController` to use the prefab assets instead of the scene objects, so the checklist in `HUD.KickedItem()` doesn't point to an item that was already destroyed.

I also fixed a jumping bug. If the cat touched the side of a shelf in the air, it could jump again, because the ground check only looked at the Ground tag and not which side of the tile it touched. I changed `Player` to use `OnCollisionStay2D()` and check each contact point's `normal.y`, so only a surface under the cat's feet counts as ground, and I added `OnCollisionExit2D()` so walking off a ledge sets `_isGrounded` to false. Because the `Player` script is disabled before the game starts, I moved getting the components from `Start()` to `Awake()` so they are never null. Finally, when I rebuilt my cat's animation clips from the sprite sheet by hand, they played way too fast because the Animation window's default sample rate was 60. I changed the Samples to 10 for Idle, Walk and Jump, and 24 for Kick because a kick should look quick, and I turned off Loop Time on the Kick clip so it plays once and goes back to Idle.

## Playtesting Reports
### Milestone 1
#### Report 1
- Tester: Samuel Jia
- Liked: The game works well with no problems.
- Improve: He said my design looks too plain.
- What I'll change: By the time I finish the game, I plan to make it look much better.

#### Report 2
- Tester: Song
- Liked: Everything worked fine with no problems.
- Improve: The design still isn't good.
- What I'll change: I'll improve the design for the final version.

### Milestone 2
#### Report 1
To Samuel Jia:
> Hey Samuel! Honestly I didn't care much about design at first, but when I saw how big and pretty you made your room, I was really impressed and it made me put more work into my own level. Your design is super unique, and the knocked-over popcorn is such a nice touch, it makes the room feel really real.
>
> Bugs: I didn't find any bugs. Everything worked smoothly!

#### Report 2
To Song:
> Hey Song! I really liked how simple and clean your design is. It's easy to see where everything is, so the game is easy to get into.
>
> Bugs: I didn't find any bugs. Everything worked fine!

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)