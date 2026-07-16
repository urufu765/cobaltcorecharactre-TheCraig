using System.Linq;
using Microsoft.Extensions.Logging;
using Nickel;

namespace Illeana.Conversation;

/// <summary>
/// For if a dialogue needs to be registered AFTER mods have been loaded
/// </summary>
internal interface IDialogueRegisterable
{
    static abstract void LateRegister();
}

static class CommonDefinitions
{
    internal static ModEntry Instance => ModEntry.Instance;

#region mods
    internal const string ModPhilip = "clay.PhilipTheMechanic";
    internal const string ModJack = "Jack";
    internal const string ModJohnson = "Shockah.Johnson";
    internal const string ModTera = "TeraTheTaxCollector";
    internal const string ModEddie = "TheJazMaster.Eddie";
    internal const string ModEnemyPack = "TheJazMaster.EnemyPack";
    internal const string ModBucket = "TheJazMaster.Bucket";
    internal const string ModNibbs = "TheJazMaster.Nibbs";
    internal const string ModWeth = "urufudoggo.Weth";
    internal const string ModGarrus = "Vintage.VicCharacter";
    internal const string ModZari = "Vintage.ZariMod";
    internal const string ModEchoes = "Angder.EchoesOfTheFuture";
    internal const string ModTwoComp = "Mezz.TwosCompany";
    internal const string ModSoggins = "Shockah.Soggins";
    internal const string ModScarlet = "VionheartScarlet";
#endregion

#region dialogueWHO
    internal static string AmIlleana => Instance.IlleanaDeck.UniqueName;
    internal static Deck AmIlleanaDeck => Instance.IlleanaDeck.Deck;
    internal static string AmCraig => ModEntry.CraigTheSnek.CharacterType;
    internal const string AmUnknown = "johndoe";
    internal static string AmLisard => ModEntry.LisardEXE.CharacterType;
    internal const string AmCat = "comp";
    internal static string AmDizzy => Deck.dizzy.Key();
    internal static string AmPeri => Deck.peri.Key();
    internal static string AmRiggs => Deck.riggs.Key();
    internal static string AmDrake => Deck.eunice.Key();
    internal static string AmIsaac => Deck.goat.Key();
    internal static string AmBooks => Deck.shard.Key();
    internal static string AmMax => Deck.hacker.Key();
    internal const string AmVoid = "void";
    internal const string AmShopkeeper = "nerd";
    internal const string AmBrimford = "walrus";
    internal const string Anyone = "crew";
    internal readonly static string AmWeth = $"{ModWeth}::weth";
    internal readonly static string AmScarlet = $"{ModScarlet}::ScarletDeck";
    internal readonly static string AmEddie = $"{ModEddie}::Eddie.EddieDeck";
    internal readonly static string AmNibbs = $"{ModNibbs}::Nibbs";
    internal readonly static string AmPhilip = $"{ModPhilip}::PhilipDeck";
    internal readonly static string AmJack = $"{ModJack}::JackDeck";
    internal readonly static string AmTera = $"{ModTera}::Tera";
    internal readonly static string AmGarrus = $"{ModGarrus}::VicCharacterFullMod";
    internal readonly static string AmZari = $"{ModZari}::ZariTheDragon";
    internal readonly static string AmBucket = $"{ModBucket}::Bucket";
    internal readonly static string AmJohnson = $"{ModJohnson}::Johnson";
    internal readonly static string AmAngder = $"{ModEchoes}::AngderDeck";
    internal readonly static string AmButler = $"{ModEchoes}::ButlerDeck";
    internal readonly static string AmGrunan = $"{ModEchoes}::GrunanDeck";
    internal readonly static string AmKobrette = $"{ModEchoes}::KobretteDeck";
    internal readonly static string AmNola = $"{ModTwoComp}.Deck";
    internal readonly static string AmIsabelle = $"{ModTwoComp}.IsabelleDeck";
    internal readonly static string AmIlya = $"{ModTwoComp}.IlyaDeck";
    internal readonly static string AmJost = $"{ModTwoComp}.JostDeck";
    internal readonly static string AmGauss = $"{ModTwoComp}.GaussDeck";
    internal readonly static string AmSorrel = $"{ModTwoComp}.SorrelDeck";
    internal readonly static string AmSoggins = $"{ModSoggins}.Deck.Soggins";
#endregion

#region status
    internal static Status Tarnished => Instance.TarnishStatus.Status;
    internal static Status MissingIlleana => ModEntry.IlleanaTheSnek.MissingStatus.Status;
#endregion



    /// <summary>
    /// Safety checks if specific illeana animation exists, provides a placeholder if false
    /// </summary>
    /// <param name="loopTag">The Looptag of the animation</param>
    /// <returns>a valid looptag</returns>
    internal static string Check(this string loopTag)
    {
        if (ModEntry.IlleanaAnims.Contains(loopTag))
        {
            return loopTag;
        }
        return "placeholder";
    }


    internal static Status TryGetMissing(this string who)
    {
        if (
            who is not null &&
            // ModEntry.Instance.Helper.Content.Decks.LookupByUniqueName(who) is IDeckEntry ide &&
            // ModEntry.Instance.Helper.Content.Characters.V2.LookupByDeck(ide.Deck) is IPlayableCharacterEntryV2 ipce
            ModEntry.Instance.Helper.Content.Characters.V2.LookupByUniqueName(who) is IPlayableCharacterEntryV2 ipce
            )
        {
            return ipce.MissingStatus.Status;
        }
        ModEntry.Instance.Logger.LogWarning("Couldn't find a missing!");
        return MissingIlleana;
    }




    /// <summary>
    /// Converts the short name into the full name that the game will recognise
    /// </summary>
    /// <param name="Name">Name of artifact or item</param>
    /// <returns>Full name</returns>
    internal static string F(this string Name)
    {
        return $"{Instance.UniqueName}::{Name}";
    }
}