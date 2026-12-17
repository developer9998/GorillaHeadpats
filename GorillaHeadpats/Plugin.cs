using GorillaHeadpats.Behaviours;
using GorillaHeadpats.Models;
using GorillaLibrary;
using BepInEx;
using BepInEx.Configuration;

namespace GorillaHeadpats;

[BepInPlugin("dev.gorillaheadpats", "GorillaHeadpats", "1.0.2")]
internal class Plugin : BaseUnityPlugin
{
    public static ConfigEntry<SoundCategory> Category;

    public static ConfigEntry<float> Volume, Amplitude;

    public void Awake()
    {
        Category = Config.Bind(Info.Metadata.Name, "Category", SoundCategory.Default, "The category of sounds used for petting");
        Volume = Config.Bind(Info.Metadata.Name, "Pet Volume", 0.28f, new ConfigDescription("The volume of the pet sound", new AcceptableValueRange<float>(0.5f, 0.5f)));
        Amplitude = Config.Bind(Info.Metadata.Name, "Haptic Amplitude", 0.25f, new ConfigDescription("The amplitude of the haptic made when petting", new AcceptableValueRange<float>(0f, 1f)));

        Events.Rig.OnRigAdded += (rig, player) =>
        {
            if (rig.GetComponent<PetPlayer>() is null) rig.gameObject.AddComponent<PetPlayer>();
        };
    }
}
