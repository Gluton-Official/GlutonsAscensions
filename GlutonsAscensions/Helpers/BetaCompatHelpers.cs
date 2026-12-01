using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using BaseLib.Extensions;
using BaseLib.Utils;
using Godot;
using HarmonyLib;
using JetBrains.Annotations;
using MegaCrit.Sts2.Core.Debug;
using MegaCrit.Sts2.Core.Entities.Merchant;
using MegaCrit.Sts2.Core.Entities.UI;
using MegaCrit.Sts2.Core.Nodes.GodotExtensions;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves;

namespace GlutonsAscensions.Helpers;

public static class BetaCompatHelpers {
    public static readonly SemanticVersion VERSION_113 = new(0, 113, 0);

    public static readonly Type? GameModeType =
        GetTypeByVersion("MegaCrit.Sts2.Core.Runs.GameMode", SupportsBlitz);
    public static int? GameModeNone { get; } = GameModeType?.ParseEnum("None");
    public static int? GameModeBlitz { get; } = GameModeType?.ParseEnum("Blitz");

    public static readonly Type? BlitzEntryStatusType =
        GetTypeByVersion("MegaCrit.Sts2.Core.Entities.Merchant.BlitzMerchantEntry+BlitzEntryStatus", SupportsBlitz);
    public static int? BlitzEntryStatusAvailable { get; } = BlitzEntryStatusType?.ParseEnum("Available");
    public static int? BlitzEntryStatusDisabled { get; } = BlitzEntryStatusType?.ParseEnum("Disabled");
    
    public static readonly Type? BlitzMerchantEntryTypeType =
        GetTypeByVersion("MegaCrit.Sts2.Core.Entities.Merchant.BlitzMerchantEntryType", SupportsBlitz);
    public static int? BlitzMerchantEntryTypeCardTransform { get; } = BlitzMerchantEntryTypeType?.ParseEnum("CardTransform");
    public static int? BlitzMerchantEntryTypeCardRemoval { get; } = BlitzMerchantEntryTypeType?.ParseEnum("CardRemoval");
    
    public static readonly Type? NBlitzMerchantSlotType =
        GetTypeByVersion("MegaCrit.Sts2.Core.Nodes.Screens.Shops.NBlitzMerchantSlot", SupportsBlitz);

    public static readonly Type? NDreadScreenType = 
        GetTypeByVersion("MegaCrit.Sts2.Core.Nodes.Screens.Dread.NDreadScreen", SupportsDread);
    
    public static readonly Type? BlitzMerchantEntryType =
        GetTypeByVersion("MegaCrit.Sts2.Core.Entities.Merchant.BlitzMerchantEntry", SupportsBlitz);
    public static readonly Type? BlitzMerchantCardRemovalEntryType = 
        GetTypeByVersion("MegaCrit.Sts2.Core.Entities.Merchant.BlitzMerchantCardRemovalEntry", SupportsBlitz);
    public static readonly Type? BlitzMerchantCardTransformEntryType = 
        GetTypeByVersion("MegaCrit.Sts2.Core.Entities.Merchant.BlitzMerchantCardTransformEntry", SupportsBlitz);

    private static readonly VersionDependentProperty<ProgressState, int> MaxBlitzAscensionProperty =
        new("MaxBlitzAscension", SupportsBlitz);
    private static readonly VersionDependentProperty<ProgressState, int> PreferredBlitzAscensionProperty =
        new("PreferredBlitzAscension", SupportsBlitz);

    private static readonly VersionDependentField<NAscensionPanel, MultiplayerUiMode> UiModeField =
        new("_uiMode", "_mode", SupportsBlitz);
    private static readonly VersionDependentField<NAscensionPanel, int> NAscensionPanelGameModeField =
        new("_gameMode", SupportsBlitz);

    private static readonly VersionDependentProperty<IRunState, int> RunStateGameModeProperty =
        new("GameMode", SupportsBlitz);

    private static readonly VersionDependentProperty<MerchantInventory, int> BlitzChoicesRemainingProperty =
        new("BlitzChoicesRemaining", () => IsAtLeastVersion(VERSION_113));
    private static readonly VersionDependentProperty<MerchantInventory, IReadOnlyList<object>> BlitzEntriesProperty =
        new("BlitzEntries", SupportsBlitz);
    
    public static readonly VersionDependentMethod<object> BlitzMerchantEntrySetDisabledMethod =
        new(BlitzMerchantEntryType!, "SetDisabled", SupportsBlitz);
    public static readonly VersionDependentProperty<object, int> BlitzMerchantEntryStatusProperty =
        new(BlitzMerchantEntryType!, "Status", SupportsBlitz);
    public static readonly VersionDependentProperty<object, int> BlitzMerchantEntryMerchantEntryTypeProperty =
        new(BlitzMerchantEntryType!, "MerchantEntryType", SupportsBlitz);

    public static readonly VersionDependentField<object, object> NBlitzMerchantSlotBlitzEntry =
        new(NBlitzMerchantSlotType!, "_blitzEntry", SupportsBlitz);
    public static readonly VersionDependentField<object, bool> NBlitzMerchantSlotAlreadyDisabled =
        new(NBlitzMerchantSlotType!, "_alreadyDisabled", SupportsBlitz);
    public static readonly VersionDependentField<object, NClickableControl> NBlitzMerchantSlotHitbox =
        new(NBlitzMerchantSlotType!, "_hitbox", SupportsBlitz);
    
    private static readonly VersionDependentField<NMerchantInventory, Control?> BlitzContainerField =
        new("_blitzContainer", SupportsBlitz);
    
    public static int? GameMode => RunManager.Instance.State?.BetaCompatGameMode;
    
    public static bool IsBlitz() => GameMode != null && GameMode == GameModeBlitz;
    
    public static bool SupportsBlitz() => IsAtLeastVersion(VERSION_113);
    public static bool SupportsDread() => IsAtLeastVersion(VERSION_113);

    extension(IRunState runState) {
        public int? BetaCompatGameMode => RunStateGameModeProperty.GetValueOrNull(runState);
    }

    extension(NAscensionPanel ascensionPanel) {
        public MultiplayerUiMode BetaCompatUiMode => UiModeField.GetValue(ascensionPanel);
        public int? BetaCompatGameMode => NAscensionPanelGameModeField.GetValue(ascensionPanel);
    }

    extension(MerchantInventory merchantInventory) {
        public int BetaCompatBlitzChoicesRemaining {
            get => BlitzChoicesRemainingProperty.GetValueOrDefault(merchantInventory);
            set => BlitzChoicesRemainingProperty.TrySetBackingField(merchantInventory, value);
        }
        
        public IReadOnlyList<object> BetaCompatBlitzEntries => BlitzEntriesProperty.GetValueOrDefault(merchantInventory, []);
    }

    extension(NMerchantInventory nMerchantInventory) {
        public Control? BetaCompatBlitzContainer => BlitzContainerField.GetValueOrNull(nMerchantInventory);
    }

    extension(ProgressState progressState) {
        public int BetaCompatMaxBlitzAscension {
            get => MaxBlitzAscensionProperty.GetValueOrDefault(progressState);
            set => MaxBlitzAscensionProperty.TrySetValue(progressState, value);
        }
        public int BetaCompatPreferredBlitzAscension {
            get => PreferredBlitzAscensionProperty.GetValueOrDefault(progressState);
            set => PreferredBlitzAscensionProperty.TrySetValue(progressState, value);
        }
    }

    public static bool IsAtLeastVersion(SemanticVersion version) => BetaMainCompatibility.Version.GreaterThanOrEqual(version);
    public static bool IsBeforeVersion(SemanticVersion version) => BetaMainCompatibility.Version.LessThan(version);

    public static MethodInfo GetVersionDependentMethodInfo<T>(string methodName, string fallbackMethodName, Func<bool> existsPredicate) {
        return existsPredicate() ? AccessTools.Method(typeof(T), methodName) : AccessTools.Method(typeof(T), fallbackMethodName);
    }

    public static Type GetBetaType(
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]
        [LanguageInjection("csharp", Prefix = "typeof(", Suffix = ")")]
        string fullyQualifiedTypeName
    ) => AccessTools.TypeByName(fullyQualifiedTypeName) ?? throw new Exception($"Beta type {fullyQualifiedTypeName} not found");

    public static bool TryGetBetaType(
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] [LanguageInjection("csharp", Prefix = "typeof(", Suffix = ")")] string fullyQualifiedTypeName,
        [NotNullWhen(true)] out Type? betaType
    ) {
        betaType = AccessTools.TypeByName(fullyQualifiedTypeName);
        if (betaType is null) GlutonsAscensionsMod.Logger.Debug($"Beta type {fullyQualifiedTypeName} not found");
        return betaType is not null;
    }

    public static bool TryGetBetaMethod(Type type, string methodName, [NotNullWhen(true)] out MethodBase? betaMethod) {
        betaMethod = AccessTools.Method(type, methodName);
        if (betaMethod is null) GlutonsAscensionsMod.Logger.Debug($"Beta method {type.FullName}:{methodName} not found");
        return betaMethod is not null;
    }

    public static bool TryGetBetaMethod(
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] [LanguageInjection("csharp", Prefix = "typeof(", Suffix = ")")] string fullyQualifiedTypeName,
        string methodName,
        [NotNullWhen(true)] out MethodBase? betaMethod
    ) {
        if (TryGetBetaType(fullyQualifiedTypeName, out var type)) {
            return TryGetBetaMethod(type, methodName, out betaMethod);
        }
        betaMethod = null;
        return false;
    }

    public static Type? GetTypeByVersion(string typeName, Func<bool> existsPredicate) =>
        existsPredicate() ? AccessTools.TypeByName(typeName) : null;
    public static Type GetTypeByVersion(string typeName, string fallbackTypeName, Func<bool> existsPredicate) =>
        existsPredicate() ? AccessTools.TypeByName(typeName) : AccessTools.TypeByName(fallbackTypeName);
}

public class VersionDependentField<T, R> where T : notnull {
    private readonly FieldInfo? _fieldInfo;
        
    public VersionDependentField(string fieldName, Func<bool> existsPredicate) {
        _fieldInfo = existsPredicate() ? AccessTools.Field(typeof(T), fieldName) : null;
    }
    
    public VersionDependentField(Type type, string fieldName, Func<bool> existsPredicate) {
        _fieldInfo = existsPredicate() ? AccessTools.Field(type, fieldName) : null;
    }
        
    public VersionDependentField(string fieldName, string fallbackFieldName, Func<bool> existsPredicate) {
        _fieldInfo = existsPredicate() ? AccessTools.Field(typeof(T), fieldName) : AccessTools.Field(typeof(T), fallbackFieldName);
    }
    
    public R GetValue(T owner) => (R) _fieldInfo!.GetValue(owner)!;

    public R? GetValueOrNull(T owner) => (R?) _fieldInfo?.GetValue(owner);
        
    public R GetValueOrDefault(T owner, R defaultValue = default!) => 
        _fieldInfo is not null ? (R) _fieldInfo.GetValue(owner)! : defaultValue;
        
    public bool TryGetValue(T owner, out R value) {
        value = _fieldInfo is not null ? (R) _fieldInfo.GetValue(owner)! : default!;
        return _fieldInfo is not null;
    }
        
    public bool TrySetValue(T owner, R value) {
        _fieldInfo?.SetValue(owner, value);
        return _fieldInfo is not null;
    }
}

public class VersionDependentProperty<T, R> where T : notnull {
    public PropertyInfo? PropertyInfo { get; }
    
    public VersionDependentProperty(string propertyName, Func<bool> existsPredicate) {
        PropertyInfo = existsPredicate() ? AccessTools.Property(typeof(T), propertyName) : null;
    }
    
    public VersionDependentProperty(Type type, string propertyName, Func<bool> existsPredicate) {
        PropertyInfo = existsPredicate() ? AccessTools.Property(type, propertyName) : null;
    }

    public R? GetValueOrNull(T owner) => (R?) PropertyInfo?.GetValue(owner);
        
    public R GetValueOrDefault(T owner, R defaultValue = default!) => 
        PropertyInfo is not null ? (R) PropertyInfo.GetValue(owner)! : defaultValue;
        
    public bool TryGetValue(T owner, out R value) {
        // var getter = PropertyInfo?.GetGetMethod(true);
        // value = getter is not null ? (R) getter.Invoke(owner, null)! : default!;
        // return getter is not null;
        value = PropertyInfo is not null ? (R) PropertyInfo.GetValue(owner)! : default!;
        return PropertyInfo is not null;
    }
        
    public bool TrySetValue(T owner, R value) {
        PropertyInfo?.SetValue(owner, value);
        return PropertyInfo is not null;
    }

    public bool TrySetBackingField(T owner, R value) {
        if (PropertyInfo is null) return false;
        if (typeof(T).IsStruct()) {
            GlutonsAscensionsMod.Logger.Error($"Attempted to set backing field of non-ref struct {typeof(T).FullName}, use {nameof(TrySetStructBackingField)} instead");
            return false;
        }
        PropertyInfo.SetBackingField(owner, value);
        return PropertyInfo is not null;
    }

    public bool TrySetStructBackingField(ref T owner, R value) {
        if (PropertyInfo is null) return false;
        if (!typeof(T).IsStruct()) throw new Exception($"[GlutonsAscensions] Attempted to set backing field of non-struct ref type: {typeof(T).FullName}");
        
        var boxedOwner = (object) owner;
        PropertyInfo.SetBackingField(boxedOwner, value);
        owner = (T) boxedOwner;
        return true;
    }
}

public class VersionDependentMethod<T> where T : notnull {
    public MethodInfo? MethodInfo { get; }

    public VersionDependentMethod(string methodName, Func<bool> existsPredicate) {
        MethodInfo = existsPredicate() ? AccessTools.Method(typeof(T), methodName) : null;   
    }
    
    public VersionDependentMethod(Type type, string methodName, Func<bool> existsPredicate) {
        MethodInfo = existsPredicate() ? AccessTools.Method(type, methodName) : null;   
    }
    
    public VersionDependentMethod(string methodName, string fallbackMethodName, Func<bool> existsPredicate) {
        MethodInfo = existsPredicate() ? AccessTools.Method(typeof(T), methodName) : AccessTools.Method(typeof(T), fallbackMethodName);   
    }
    
    public R? Invoke<R>(T owner, params object?[] args) => (R?) MethodInfo?.Invoke(owner, args);
    
    public void Invoke(T owner, params object?[] args) {
        MethodInfo?.Invoke(owner, args);
    }
}