using api.Models;
using Microsoft.AspNetCore.Identity;

namespace api.DAL;

public static class DbSeed
{
    public static async Task Seed(IApplicationBuilder app)
    {
        using var serviceScope = app.ApplicationServices.CreateScope();
        
        var context = serviceScope.ServiceProvider
            .GetRequiredService<StoryDbContext>();
        
        var authContext = serviceScope.ServiceProvider
            .GetRequiredService<AuthDbContext>();

        await context.Database.EnsureDeletedAsync();
        await authContext.Database.EnsureDeletedAsync();
        
        await context.Database.EnsureCreatedAsync();
        await authContext.Database.EnsureCreatedAsync();

        var userManager = serviceScope.ServiceProvider
            .GetRequiredService<UserManager<User>>();
        var roleManager = serviceScope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        await roleManager.CreateAsync(new IdentityRole("Admin"));
        await roleManager.CreateAsync(new IdentityRole("User"));

        var admin = new User
        {
            UserName = "admin",
            Email = "admin@example.com",
            EmailConfirmed = true
        };

        var user = new User
        {
            UserName = "user",
            Email = "user@example.com",
            EmailConfirmed = true
        };

        await userManager.CreateAsync(admin, "Admin1!supersecretpassword");
        await userManager.CreateAsync(user, "User1!");

        await userManager.AddToRoleAsync(admin, "Admin");
        await userManager.AddToRoleAsync(user, "User");

        // --- STORY: The Eye of the Serpent ---

        // Create all Act instances first to get their IDs later.
        var prologue = new Act
        {
            Title = "Prologue: A Call to Adventure",
            Description = "An elder in your village shows you a withered map, speaking of the Eye of the Serpent, a gem that can break the creeping curse destroying your lands. The journey is perilous. Do you accept?",
            ImagePath = "/uploads/demo/prologue-a-call-to-adventure.webp",
        };
        var braveResolve = new Act
        {
            Title = "Resolved: Courage",
            Description = "You steel yourself. The elder's words settle into your bones — you feel a clarity of purpose and a quiet courage.",
            ImagePath = "/uploads/demo/resolved-courage.webp"
        };
        var cunningResolve = new Act
        {
            Title = "Resolved: Cunning",
            Description = "You take a moment to plan. Small practical preparations and careful thought sharpen your edge for the road ahead.",
            ImagePath = "/uploads/demo/resolved-cunning.webp"
        };
        var returnToVillage = new Act
        {
            Title = "Return: The Village",
            Description = "You find yourself back in the village square. Smoke from hearths rises and villagers go about their business. There may be supplies to gather before you set out again.",
            ImagePath = "/uploads/demo/return-the-village.webp"
        };
        var preparedAtMarket = new Act
        {
            Title = "Prepared: Market",
            Description = "The market smells of spices and wet wool. You gather sturdy provisions and listen to a cobbler's gossip — small comforts that steady you for the road ahead.",
            ImagePath = "/uploads/demo/prepared-market.webp"
        };
        var purchasedRope = new Act
        {
            Title = "Purchased: Rope",
            Description = "The trader wraps a stout coil of rope in oilcloth, offering a curt smile. The rope feels dependable — one less thing to fear on high ledges.",
            ImagePath = "/uploads/demo/purchased-rope.webp"
        };
        var crossroads = new Act
        {
            Title = "Crossroads",
            Description = "You leave the village behind. The path splits. To the left lie the dark Whispering Woods. To the right, the treacherous Giant's Pass.",
            ImagePath = "/uploads/demo/crossroads.webp"
        };
        var forestPath = new Act
        {
            Title = "Forest Path",
            Description = "The woods are unnervingly quiet. Moss hangs like old beards from ancient trees. Ahead, through the gloom, you spot a dilapidated cabin.",
            ImagePath = "/uploads/demo/forest-path.webp"
        };
        var mountainRoute = new Act
        {
            Title = "Mountain Route",
            Description = "The air thins as you ascend the rocky pass. A sheer cliff face blocks your path. The climb looks dangerous.",
            ImagePath = "/uploads/demo/mountain-route.webp"
        };
        var oldCabin = new Act
        {
            Title = "Old Cabin",
            Description = "Inside the abandoned cabin, dust motes dance in a single moonbeam. There is a rotting wooden chest in the corner and a tattered journal on a rickety table. You feel a faint unease around the chest, a faint wind seems to carry the whisper of old warnings.",
            ImagePath = "/uploads/demo/old-cabin.webp"
        };
        var chestReward = new Act
        {
            Title = "Found: Torch",
            Description = "You pry open the chest and find a battered torch wrapped in oilcloth. When you strike a spark the dark recoils; glyphs and scratches reveal themselves on the stone.",
            ImagePath = "/uploads/demo/found-torch.webp"
        };
        var journalInsight = new Act
        {
            Title = "Journal: Insight",
            Description = "Between brittle pages you find a warning circled in ink: a phrase about carved markings and how they reveal the order of the runes. The journal hints at a ritual pattern.",
            ImagePath = "/uploads/demo/journal-insight.webp"
        };
        var hiddenCave = new Act
        {
            Title = "Hidden Cave",
            Description = "The cave is dark and damp. You hear the steady dripping of water and a faint, otherworldly hum from deep within. The darkness is absolute.",
            ImagePath = "/uploads/demo/hidden-cave.webp"
        };
        var caveMarkings = new Act
        {
            Title = "Found: Markings",
            Description = "By torchlight you trace a sequence of carved glyphs. The pattern echoes the journal's marginalia; you can now see how the runes might be read.",
            ImagePath = "/uploads/demo/found-markings.webp"
        };
        var tooDark = new Act
        {
            Title = "Too Dark to Read",
            Description = "It is too dark to make out any markings. A torch would help — the stone swallows your gaze and the shapes dissolve into shadow.",
            ImagePath = "/uploads/demo/too-dark-to-read.webp"
        };
        var ruinsEntrance = new Act
        {
            Title = "The Sunken Ruins",
            Description = "You've arrived at some ancient ruins, half-swallowed by a murky swamp. A massive stone door, covered in faded, swirling symbols, blocks the entrance. The wind carries a faint, mournful whisper.",
            ImagePath = "/uploads/demo/the-sunken-ruins.webp"
        };
        var decipheredSymbols = new Act
        {
            Title = "Deciphered: Runes",
            Description = "The markings fall into place and you map them onto the weathered runes. The stone quivers and a hidden latch grinds open, admitting you deeper.",
            ImagePath = "/uploads/demo/deciphered-runes.webp"
        };
        var failedDecipher = new Act
        {
            Title = "Deciphering: Incomplete",
            Description = "You study the runes but the meaning slips away, the patterns remain a mystery. Perhaps another location holds the missing key.",
            ImagePath = "/uploads/demo/deciphering-incomplete.webp"
        };
        var innerSanctum = new Act
        {
            Title = "Inner Sanctum",
            Description = "Inside the main chamber, a pedestal holds the Eye of the Serpent. The gem, glowing with a soft shimmer. As you approach, the air grows cold and you hear the grinding of stone from all around you.",
            ImagePath = "/uploads/demo/inner-sanctum.webp"
        };
        var foundRelic = new Act
        {
            Title = "Acquired: Eye of the Serpent",
            Description = "Your hands close around the Eye of the Serpent. Warmth floods you and the chamber hums as the gem accepts your touch. You have it at last.",
            ImagePath = "/uploads/demo/acquired-eye-of-the-serpent.webp"
        };
        var relicRestored = new Act
        {
            Title = "Ending: Relic Restored",
            Description = "You return a hero, the Eye of the Serpent pulsing with life. The curse recedes, and your village celebrates your name for generations to come.",
            ImagePath = "/uploads/demo/ending-relic-restored.webp"
        };
        var lostForever = new Act
        {
            Title = "Ending: Lost Forever",
            Description = "The ruins claim you as their own. Your name is forgotten, and the creeping curse consumes your village. The Eye of the Serpent remains hidden, waiting for a true hero.",
            ImagePath = "/uploads/demo/ending-lost-forever.webp"
        };
        var heavyPrice = new Act
        {
            Title = "Ending: A Heavy Price",
            Description = "You manage to retrieve the Eye of the Serpent, but the ruins exact a terrible toll. You save the village, but return a shadow of your former self, forever haunted by the darkness you faced.",
            ImagePath = "/uploads/demo/ending-a-heavy-price.webp"
        };
        var fellFromMountain = new Act
        {
            Title = "Ending: Fell From Mountain",
            Description = "You attempt to climb without proper equipment, lose your footing, and fall into the abyss. Your journey ends here.",
            ImagePath = "/uploads/demo/ending-fell-from-mountain.webp"
        };
        var poisoned = new Act
        {
            Title = "Ending: Poisoned",
            Description = "You drink the cave water and feel a burning chill as poison spreads through your body. Your vision blurs and your journey ends in writhing agony.",
            ImagePath = "/uploads/demo/ending-poisoned.webp"
        };
        var bandits = new Act
        {
            Title = "Ending: Killed by Bandits",
            Description = "Highwaymen spring from the shadows and quickly overwhelm you. Your journey ends before it truly began.",
            ImagePath = "/uploads/demo/ending-killed-by-bandits.webp"
        };
        var drowned = new Act
        {
            Title = "Ending: Drowned in Swamp",
            Description = "The swamp pulls you under as you wade through. You cannot escape the cold grasp of the murky water.",
            ImagePath = "/uploads/demo/ending-drowned-in-swamp.webp"
        };
        var cursedChest = new Act
        {
            Title = "Ending: Cursed by Chest",
            Description = "The object inside the chest is cursed. Dark energy engulfs you and you perish as the curse consumes your name and soul.",
            ImagePath = "/uploads/demo/ending-cursed-by-chest.webp"
        };
        var crushedInCave = new Act
        {
            Title = "Ending: Crushed in Cave",
            Description = "The cave groans and the roof collapses. You are buried beneath the rubble, your journey ending in darkness.",
            ImagePath = "/uploads/demo/ending-crushed-in-cave.webp"
        };
        var entombed = new Act
        {
            Title = "Ending: Entombed in Cave",
            Description = "A hidden mechanism seals the chamber and you are trapped forever within.",
            ImagePath = "/uploads/demo/ending-entombed-in-cave.webp"
        };

        // Create the story and add all the acts to it.
        var story = new Story
        {
            Title = "The Eye of the Serpent",
            Description = "A young hero is called to find the legendary Eye of the Serpent gem and save the village. A classic adventure of choice and consequence.",
            Acts = { prologue, braveResolve, cunningResolve, returnToVillage, preparedAtMarket, purchasedRope, crossroads, forestPath, mountainRoute, oldCabin, chestReward, journalInsight, hiddenCave, caveMarkings, tooDark, ruinsEntrance, decipheredSymbols, failedDecipher, innerSanctum, foundRelic, relicRestored, lostForever, heavyPrice, fellFromMountain, poisoned, bandits, drowned, cursedChest, crushedInCave, entombed }
        };

        context.Stories.Add(story);
        await context.SaveChangesAsync(); // Save to generate IDs for all acts and the story.

        // Record the canonical root on the story (first act = prologue).
        story.RootActId = prologue.ActId;
        context.Stories.Update(story);
        await context.SaveChangesAsync();

        // --- LOGIC: Define all variables, conditions, and navigation statements ---

        // Variable Assignments
        var setBrave = new AssignVariable("isBrave", true);
        var setCunning = new AssignVariable("isCunning", true);
        var setHasTorch = new AssignVariable("hasTorch", true);
        var setKnowsSecret = new AssignVariable("knowsSecret", true);
        var setHasRope = new AssignVariable("hasRope", true);
        var setPrepared = new AssignVariable("isPrepared", true);
        var setSearchedChest = new AssignVariable("searchedChest", true);
        var setFoundMarkings = new AssignVariable("foundMarkings", true);

        // Story Navigation (Goto Statements)
        var gotoCrossroads = new GotoAct(crossroads.ActId);
        var gotoForestPath = new GotoAct(forestPath.ActId);
        var gotoMountainRoute = new GotoAct(mountainRoute.ActId);
        var gotoOldCabin = new GotoAct(oldCabin.ActId);
        var gotoHiddenCave = new GotoAct(hiddenCave.ActId);
        var gotoRuinsEntrance = new GotoAct(ruinsEntrance.ActId);
        var gotoInnerSanctum = new GotoAct(innerSanctum.ActId);
        var gotoDecipheredSymbols = new GotoAct(decipheredSymbols.ActId);
        var gotoFailedDecipher = new GotoAct(failedDecipher.ActId);
        var gotoPreparedAtMarket = new GotoAct(preparedAtMarket.ActId);
        var gotoPurchasedRope = new GotoAct(purchasedRope.ActId);
        var gotoChestReward = new GotoAct(chestReward.ActId);
        var gotoJournalInsight = new GotoAct(journalInsight.ActId);
        var gotoCaveMarkings = new GotoAct(caveMarkings.ActId);
        var gotoTooDark = new GotoAct(tooDark.ActId);
        var gotoBraveResolve = new GotoAct(braveResolve.ActId);
        var gotoCunningResolve = new GotoAct(cunningResolve.ActId);
        var gotoReturnToVillage = new GotoAct(returnToVillage.ActId);

        // Endings
        var gotoRelicRestored = new GotoAct(relicRestored.ActId);
        var gotoFoundRelic = new GotoAct(foundRelic.ActId);
        var gotoLostForever = new GotoAct(lostForever.ActId);
        var gotoHeavyPrice = new GotoAct(heavyPrice.ActId);
        var gotoFellFromMountain = new GotoAct(fellFromMountain.ActId);
        var gotoPoisoned = new GotoAct(poisoned.ActId);
        var gotoBandits = new GotoAct(bandits.ActId);
        var gotoDrowned = new GotoAct(drowned.ActId);
        var gotoCursedChest = new GotoAct(cursedChest.ActId);
        var gotoCrushedInCave = new GotoAct(crushedInCave.ActId);
        var gotoEntombed = new GotoAct(entombed.ActId);

        // Conditional logic: check preparation/exploration for the final trial; fallback to other endings.
        var finalChallenge = new IfElse(
            new Variable("isPrepared"),
            [ new IfElse(
                new Variable("searchedChest"),
                [ new IfElse(
                    new Variable("foundMarkings"),
                    [ new IfElse(new Variable("knowsSecret"), [gotoFoundRelic], [ new IfElse(new Variable("isBrave"), [gotoHeavyPrice], [gotoLostForever]) ]) ],
                    [ new IfElse(new Variable("isBrave"), [gotoHeavyPrice], [gotoLostForever]) ]
                ) ],
                [ new IfElse(new Variable("isBrave"), [gotoHeavyPrice], [gotoLostForever]) ]
            ) ],
            [new IfElse(new Variable("isBrave"), [gotoHeavyPrice], [gotoLostForever])]
        );

        // --- CHOICES: Connect acts and logic together ---
        // Prologue Choices
        prologue.Choices.Add(new Choice { Text = "Accept and start journey", Statements = { gotoBraveResolve } });
        prologue.Choices.Add(new Choice { Text = "Accept and gather supplies", Statements = { gotoCunningResolve } });

        // Interstitials for prologue resolves
        braveResolve.Choices.Add(new Choice { Text = "Continue", Statements = { setBrave, gotoCrossroads } });
        cunningResolve.Choices.Add(new Choice { Text = "Continue", Statements = { setCunning, gotoReturnToVillage } });

        // Interstitial: Prepared at Market
        preparedAtMarket.Choices.Add(new Choice { Text = "Continue", Statements = { setPrepared, gotoReturnToVillage } });
        // Interstitial: Purchased Rope
        purchasedRope.Choices.Add(new Choice { Text = "Continue", Statements = { setHasRope, setPrepared, gotoReturnToVillage } });

        // ReturnToVillage Choices (a short hub where the player can equip)
        // Visit the market will route to a small interstitial act that sets 'isPrepared'
        returnToVillage.Choices.Add(new Choice { Text = "Visit the market", Statements = { gotoPreparedAtMarket } });
        // Purchase rope routes to purchase interstitial
        returnToVillage.Choices.Add(new Choice { Text = "Purchase a rope", Statements = { gotoPurchasedRope } });
        // Resume journey (must be last)
        returnToVillage.Choices.Add(new Choice { Text = "Resume the journey", Statements = { gotoCrossroads } });

        // Crossroads Choices (ordered so UI maps: 1=left, 2=right, 3=bottom)
        // 1) Whispering Woods (left)
        crossroads.Choices.Add(new Choice { Text = "Whispering Woods", Statements = { gotoForestPath } });
        // 2) Giant's Pass (right) - requires cunning or proper preparation, otherwise bandits ambush
        crossroads.Choices.Add(new Choice
        {
            Text = "Giant's Pass",
            Statements = {
                new IfElse(
                    new Variable("isCunning"),
                    [gotoMountainRoute],
                    [
                        new IfElse(
                            new Variable("isPrepared"),
                            [gotoMountainRoute],
                            [gotoBandits]
                        )
                    ]
                )
            }
        });
        // 3) Return to the village (bottom)
        crossroads.Choices.Add(new Choice { Text = "Return to the village", Statements = { gotoReturnToVillage } });

        // Forest Path Choices
        forestPath.Choices.Add(new Choice { Text = "Check the cabin", Statements = { gotoOldCabin } });
        forestPath.Choices.Add(new Choice { Text = "Press on", Statements = { gotoRuinsEntrance } });
        // Retreat (contextual, always last)
        forestPath.Choices.Add(new Choice { Text = "Retreat to Crossroads", Statements = { gotoCrossroads } });
        // Only Crossroads provides direct return to the village (no fast travel from other nodes)

        // Old Cabin choices: chest is safe only if you've read the journal.
        oldCabin.Choices.Add(new Choice
        {
            Text = "Open the chest",
            Statements =
            {
                new IfElse(
                    new Variable("knowsSecret"),
                    [gotoChestReward],
                    [gotoCursedChest]
                )
            }
        });
        // Canonical place to set 'knowsSecret'
        oldCabin.Choices.Add(new Choice { Text = "Read the journal", Statements = { gotoJournalInsight } });
        // Interstitial: Journal Insight
        journalInsight.Choices.Add(new Choice { Text = "Continue", Statements = { setKnowsSecret, gotoOldCabin } });
        // Retreat (contextual, always last)
        oldCabin.Choices.Add(new Choice { Text = "Retreat to Forest", Statements = { gotoForestPath } });

        // Mountain Route Choices
        mountainRoute.Choices.Add(new Choice
        {
            Text = "Climb",
            Statements =
            {
                new IfElse(
                    new Variable("hasRope"),
                    [gotoHiddenCave],
                    [gotoFellFromMountain]
                )
            }
        });
        mountainRoute.Choices.Add(new Choice { Text = "Search another route", Statements = { gotoRuinsEntrance } });
        // Retreat (contextual, always last)
        mountainRoute.Choices.Add(new Choice { Text = "Retreat to Crossroads", Statements = { gotoCrossroads } });

        // Hidden Cave Choices (water is poisonous; search needs a torch)
        hiddenCave.Choices.Add(new Choice { Text = "Drink the water", Statements = { gotoPoisoned } });
        // Search the walls: if you have a torch you can find markings (non-fatal)
        // This will lead to a small interstitial if successful.
        hiddenCave.Choices.Add(new Choice
        {
            Text = "Search the walls",
            Statements =
            {
                new IfElse(
                    new Variable("hasTorch"),
                    [gotoCaveMarkings],
                    [gotoTooDark]
                )
            }
        });
        // Probe deeper — requires torch; if you have a torch but no rope you may be entombed
        hiddenCave.Choices.Add(new Choice
        {
            Text = "Probe deeper",
            Statements =
            {
                new IfElse(
                    new Variable("hasTorch"),
                    [
                        new IfElse(
                            new Variable("hasRope"),
                            [gotoRuinsEntrance],
                            [gotoEntombed]
                        )
                    ],
                    [gotoCrushedInCave]
                )
            }
        });
        // Retreat (contextual, always last)
        hiddenCave.Choices.Add(new Choice { Text = "Retreat to Mountain", Statements = { gotoMountainRoute } });

        // Too dark act: allow player to return to the cave
        tooDark.Choices.Add(new Choice { Text = "Return to the cave", Statements = { gotoHiddenCave } });

        // Interstitial: Chest reward — grant torch and mark chest searched, then return to the cabin so the player follows the natural route
        chestReward.Choices.Add(new Choice { Text = "Continue", Statements = { setHasTorch, setSearchedChest, gotoOldCabin } });

        // Interstitial: Found relic -> show ending then return to village
        foundRelic.Choices.Add(new Choice { Text = "Continue", Statements = { gotoRelicRestored } });

        // After the relic restored ending, no continuation — this is a terminal victory act.

        // Interstitial: Cave Markings
        caveMarkings.Choices.Add(new Choice { Text = "Continue", Statements = { setFoundMarkings, gotoRuinsEntrance } });

        // Ruins Entrance Choices
        // Deciphering succeeds if you've found the cave markings OR read the journal (knowsSecret)
        ruinsEntrance.Choices.Add(new Choice
        {
            Text = "Decipher symbols",
            Statements =
            {
                new IfElse(
                    new Variable("foundMarkings"),
                    [gotoDecipheredSymbols],
                    [
                        new IfElse(
                            new Variable("knowsSecret"),
                            [gotoDecipheredSymbols],
                            [gotoFailedDecipher]
                        )
                    ]
                )
            }
        });

        // Alternative route: explore a lower tunnel from the ruins into the dark (allows entering Hidden Cave without climbing)
        ruinsEntrance.Choices.Add(new Choice { Text = "Explore a lower tunnel", Statements = { gotoHiddenCave } });

        // Decipher result acts: continue on success, return on failure
        decipheredSymbols.Choices.Add(new Choice { Text = "Continue", Statements = { gotoInnerSanctum } });
        failedDecipher.Choices.Add(new Choice { Text = "Return", Statements = { gotoRuinsEntrance } });

        // Dangerous alternative: attempt to cross the swamp
        ruinsEntrance.Choices.Add(new Choice
        {
            Text = "Wade the swamp",
            Statements =
            {
                new IfElse(
                    new Variable("hasTorch"),
                    [gotoInnerSanctum],
                    [gotoDrowned]
                )
            }
        });

        // Retreat (contextual, always last)
        ruinsEntrance.Choices.Add(new Choice { Text = "Retreat to Mountain", Statements = { gotoMountainRoute } });

        // Inner Sanctum choices (final trial + retreat)
        innerSanctum.Choices.Add(new Choice { Text = "The final trial", Statements = { finalChallenge } });
        innerSanctum.Choices.Add(new Choice { Text = "Retreat to Ruins Entrance", Statements = { gotoRuinsEntrance } });

        PrefixChoicesWithLabels(story);

        context.SaveChanges(); // Commit the full story with all choices and logic.
        return;

        // Short-term: prefix choices with labels (a), b), ...) so DB ordering
        // matches intended UI ordering. Replace with an Order field later.
        static void PrefixChoicesWithLabels(Story storyToFix)
        {
            foreach (var act in storyToFix.Acts)
            {
                if (act.Choices.Count <= 1)
                    continue;

                // If already prefixed (e.g., "a) "), skip
                if (act.Choices.First().Text.Length >= 3 && act.Choices.First().Text[1] == ')')
                    continue;

                var label = 'a';
                foreach (var choice in act.Choices)
                {
                    // Only prefix if not already prefixed
                    if (!string.IsNullOrWhiteSpace(choice.Text) && choice.Text is not [_, ')', _, ..])
                    {
                        choice.Text = $"{label}) {choice.Text}";
                    }
                    label++;
                }
            }
        }
    }
}
