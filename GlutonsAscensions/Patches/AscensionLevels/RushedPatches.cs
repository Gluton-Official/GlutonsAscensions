using GlutonsAscensions.Helpers;
using HarmonyLib;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Runs;

namespace GlutonsAscensions.Patches.AscensionLevels;

[HarmonyPatch]
public static class RushedPatches {
    private static int ModifyRounds(int rounds) => GlutonsAscensionLevel.Blitz.Unprepared_Rushed.HasBlitzAscension() ? Math.Max(rounds - 1, 0) : rounds;

    [HarmonyPrepare]
    static bool SupportsBlitz() => BetaCompatHelpers.IsAtLeastVersion(BetaCompatHelpers.VERSION_113);

    [HarmonyPatch(typeof(TreasureRoomRelicSynchronizer), nameof(TreasureRoomRelicSynchronizer.BeginRelicPicking))]
    [HarmonyTranspiler]
    static IEnumerable<CodeInstruction> ReduceRelicPickingRounds(IEnumerable<CodeInstruction> instructions) {
        var codeMatcher = new CodeMatcher(instructions);

        // if (this._runState.GameMode == GameMode.Blitz) {
        // 
        // ldarg.0      // this
        // ldfld        class MegaCrit.Sts2.Core.Runs.IRunState MegaCrit.Sts2.Core.Multiplayer.Game.TreasureRoomRelicSynchronizer::_runState
        // callvirt     instance valuetype MegaCrit.Sts2.Core.Runs.GameMode MegaCrit.Sts2.Core.Runs.IRunState::get_GameMode()
        // ldc.i4.4
        // bne.un.s     
        codeMatcher
            .MatchEndForward(
                CodeMatch.Calls(AccessTools.PropertyGetter(typeof(IRunState), "GameMode")),
                CodeMatch.LoadsConstant()
            )
            .ThrowIfInvalid("Could not find call to IRunState.get_GameMode followed by a ldc.i4.x opcode");
            
        //-this._rounds = 2;
        //+this._rounds = StormSurgePatches.ModifyRounds(2);
        // 
        // ldarg.0      // this
        // ldc.i4.2
        //+call         int32 GlutonsAscensions.Patches.AscensionLevels.StormSurgePatches::ModifyRounds(int32)
        // stfld        int32 MegaCrit.Sts2.Core.Multiplayer.Game.TreasureRoomRelicSynchronizer::_rounds
        codeMatcher
            .MatchEndForward(
                CodeMatch.IsLdarg(0),
                CodeMatch.LoadsConstant()
            )
            .ThrowIfInvalid("Could not find ldarg.0 opcode followed by ldc.i4.x opcode")
            .InsertAfterAndAdvance(CodeInstruction.Call(() => ModifyRounds(0)));

        return codeMatcher.Instructions();
    }
}
