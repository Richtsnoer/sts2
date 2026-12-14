using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.CardSelection;
using Relic1.Relic1Code.Enchantments;

namespace Relic1.Relic1Code.Relics;

[Pool(typeof(SharedRelicPool))]
public class Will : Relic1Relic
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    // Show the Infested explanation when hovering over the relic,
    // including its preview before the player picks it up.
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        ModelDb.Enchantment<Infested>().HoverTip
    ];

    public override async Task AfterObtained()
    {
        await base.AfterObtained();

        var selectedCards = await CardSelectCmd.FromDeckForEnchantment(
            Owner,
            ModelDb.Enchantment<Infested>(),
            1,
            new CardSelectorPrefs(
                CardSelectorPrefs.EnchantSelectionPrompt,
                1));

        CardModel? selectedCard = selectedCards.FirstOrDefault();

        if (selectedCard != null)
        {
            CardCmd.Enchant<Infested>(selectedCard, 1m);
        }
    }
}