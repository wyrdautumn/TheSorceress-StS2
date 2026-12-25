using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using TheSorceressMod.TheSorceressModCode.Cards;
using TheSorceressMod.TheSorceressModCode.Powers;

namespace TheSorceressMod.TheSorceressModCode.Cards.Uncommon;

public class TwoWeaponDefense() : TheSorceressModCard(1,
    CardType.Power, CardRarity.Uncommon,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new PowerVar<TwoWeaponDefensePower>(1), new PowerVar<TwoWeaponDefenseUpgradePower>(1)];
    protected override HashSet<CardTag> CanonicalTags
    {
        get => new HashSet<CardTag>() { SorceressKeywords.TwoWeapon };
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CreatureCmd.TriggerAnim(this.Owner.Creature, "PowerUp", this.Owner.Character.PowerUpAnimDelay);
        await PowerCmd.Apply<TwoWeaponDefensePower>(choiceContext, this.Owner.Creature, this.DynamicVars["TwoWeaponDefensePower"].BaseValue, this.Owner.Creature, this);
        if (IsUpgraded)
            await PowerCmd.Apply<TwoWeaponDefenseUpgradePower>(choiceContext, Owner.Creature,
                DynamicVars["TwoWeaponDefenseUpgradePower"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
    }
}