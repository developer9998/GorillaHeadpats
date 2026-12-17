using GorillaHeadpats.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace GorillaHeadpats.Behaviours;

internal class PetCollider : MonoBehaviour
{
    public PetPlayer Player;

    private static readonly Dictionary<SoundCategory, Tuple<SoundType, SoundType>> _sounds = new()
    {
        { SoundCategory.Default, Tuple.Create(SoundType.Standard, SoundType.None) },
        { SoundCategory.Raccoon, Tuple.Create(SoundType.RacoonSqueeze, SoundType.RacoonRelease) },
        { SoundCategory.Sponge, Tuple.Create(SoundType.SpongeSqueeze, SoundType.SpongeRelease) },
        { SoundCategory.Cat, Tuple.Create(SoundType.KittySqueeze, SoundType.KittyRelease) },
        { SoundCategory.Penguin, Tuple.Create(SoundType.PenguinRelease, SoundType.PenguinSqueeze) },
        { SoundCategory.Duck, Tuple.Create(SoundType.DuckRelease, SoundType.DuckSqueeze) }
    };

    private bool activated;

    public async void OnTriggerEnter(Collider collider)
    {
        if (collider.TryGetComponent(out GorillaTriggerColliderHandIndicator component) && !activated)
        {
            activated = true;
            await Pet(component.isLeftHand);
            activated = false;
        }
    }

    public async Task Pet(bool isLeftHand)
    {
        float amplitude = Mathf.Clamp(Plugin.Amplitude.Value, 0f, 1f);
        if (!Mathf.Approximately(amplitude, 0f)) GorillaTagger.Instance.StartVibration(isLeftHand, amplitude, GorillaTagger.Instance.tapHapticDuration);

        try
        {
            Tuple<SoundType, SoundType> sounds = _sounds[Plugin.Category.Value];
            Player.PlaySound(sounds.Item1, isLeftHand);
            await Task.Delay(125);
            Player.PlaySound(sounds.Item2, isLeftHand);
        }
        catch(Exception)
        {
            
        }
    }
}
