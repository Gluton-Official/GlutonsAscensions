using System.Reflection;
using GlutonsAscensions.Helpers;
using HarmonyLib;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace GlutonsAscensions.Patches.AscensionLevels;

[HarmonyPatch]
public class SlimPickingsPatches {
    private static readonly PropertyInfo cardRewardOptionCountProperty = AccessTools.Property(typeof(CardReward), nameof(CardReward.OptionCount));

    [HarmonyPatch(typeof(CardReward), MethodType.Constructor,
        typeof(CardCreationOptions), typeof(int), typeof(Player), typeof(PlayerChoiceSynchronizer), typeof(CardSelectorStack))]
    [HarmonyPostfix]
    static void ReduceEliteCardRewardOptions(CardReward __instance, Player player) {
        if (!GlutonsAscensionLevel.SlimPickings.HasAscension()) return;
        if (player.RunState.BaseRoom?.RoomType != RoomType.Elite) return;
        if ((__instance.Options.Flags & (CardCreationFlags.IsCardReward | CardCreationFlags.IsFromCombat)) != 0
            && __instance.Options is { Source: CardCreationSource.Encounter, RarityOdds: CardRarityOddsType.EliteEncounter }
        ) {
            cardRewardOptionCountProperty.SetBackingField(__instance, Math.Max(__instance.OptionCount - 1, 0));
        }
    }
}