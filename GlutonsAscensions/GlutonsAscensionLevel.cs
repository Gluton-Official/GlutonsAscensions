using System.Reflection;
using GlutonsAscensions.Helpers;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Ascension;

namespace GlutonsAscensions;

using static GlutonsAscensionsMod;

public static class GlutonsAscensionLevel {
    public static AscensionLevel TornRug { get; private set; } = 0;
    public static AscensionLevel OutOfBusiness { get; private set; } = 0;
    public static AscensionLevel Barren { get; private set; } = 0;
    public static AscensionLevel VolatileVials { get; private set; } = 0;
    public static AscensionLevel ShortSupply { get; private set; } = 0;
    public static AscensionLevel SlimPickings { get; private set; } = 0;
    public static AscensionLevel Plundered { get; private set; } = 0;
    public static AscensionLevel ColdComfort { get; private set; } = 0;
    public static AscensionLevel Unprepared { get; private set; } = 0;
    public static AscensionLevel LockedIn { get; private set; } = 0;

    public static class Blitz {
        public static AscensionLevel TornRug { get; private set; } = 0;
        public static AscensionLevel VolatileVials { get; private set; } = 0;
        public static AscensionLevel ShortSupply_ColdComfort { get; private set; } = 0;
        public static AscensionLevel Unprepared_Rushed { get; private set; } = 0;
        public static AscensionLevel LockedIn { get; private set; } = 0;
    }

    private static readonly PropertyInfo[] _ascensionLevelProperties = AccessTools
        .GetDeclaredProperties(typeof(GlutonsAscensionLevel))
        .Where(f => f.PropertyType == typeof(AscensionLevel))
        .ToArray();
    private static readonly PropertyInfo[] _blitzAscensionLevelProperties = AccessTools
        .GetDeclaredProperties(typeof(Blitz))
        .Where(f => f.PropertyType == typeof(AscensionLevel))
        .ToArray();

    private static bool _initialized = false;

    internal static int BaseMaxAscensionAllowed;
    internal static int FirstGlutonAscensionLevel => BaseMaxAscensionAllowed + 1;
    internal static int LastGlutonAscensionLevel => BaseMaxAscensionAllowed + _ascensionLevelProperties.Length;
    internal static int MaxAscensionAllowed => LastGlutonAscensionLevel;
    
    // 5
    internal static int BaseMaxBlitzAscensionAllowed;
    // 11
    internal static int FirstGlutonBlitzAscensionLevel => BaseMaxAscensionAllowed + 1;
    // 15
    internal static int LastGlutonBlitzAscensionLevel => BaseMaxAscensionAllowed + _blitzAscensionLevelProperties.Length;
    // 10
    internal static int MaxBlitzAscensionAllowed => BaseMaxBlitzAscensionAllowed + _blitzAscensionLevelProperties.Length;

    private static readonly Dictionary<int, AscensionLevel> _levelToAscensionMap = new();
    private static readonly Dictionary<int, AscensionLevel> _levelToBlitzAscensionMap = new();
    
    private static readonly Dictionary<AscensionLevel, string> _ascensionNames = new();
    private static readonly Dictionary<AscensionLevel, string> _blitzAscensionNames = new();

    private static readonly List<AscensionLevel> _ascensionLevels = [];
    private static readonly List<AscensionLevel> _blitzAscensionLevels = [];

    public static void Initialize() {
        for (var ascensionLevel = FirstGlutonAscensionLevel; ascensionLevel <= LastGlutonAscensionLevel; ascensionLevel++) {
            var ascensionLevelProperty = _ascensionLevelProperties[ascensionLevel - FirstGlutonAscensionLevel];
            ascensionLevelProperty.SetValue(null, ascensionLevel);
            var ascension = ascensionLevelProperty.GetValue(null) as AscensionLevel? ?? throw new Exception($"[GlutonsAscensions] Custom enum field {ascensionLevelProperty.Name} is not an AscensionLevel enum value");
            AddAscension(ascension, ascensionLevel, ascensionLevelProperty.Name);
        }
        foreach (var ascensionLevelProperty in _ascensionLevelProperties) {
            if ((int) (ascensionLevelProperty.GetValue(null) ?? 0) == 0) {
                throw new Exception($"[GlutonsAscensions] Custom enum field {ascensionLevelProperty.Name} is not initialized: ({ascensionLevelProperty.GetValue(null)})");
            }
        }
        Logger.Info($"Initialized {_ascensionLevels.Count} ascensions: {_ascensionLevels.Join(value => $"{_ascensionNames[value]} ({(int) value})")}");
        
        InitializeBlitz();
        
        _initialized = true;
    }

    private static void InitializeBlitz() {
        for (var ascensionLevel = FirstGlutonBlitzAscensionLevel; ascensionLevel <= LastGlutonBlitzAscensionLevel; ascensionLevel++) {
            var blitzAscensionLevelProperty = _blitzAscensionLevelProperties[ascensionLevel - FirstGlutonBlitzAscensionLevel];
            blitzAscensionLevelProperty.SetValue(null, ascensionLevel);
            var ascension = blitzAscensionLevelProperty.GetValue(null) as AscensionLevel? ?? throw new Exception($"[GlutonsAscensions] Custom enum field {blitzAscensionLevelProperty.Name} is not an AscensionLevel enum value");
            AddBlitzAscension(ascension, ascensionLevel - BaseMaxBlitzAscensionAllowed, blitzAscensionLevelProperty.Name);
        }
        foreach (var blitzAscensionLevelProperty in _blitzAscensionLevelProperties) {
            if ((int) (blitzAscensionLevelProperty.GetValue(null) ?? 0) == 0) {
                throw new Exception($"[GlutonsAscensions] Custom enum field {blitzAscensionLevelProperty.Name} is not initialized: ({blitzAscensionLevelProperty.GetValue(null)})");
            }
        }
        Logger.Info($"Initialized {_blitzAscensionLevels.Count} Blitz ascensions: {_blitzAscensionLevels.Join(value => $"{_blitzAscensionNames[value]} ({(int) value})")}");
    }

    private static void AddAscension(AscensionLevel ascension, int level, string name) {
        _ascensionLevels.Add(ascension);
        _ascensionNames[ascension] = name;
        _levelToAscensionMap[level] = ascension;
    }

    private static void AddBlitzAscension(AscensionLevel ascension, int level, string name) {
        _blitzAscensionLevels.Add(ascension);
        _blitzAscensionNames[ascension] = name;
        _levelToBlitzAscensionMap[level] = ascension;
    }

    internal static void UpdateMaxAscensionAllowed(ref int maxAscensionAllowed) {
        if (maxAscensionAllowed < BaseMaxAscensionAllowed) {
            throw new Exception($"[GlutonsAscensions] Max ascension allowed was attempted to be set lower than previous value of {BaseMaxAscensionAllowed}: {maxAscensionAllowed}");
        }

        if (maxAscensionAllowed > BaseMaxAscensionAllowed) {
            BaseMaxAscensionAllowed = maxAscensionAllowed;
            Logger.Info($"Updated max ascension allowed to {MaxAscensionAllowed}");
        }

        maxAscensionAllowed = MaxAscensionAllowed;
    }
    
    internal static void UpdateMaxBlitzAscensionAllowed(ref int maxBlitzAscensionAllowed) {
        if (maxBlitzAscensionAllowed < BaseMaxBlitzAscensionAllowed) {
            throw new Exception($"[GlutonsAscensions] Max Blitz ascension allowed was attempted to be set lower than previous value of {BaseMaxBlitzAscensionAllowed}: {maxBlitzAscensionAllowed}");
        }

        if (maxBlitzAscensionAllowed > BaseMaxBlitzAscensionAllowed) {
            BaseMaxBlitzAscensionAllowed = maxBlitzAscensionAllowed;
            Logger.Info($"Updated max Blitz ascension allowed to {MaxBlitzAscensionAllowed}");
        }

        maxBlitzAscensionAllowed = MaxBlitzAscensionAllowed;
    }

    private static void AssertInitialized() {
        if (!_initialized) throw new Exception("[GlutonsAscensions] GlutonsAscensionLevel was not initialized");
    }
    
    public static bool IsGlutonsAscensionLevel(int level, int gameMode = 0) {
        AssertInitialized();
        return gameMode == BetaCompatHelpers.GameModeBlitz
            ? level > BaseMaxBlitzAscensionAllowed && level <= MaxBlitzAscensionAllowed
            : level >= FirstGlutonAscensionLevel && level <= LastGlutonAscensionLevel;
    }

    public static bool IsGlutonsAscension(AscensionLevel ascension, int gameMode = 0) {
        AssertInitialized();
        return gameMode == BetaCompatHelpers.GameModeBlitz
            ? _blitzAscensionLevels.Contains(ascension)
            : _ascensionLevels.Contains(ascension);
    }

    public static AscensionLevel? LevelToAscension(int level, int gameMode = 0) {
        AssertInitialized();
        if (IsGlutonsAscensionLevel(level, gameMode)) {
            return gameMode == BetaCompatHelpers.GameModeBlitz
                ? _levelToBlitzAscensionMap.TryGetValue(level, out var ascension) ? ascension : null
                : _levelToAscensionMap.TryGetValue(level, out ascension) ? ascension : null;
        }
        return (AscensionLevel) level;
    }

    public static string? NameOf(AscensionLevel ascension, int gameMode = 0) {
        AssertInitialized();
        if (IsGlutonsAscension(ascension, gameMode)) {
            return gameMode == BetaCompatHelpers.GameModeBlitz
                ? _blitzAscensionNames.GetValueOrDefault(ascension)
                : _ascensionNames.GetValueOrDefault(ascension);
        }
        return ascension.ToString();
    }
}