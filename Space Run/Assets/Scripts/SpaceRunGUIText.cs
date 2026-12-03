using UnityEngine;

/// <summary>Keep IMGUI text the same color when hovered, pressed, or focused.</summary>
public static class SpaceRunGUIText
{
    public static GUIStyle KeepColor(GUIStyle style)
    {
        Color color = style.normal.textColor;
        style.hover.textColor = color;
        style.active.textColor = color;
        style.focused.textColor = color;
        style.onNormal.textColor = color;
        style.onHover.textColor = color;
        style.onActive.textColor = color;
        style.onFocused.textColor = color;
        return style;
    }
}
