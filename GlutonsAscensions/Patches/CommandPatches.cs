using GlutonsAscensions.Helpers;
using HarmonyLib;
using MegaCrit.Sts2.Core.DevConsole;
using MegaCrit.Sts2.Core.DevConsole.ConsoleCommands;
using MegaCrit.Sts2.Core.Entities.Ascension;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Saves;

namespace GlutonsAscensions.Patches;

[HarmonyPatch(typeof(UnlockConsoleCmd))]
public static class CommandPatches {
    [HarmonyPatch(nameof(UnlockConsoleCmd.UnlockAscensions))]
    [HarmonyPrefix]
    private static bool HandleAscensionLevelAndTargetParameters(List<string>? ascensions) {
        if (ascensions is null || ascensions.Count == 0) return HarmonyExtensions.PrefixRunOriginal;

        if (!int.TryParse(ascensions[0], out var ascensionLevel)) {
            throw new ArgumentException($"[GlutonsAscensions] Invalid ascension level ({ascensions[0]}), expected integer");
        }
        if (ascensionLevel < 0) {
            throw new ArgumentException($"[GlutonsAscensions] Ascension level ({ascensionLevel}) is negative");
        }

        var progress = SaveManager.Instance.Progress;
        
        if (ascensions.Count > 1) {
            var target = ascensions[1];
            if (target == "BLITZ") {
                if (ascensionLevel > GlutonsAscensionLevel.MaxBlitzAscensionAllowed) {
                    throw new ArgumentException($"[GlutonsAscensions] Ascension level ({ascensionLevel}) is greater than the maximum allowed ({GlutonsAscensionLevel.MaxBlitzAscensionAllowed})");
                }
                progress.BetaCompatMaxBlitzAscension = ascensionLevel;
            } else {
                if (ascensionLevel > GlutonsAscensionLevel.MaxAscensionAllowed) {
                    throw new ArgumentException($"[GlutonsAscensions] Ascension level ({ascensionLevel}) is greater than the maximum allowed ({GlutonsAscensionLevel.MaxAscensionAllowed})");
                }
                
                if (target == "MULTIPLAYER") {
                    progress.MaxMultiplayerAscension = ascensionLevel;
                } else {
                    if (ModelDb.AllCharacters.FirstOrDefault(character => character.Id.Entry == target) is not { } targetCharacter) {
                        throw new ArgumentException($"[GlutonsAscensions] Invalid target character ({target}), expected MULTIPLAYER, BLITZ, or character ID");
                    }
                    var characterStats = progress.GetOrCreateCharacterStats(targetCharacter.Id);
                    characterStats.MaxAscension = ascensionLevel;
                }
            }
        } else {
            progress.MaxMultiplayerAscension = Math.Min(GlutonsAscensionLevel.MaxAscensionAllowed, ascensionLevel);
            progress.BetaCompatMaxBlitzAscension = Math.Min(GlutonsAscensionLevel.MaxBlitzAscensionAllowed, ascensionLevel);
            
            foreach (var character in ModelDb.AllCharacters) {
                var characterStats = progress.GetOrCreateCharacterStats(character.Id);
                characterStats.MaxAscension = Math.Min(GlutonsAscensionLevel.MaxAscensionAllowed, ascensionLevel);
            }
        }

        return HarmonyExtensions.PrefixSkipOriginal;
    }

    [HarmonyPatch(nameof(UnlockConsoleCmd.GetArgumentCompletions))]
    [HarmonyPrefix]
    private static bool GetAscensionLevelAndTargetCompletions(UnlockConsoleCmd __instance, string[] args, ref CompletionResult __result) {
        if (!__instance.CmdName.Equals("unlock", StringComparison.OrdinalIgnoreCase)
            || args.Length < 2
            || !args[0].Equals("ascensions", StringComparison.OrdinalIgnoreCase)
        ) { 
            return HarmonyExtensions.PrefixRunOriginal;
        }

        var candidates = args.Length switch {
            2 => Enumerable.Range(1, GlutonsAscensionLevel.MaxAscensionAllowed).Select(i => i.ToString()),
            3 when BetaCompatHelpers.IsAtLeastVersion(BetaCompatHelpers.VERSION_113) => ModelDb.AllCharacters.Select(c => c.Id.Entry).AddItem("MULTIPLAYER").AddItem("BLITZ"),
            3 => ModelDb.AllCharacters.Select(c => c.Id.Entry).AddItem("MULTIPLAYER"),
            _ => null
        };
        if (candidates is null) return HarmonyExtensions.PrefixRunOriginal;
        
        __result = __instance.CompleteArgument(
            candidates,
            args[..^1],
            args[^1]
        );
        
        return HarmonyExtensions.PrefixSkipOriginal;
    }
}