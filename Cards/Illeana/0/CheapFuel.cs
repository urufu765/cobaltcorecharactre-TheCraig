using System.Collections.Generic;
using System.Reflection;
using Illeana.External;
using static Illeana.Conversation.CommonDefinitions;
using Nanoray.PluginManager;
using Nickel;

namespace Illeana.Cards;

/// <summary>
/// A card that's obtained from Fraudulent Fuel
/// </summary>
public class CheapFuel : Card, IRegisterable, IHasCustomCardTraits
{
    public static void Register(IPluginPackage<IModManifest> package, IModHelper helper)
    {
        helper.Content.Cards.RegisterCard(new CardConfiguration
        {
            CardType = MethodBase.GetCurrentMethod()!.DeclaringType!,
            Meta = new CardMeta
            {
                deck = ModEntry.Instance.IlleanaDeck.Deck,
                rarity = Rarity.common,
                dontOffer = true,
                upgradesTo = [Upgrade.A, Upgrade.B]
            },
            Name = ModEntry.Instance.AnyLocalizations.Bind(["card", "Token", "CheapFuel", "name"]).Localize,
            Art = StableSpr.cards_TrashFumes
        });

        LocalDB.DumpStoryToLocalLocale("en", new Dictionary<string, DialogueMachine>()
        {
            {"ThatsSomeCheapFuel_Illeana", new(){
                type = NodeType.combat,
                lookup = [ "veryCheapFuelWow" ],
                oncePerRunTags = [ "cheapFueler" ],
                allPresent = [ AmIlleana ],
                dialogue = [
                    new(new QMulti()),
                    new(AmIlleana, "sly", "You won't believe where I found all this fuel."),

                    new(new QMulti()),
                    new(AmIlleana, "explain", "I can guarantee it's almost like the real thing."),

                    new(new QMulti()),
                    new(AmIlleana, "Non-explosive, probably.")
                ]
            }},
            {"ThatsSomeCheapFuel_Illeana_Dizzy_1", new(){
                type = NodeType.combat,
                lookup = [ "veryCheapFuelWow"],
                allPresent = [ AmIlleana, AmDizzy ],
                oncePerRunTags = [ "cheapFueler" ],
                dialogue = [
                    new([
                        new(AmDizzy, "frown", "That better not be what I think it is."),
                        new(AmDizzy, "squint", "Where did you find that?"),
                    ]),
                    new(AmIlleana, "Don't worry about it.")
                ]
            }},
            {"ThatsSomeCheapFuel_Illeana_Riggs_1", new(){
                type = NodeType.combat,
                lookup = [ "veryCheapFuelWow"],
                allPresent = [ AmIlleana, AmRiggs ],
                oncePerRunTags = [ "cheapFueler" ],
                dialogue = [
                    new(AmRiggs, "serious", "Did you just dump my tea into the fuel tank?"),
                    new(AmIlleana, "intense", "That was your tea?")
                ]
            }}
        });
    }


    public override List<CardAction> GetActions(State s, Combat c)
    {
        return upgrade switch
        {
            Upgrade.A => 
            [
                new AStatus
                {
                    status = Status.evade,
                    statusAmount = 2,
                    targetPlayer = true,
                    dialogueSelector = ".veryCheapFuelWow"
                },
            ],
            _ => 
            [
                new AStatus
                {
                    status = Status.evade,
                    statusAmount = 1,
                    targetPlayer = true,
                    dialogueSelector = ".veryCheapFuelWow"
                },
            ],
        };
    }


    public override CardData GetData(State state)
    {
        return upgrade switch
        {
            Upgrade.B => new CardData
            {
                cost = 0,
                temporary = true,
            },
            _ => new CardData
            {
                cost = 0,
                exhaust = true,
                temporary = true
            }
        };
    }

    public IReadOnlySet<ICardTraitEntry> GetInnateTraits(State state)
    {
        return upgrade == Upgrade.B? [] : new HashSet<ICardTraitEntry>{ModEntry.Instance.KokoroApi.V2.Fleeting.Trait};
    }
}