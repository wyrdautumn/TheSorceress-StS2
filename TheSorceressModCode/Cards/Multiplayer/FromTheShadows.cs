using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using TheSorceressMod.TheSorceressModCode.Cards;
using TheSorceressMod.TheSorceressModCode.Character;

namespace TheSorceressMod.TheSorceressModCode.Cards.Multiplayer;

public class FromTheShadows() : TheSorceressModCard(0,
    CardType.Skill, CardRarity.Rare,
    TargetType.AnyAlly)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [];
    
    public override IEnumerable<CardKeyword> CanonicalKeywords => [SorceressKeywords.Sleight, CardKeyword.Exhaust];
    
    public override CardMultiplayerConstraint MultiplayerConstraint
    {
        get => CardMultiplayerConstraint.MultiplayerOnly;
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (play.Target == null || play.Target.Player == null)
            return;
        List<CardModel> allyPile = new List<CardModel>();
        foreach (CardModel card in PileType.Exhaust.GetPile(play.Target.Player).Cards.Where(c => c.Type is CardType.Attack or CardType.Skill))
        {
            CardModel clone = card.CreateCloneForPlayer(Owner);
            allyPile.Add(clone);
        }
        var prefs = new CardSelectorPrefs(new LocString("card_selection", "TO_TELL"), 1);
        if (IsUpgraded)
        {
            var card = (await CardSelectCmd.FromSimpleGrid(
                choiceContext,
                allyPile,
                Owner,
                prefs)).FirstOrDefault();
            if (card == null)
                return;
            CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Draw, Owner, CardPilePosition.Top));
        }
        else
        {
            CardModel? card;
            if (allyPile.Count() < 2)
            {
                card = allyPile.FirstOrDefault();
            }
            else
            {
                card = await CardSelectCmd.FromChooseACardScreen(choiceContext, allyPile.TakeRandom(3,Owner.RunState.Rng.CombatCardSelection).ToList(), Owner);
            }
            if (card == null)
                return;
            CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Draw, Owner, CardPilePosition.Top));
        }
        await CreatureCmd.TriggerAnim(this.Owner.Creature, "Cast", this.Owner.Character.CastAnimDelay);
        if (Owner.Character is not Character.TheSorceressMod || TheSorceressModConfig.SilenceBanter)
            return;
        string targetChar = play.Target.Player.Character.Id.Entry;
        if (targetChar == "THEWILDFIRE-THE_WILDFIRE")
        {
            TalkCmd.Play(new LocString("combat_messages", "SORCERESS_SHADOWS_BANTER.wildfire"), play.Target, VfxColor.Purple, SorceressKeywords.LessVeryLong);
            return;
        }
        LocString? banter = LocString.GetIfExists("combat_messages", "SORCERESS_SHADOWS_BANTER." + targetChar);
        if (banter != null)
        {
            TalkCmd.Play(banter, Owner.Creature, VfxColor.Purple, SorceressKeywords.LessVeryLong);
            return;
        }
        TalkCmd.Play(new LocString("combat_messages", "SORCERESS_SHADOWS_BANTER.default"), Owner.Creature, VfxColor.Purple, SorceressKeywords.LessVeryLong);
    }

    protected override void OnUpgrade()
    {

    }
}