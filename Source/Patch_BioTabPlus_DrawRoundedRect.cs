using System;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace FavoriteColorPicker;

[HarmonyPatch]
public static class Patch_BioTabPlus_DrawRoundedRect
{
    public static bool Prepare()
    {
        return Patch_BioTabPlus_DrawIdentityTags.CardType() != null;
    }

    public static MethodBase? TargetMethod()
    {
        return AccessTools.Method(Patch_BioTabPlus_DrawIdentityTags.CardType(), "DrawRoundedRect");
    }

    public static void Postfix(Rect rect, Color color)
    {
        Pawn? pawn = Patch_BioTabPlus_DrawIdentityTags.CurrentPawn;
        ColorDef? favorite = pawn?.story?.favoriteColor;
        if (favorite == null || !color.IndistinguishableFrom(favorite.color))
        {
            return;
        }

        FavoriteColorUi.TryMakeRectClickable(rect, pawn!);
    }
}
