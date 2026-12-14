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
        // Prevent generated copies from creating more copies.
        if (cardPlay == null || Card.CloneOf != null)
            return;

        // Create a copy of the enchanted card.
        CardModel copy = Card.CreateClone();

        // The generated copy costs 0 energy.
        copy.EnergyCost.SetThisCombat(0, false);

        // Add the copy to the bottom of the draw pile.
        var result = await CardPileCmd.AddGeneratedCardToCombat(
            copy,
            PileType.Draw,
            Card.Owner,
            CardPilePosition.Bottom
        );

        // Show the generated card being added.
        CardCmd.PreviewCardPileAdd(result);
    }
}