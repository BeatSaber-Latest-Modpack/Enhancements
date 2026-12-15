using HarmonyLib;
using System;
using UnityEngine;

namespace Enhancements.Volume
{
    [HarmonyPatch(typeof(SongPreviewPlayer), nameof(SongPreviewPlayer.CrossfadeTo), argumentTypes: new Type[] { typeof(AudioClip), typeof(float), typeof(float), typeof(float), typeof(bool), typeof(Action) })]
    internal class PreviewPatcher
    {
        internal static float BackgroundScale { get; private set; } = 1f;

        internal static void Postfix(ref float ____volumeScale, bool isDefault)
        {
            if (isDefault)
            {
                BackgroundScale = ____volumeScale;
                ____volumeScale *= Config.Value.Volume.MenuBackground;
            }
            else
            {
                ____volumeScale = Config.Value.Volume.SongPreview;
            }
        }
    }

    [HarmonyPatch(typeof(AudioPitchGainEffect), nameof(AudioPitchGainEffect.StartEffect))]
    internal class FixGain
    {
        internal static void Prefix(ref float volumeScale)
        {
            volumeScale *= Config.Value.Volume.Music;
        }
    }
}