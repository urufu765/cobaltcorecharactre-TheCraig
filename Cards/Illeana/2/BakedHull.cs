using System;
using System.Collections.Generic;
using System.Reflection;
using daisyowl.text;
using Illeana.Actions;
using Illeana.External;
using Microsoft.Extensions.Logging;
using Nanoray.PluginManager;
using Nickel;
using CRHook = Illeana.External.IKokoroApi.IV2.ICardRenderingApi.IHook;
using static Illeana.Conversation.CommonDefinitions;

namespace Illeana.Cards;

/// <summary>
/// Gain max hull at the cost of shield (temporarily)
/// </summary>
public class BakedHull : Card, IRegisterable, IHasCustomCardTraits
{
    public int Uses {get;set;} = 0;
    public int Limit
    {
        get
        {
            return upgrade switch
            {
                Upgrade.B => 10,
                Upgrade.A => 5,
                _ => 3
            };
        }
    }
    private static Spr mainSpr;
    private static Spr bakingSpr;
    private static Spr doneSpr;
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        mainSpr = ModEntry.RegisterSprite(package, "assets/Card/Illeana/2/BakedHull.png").Sprite;
        bakingSpr = ModEntry.RegisterSprite(package, "assets/Card/Illeana/2/BakedHullBaking.png").Sprite;
        doneSpr = ModEntry.RegisterSprite(package, "assets/Card/Illeana/2/BakedHullDone.png").Sprite;
        helper.Content.Cards.RegisterCard(new CardConfiguration
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new CardMeta
            {
                deck = ModEntry.Instance.IlleanaDeck.Deck,
                rarity = Rarity.uncommon,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "Uncommon", "BakedHull", "name"]).Localize,
            Art = bakingSpr
        });

#region dialogue
        ModEntry.Instance.KokoroApi.V2.CardRendering.RegisterHook(new Hook());
        LocalDB.DumpStoryToLocalLocale("en", new Dictionary<string, DialogueMachine>(){
            {"IlleanaIsBakingACake", new(){
                type = NodeType.combat,
                oncePerRun = true,
                oncePerCombatTags = ["IlleanaHasBegunBakingACake"],
                lookup = [ "bakingAHullBegins" ],
                dialogue = [
                    new(new QMulti()),
                    new(AmIlleana, "In the oven it goes!"),

                    new(new QMulti()),
                    new(AmIlleana, "explain", "Always wanted to give culinary a try."),

                    new(new QMulti()),
                    new(AmIlleana, "You wouldn't mind if I used the shared kitchenette for something, right?"),

                    new(new QMulti(allPresent: [AmMax, AmIlleana])),
                    new(AmIlleana, "I'm cooking!"),
                    new(AmMax, "smile", "We gotta cook!"),

                    new(new QMulti(allPresent: [AmDizzy, AmIlleana])),
                    new(AmDizzy, "squint", "Okay, what are you doing now?"),
                    new(AmIlleana, "silly", "Secret!"),

                    new(new QMulti(allPresent: [AmDizzy, AmIlleana])),
                    new(AmIlleana, "explain", "And now we leave it to bake."),
                    new(AmDizzy, "intense", "Where did you even get that oven?"),

                    new(new QMulti(allPresent: [AmDrake, AmIlleana])),
                    new(AmIlleana, "explain", "I'm baking something, so it might get a tiny bit warmer in here."),
                    new(AmDrake, "mad", "Oh so it's okay if the snake does it, but my heat is unacceptable?!"),

                    new(new QMulti(allPresent: [AmPeri, AmIlleana])),
                    new(AmPeri, "mad", "Oh no, not in my ship, turn that off."),
                    new(AmIlleana, "explain", "Give it time."),

                    new(new QMulti(allPresents:[AmCat], a => a.nonePresent = [AmIlleana])),
                    new(AmCat, "mad", "Why did I bother?"),

                    new(new QMulti(allPresents:[AmCat], a => a.nonePresent = [AmIlleana])),
                    new(AmCat, "squint", "Who wrote this recipe? It's barely legible!")
                ]
            }},
            {"IlleanaIsCurrentlyBakingACake", new(){
                type = NodeType.combat,
                oncePerRun = true,
                oncePerCombatTags = ["IlleanaIsInTheMiddleOfBakingACake"],
                lookup = [ "bakingAHullIntermission" ],
                dialogue = [
                    new(new QMulti()),
                    new(AmIlleana, "Halfway done!"),

                    new(new QMulti()),
                    new(AmIlleana, "sly", "It's coming along very nicely."),

                    new(new QMulti()),
                    new(AmIlleana, "We're nearly... halfway there!"),

                    new(new QMulti()),
                    new(AmIlleana, "explain", "Don't mind the smell. It's probably safe."),

                    new(new QMulti(allPresents: [AmCat], a => a.nonePresent = [AmIlleana])),
                    new(AmCat, "squint", "When did we get here?"),

                    new(new QMulti(allPresents: [AmCat], a => a.nonePresent = [AmIlleana])),
                    new(AmCat, "Somehow it's working out.")
                ]
            }},
            {"IlleanaIsDoneBakingACake", new(){
                type = NodeType.combat,
                oncePerRun = true,
                oncePerCombatTags = ["IlleanaHasFinishedBakingACake"],
                lookup = [ "bakingAHullComplete" ],
                dialogue = [
                ]
            }},
            {"IlleanaJustifiesBetterWaysToBakeACake", new(){
                type = NodeType.combat,
                oncePerRun = true,
                oncePerCombatTags = ["IlleanaIsTiredOfBakingACake"],
                lookup = [ "bakingAHullUpgradable" ],
                dialogue = [
                ]
            }},
            {"IlleanaKeepsBakingMoreCake", new(){
                type = NodeType.combat,
                oncePerRun = true,
                oncePerCombatTags = ["IlleanaWontStopBakingACake"],
                lookup = [ "bakingAHullConstantBenefit" ],
                dialogue = [
                ]
            }},
            {"IlleanaMightveBakedAnExplosiveCake", new(){
                type = NodeType.combat,
                oncePerRun = true,
                oncePerCombatTags = ["IlleanaJustDoubledTheHullWithCake"],
                lookup = [ "bakingAHullDouble" ],
                dialogue = [
                    new(new QMulti()),
                    new(AmIlleana, "intense", "Okay I gotta admit, that's a lot more hull than I predicted..."),

                    new(new QMulti()),
                    new(AmIlleana, "")
                ]
            }},
        });
        LocalDB.DumpStoryToLocalLocale("en", ModScarlet, new Dictionary<string, DialogueMachine>(){
            {"IlleanaIsBakingACake_Scarlet_1", new(){
                type = NodeType.combat,
                oncePerRun = true,
                lookup = [ "bakingAHullBegins" ],
                allPresent = [AmIlleana, AmScarlet],
                dialogue = [
                    new(AmScarlet, "angry", "Illeana!"),
                    new([
                        new(AmIlleana, "sly", "Too late!"),
                        new(AmIlleana, "intense", "I didn't do anything yet!"),
                        new(AmIlleana, "shocked", "Aah!"),
                        new(AmIlleana, "explain", "Just trust me."),
                    ]),
                ]
            }}
        });
        LocalDB.DumpStoryToLocalLocale("en", ModEddie, new Dictionary<string, DialogueMachine>(){
            {"IlleanaIsBakingACake_Eddie_1", new(){
                type = NodeType.combat,
                oncePerRun = true,
                lookup = [ "bakingAHullBegins" ],
                allPresent = [AmIlleana, AmEddie],
                dialogue = [
                    new([
                        new(AmEddie, "Squint", "That's a lot of energy..."),
                        new(AmEddie, "Squint", "That oven's using half our power capacity.")
                    ]),
                    new(AmIlleana, "explain", "It'll benefit us long-term. Trust."),
                ]
            }}
        });
#endregion
    }


    public override List<CardAction> GetActions(State s, Combat c)
    {
        return upgrade switch
        {
            Upgrade.B =>
            [
                new ABakeACake
                {
                    uuid = uuid,
                    amount = s.ship.hullMax,
                    destroyOnCompletion = true
                }
            ],
            Upgrade.A =>
            [
                new ABakeACake
                {
                    uuid = uuid,
                    amount = 1,
                    constantReward = true
                }
            ],
            _ =>
            [
                new ABakeACake
                {
                    uuid = uuid,
                    amount = 1,
                    healOnCompletion = true,
                    healAfterCompletion = true
                }
            ],
        };
    }


    public override CardData GetData(State state)
    {
        return new CardData
        {
            cost = 2,
            exhaust = true,
            description = ModEntry.Instance.Localizations.Localize(
                [
                    "card", 
                    "Uncommon", 
                    "BakedHull", 
                    upgrade switch
                    {
                        Upgrade.B => "descBA",
                        Upgrade.A => "descA",
                        _ => "desc"
                    }
                ], tokens: new
                {
                    color = Uses==Limit?"faint":"textMain",
                    uses = Uses,
                    limit = Limit
                }
            ),
            art = Uses==0? mainSpr : (Uses<Limit? bakingSpr : doneSpr)
        };
    }

    public IReadOnlySet<ICardTraitEntry> GetInnateTraits(State state)
    {
        return new HashSet<ICardTraitEntry>{ModEntry.Instance.KokoroApi.V2.Fleeting.Trait};
    }

    private sealed class Hook : CRHook
    {
        public Font? ReplaceTextCardFont(CRHook.IReplaceTextCardFontArgs args)
        {
            // if (args.Card is BakedHullOld || (args.Card is BakedHull bh && bh.upgrade == Upgrade.None))
            if (args.Card is BakedHullOld)
            {
                return ModEntry.Instance.KokoroApi.V2.Assets.PinchCompactFont;
            }
            return null;
        }
    }
}