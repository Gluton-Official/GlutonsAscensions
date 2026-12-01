using System.Reflection;
using System.Reflection.Emit;
using BaseLib.Extensions;
using GlutonsAscensions.Helpers;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;
using HarmonyExtensions = GlutonsAscensions.Helpers.HarmonyExtensions;

namespace GlutonsAscensions.Patches.AscensionLevels;

using static GlutonsAscensionsMod;
using static HarmonyExtensions;

[HarmonyPatch]
public class TornRugPatches {
    private static readonly string _tornRugPath = ModResource("images/rooms/merchant_room/torn_shop_rug.png");
    
    private static readonly CardType[] _tornRugColoredCardTypes = [
        CardType.Attack,
        CardType.Skill,
        CardType.Power,
    ];
    
    private const int TornRugNonRareBlitzEntriesCount = 4;

    [HarmonyPatch(typeof(MerchantInventory))]
    public static class ReduceColoredCardsBetaCompatPatch {
        [HarmonyTargetMethod]
        static MethodBase CharacterCardEntries() =>
            BetaCompatHelpers.GetVersionDependentMethodInfo<MerchantInventory>(
                "GetDefaultCharacterCardEntries",
                "PopulateCharacterCardEntries",
                () => BetaCompatHelpers.IsAtLeastVersion(BetaCompatHelpers.VERSION_113)
            );

        [HarmonyPrefix]
        static void ReduceColoredCards(ref CardType[] ____coloredCardTypes, out CardType[] __state) {
            __state = ____coloredCardTypes;
            
            if (!GlutonsAscensionLevel.TornRug.HasAscension()) return;
            
            ____coloredCardTypes = _tornRugColoredCardTypes;
        }
        
        [HarmonyFinalizer]
        static void RestoreColoredCards(
            // ReSharper disable once RedundantAssignment
            ref CardType[] ____coloredCardTypes,
            CardType[] __state
        ) {
            ____coloredCardTypes = __state;
        }
    }

    [HarmonyPatch(typeof(NMerchantInventory), nameof(NMerchantInventory.Initialize))]
    [HarmonyPrefix]
    static void RemoveColoredCardSlots(NMerchantInventory __instance, MerchantInventory inventory) {
        if (__instance.GetType() != typeof(NMerchantInventory)) return; // Skips NFakeMerchantInventory]

        if (GlutonsAscensionLevel.TornRug.HasAscension() && __instance._characterCardContainer is { } characterCardContainer) {
            while (characterCardContainer.GetChildCount() > inventory.CharacterCardEntries.Count) {
                var leftMostColoredCardSlot = characterCardContainer.GetChild<NMerchantCard>(0);
                characterCardContainer.RemoveChildSafely(leftMostColoredCardSlot);
                leftMostColoredCardSlot.QueueFreeSafely();
            }
        }
        if (GlutonsAscensionLevel.Blitz.TornRug.HasBlitzAscension() && __instance.BetaCompatBlitzContainer is { } blitzContainer) {
            while (blitzContainer.GetChildCount() > inventory.BetaCompatBlitzEntries.Count) {
                var topLeftMostBlitzSlot = blitzContainer.GetChild(0);
                blitzContainer.RemoveChildSafely(topLeftMostBlitzSlot);
                topLeftMostBlitzSlot.QueueFreeSafely();
            }
        }
    }

    [HarmonyPatch(typeof(MerchantCardEntry), nameof(MerchantCardEntry.SetOnSale))]
    [HarmonyPrefix]
    static bool PreventSetOnSale() {
        // ReSharper disable once SimplifyConditionalTernaryExpression
        return GlutonsAscensionLevel.TornRug.HasAscension() ? PrefixSkipOriginal : PrefixRunOriginal;
    }

    // ReSharper disable once DuplicatedSequentialIfBodies
    [HarmonyPatch(typeof(MerchantCardEntry), nameof(MerchantCardEntry.CalcCost))]
    [HarmonyPrefix]
    static bool PreventSaleCostCalculation(MerchantCardEntry __instance) {
        if (!GlutonsAscensionLevel.TornRug.HasAscension() && !GlutonsAscensionLevel.Blitz.TornRug.HasBlitzAscension()) return PrefixRunOriginal;
        
        if (!__instance.IsOnSale) return PrefixRunOriginal;
        
        __instance.IsOnSale = false;
        return PrefixSkipOriginal;
    }

    [HarmonyPatch(typeof(NMerchantInventory), nameof(NMerchantInventory._Ready))]
    [HarmonyPostfix]
    static void ReplaceRugTexture(NMerchantInventory __instance) {
        if (!GlutonsAscensionLevel.TornRug.HasAscension() && !GlutonsAscensionLevel.Blitz.TornRug.HasBlitzAscension()) return;

        if (__instance.GetType() != typeof(NMerchantInventory)) return; // Skips NFakeMerchantInventory
        
        if (__instance._slotsContainer is TextureRect textureRect) {
            textureRect.SetTexture(ResourceLoader.Load<Texture2D>(_tornRugPath));
        }
    }

    [HarmonyPatch(typeof(NMerchantCard), nameof(NMerchantCard._ExitTree))]
    [HarmonyPrefix]
    static bool _ExitTreePrefix(NMerchantCard __instance) {
        if (!GlutonsAscensionLevel.TornRug.HasAscension() && !GlutonsAscensionLevel.Blitz.TornRug.HasBlitzAscension()) return PrefixRunOriginal;

        // Despite _cardEntry not being nullable, if NMerchantCard::FillSlot is never called
        // (which would be the case when removing the node early like in RemoveColoredCardSlots),
        // then it will not have been set by the time _ExitTree is called,
        // thus is a good indication of whether _ExitTree needs to be ran or not
        // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
        if (__instance._cardEntry is null) {
            return PrefixSkipOriginal;
        }

        return PrefixRunOriginal;
    }
    
    // Blitz

    [HarmonyPatch(typeof(MerchantInventory), nameof(MerchantInventory.Setup))]
    [HarmonyPostfix]
    static void ReduceBlitzChoicesRemaining(MerchantInventory __instance) {
        if (!GlutonsAscensionLevel.Blitz.TornRug.HasBlitzAscension()) return;

        if (__instance.Player.RunState.BetaCompatGameMode == BetaCompatHelpers.GameModeBlitz) {
            __instance.BetaCompatBlitzChoicesRemaining -= 1;
        }
    }

    [HarmonyPatch]
    public class BlitzMerchantEntriesBetaCompatPatch {
        private static int NonRareEntriesCount;
        
        private static int GetBlitzMerchantEntriesCount() => GlutonsAscensionLevel.Blitz.TornRug.HasBlitzAscension()
            ? TornRugNonRareBlitzEntriesCount : NonRareEntriesCount;

        [HarmonyPrepare]
        static bool SupportsBlitz() => BetaCompatHelpers.IsAtLeastVersion(BetaCompatHelpers.VERSION_113);
        
        [HarmonyTargetMethod]
        static MethodBase GetBlitzEntriesMethod() => AccessTools.Method(typeof(MerchantInventory), "GetBlitzEntries");

        [HarmonyTranspiler]
        static IEnumerable<CodeInstruction> ModifyBlitzEntriesCountTranspiler(IEnumerable<CodeInstruction> instructions) {
            var codeMatcher = new CodeMatcher(instructions);
            
            // int num = 5;
            // 
            // ldc.i4.5
            // stloc.3      // num
            // br.s         IL_0098
            codeMatcher
                .MatchStartForward(
                    CodeMatch.LoadsConstant(),
                    new CodeMatch(OpCodes.Stloc_3),
                    new CodeMatch(OpCodes.Br_S)
                )
                .ThrowIfInvalid("Could not find ldc.i4 opcode followed by a stloc.3 opcode followed by a br.s opcode");

            if (!codeMatcher.Instruction.TryGetIntValue(out NonRareEntriesCount)) {
                throw new Exception("[GlutonsAscensions] Could not get unmodified Blitz Merchant non-rare entries count");
            }
                
            codeMatcher.Replace(CodeInstruction.Call(() => GetBlitzMerchantEntriesCount()));

            return codeMatcher.Instructions();
        }
    }
}