using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.HoverTips;

namespace GlutonsAscensions.Helpers;

public static class HoverTipExtensions {
    private static readonly PropertyInfo _hoverTipIsDebuffProperty = AccessTools.DeclaredProperty(typeof(HoverTip), nameof(HoverTip.IsDebuff));
    
    extension(ref HoverTip hoverTip) {
        public void SetIsDebuff(bool value) {
            object boxedHoverTip = hoverTip;
            _hoverTipIsDebuffProperty.SetBackingField(boxedHoverTip, value);
            hoverTip = (HoverTip) boxedHoverTip;
        }
    }
}
