using System;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace FavoriteColorPicker;

/// <summary>Bio Tab+ draws its own identity-tag swatch with no click handler; while those tags draw, a rounded rect in the pawn's favorite color acts as the picker button.</summary>
[HarmonyPatch]
public static class Patch_BioTabPlus_DrawIdentityTags
{
    internal static Pawn? CurrentPawn;

    public static bool Prepare()
    {
        if (CardType() == null)
        {
            return false;
        }

        Log.Message("[Favorite Color Picker] Bio Tab+ detected; favorite-color swatch will be clickable.");
        return true;
    }

    public static MethodBase? TargetMethod()
    {
        return AccessTools.Method(CardType(), "DrawIdentityTags");
    }

    public static void Prefix(Pawn pawn)
    {
        CurrentPawn = pawn;
    }

    public static void Postfix()
    {
        CurrentPawn = null;
    }

    internal static Type? CardType()
    {
        return AccessTools.TypeByName("BioTabEnhanced.EnhancedCharacterCard");
    }
}
