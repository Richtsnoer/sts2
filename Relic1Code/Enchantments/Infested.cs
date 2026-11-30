using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Relic1.Relic1Code.Enchantments;

public class Infested : CustomEnchantmentModel
{
    public override bool HasExtraCardText => true;

    public override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay? cardPlay)
    {
        if (cardPlay == null)
            return;

        // Generated clones must not create additional copies.
        if (Card.CloneOf != null)
            return;

        CardModel copy = Card.CreateClone();

        copy.EnergyCost.SetThisCombat(0, false);

        var result = await CardPileCmd.AddGeneratedCardToCombat(
            copy,
            PileType.Draw,
            Card.Owner,
            CardPilePosition.Bottom);

        CardCmd.PreviewCardPileAdd(result);
    }
}