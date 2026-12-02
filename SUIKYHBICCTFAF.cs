using HarmonyLib;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Util;

namespace SUIKYHBICCTFAF;

public class SUIKYHBICCTFAFSystem : ModSystem
{
    static ICoreClientAPI capi;
    Harmony harmony;

    public override bool ShouldLoad(EnumAppSide forSide) => forSide == EnumAppSide.Client;

    public override void StartClientSide(ICoreClientAPI api)
    {
        capi = api;
        harmony = new Harmony(Mod.Info.ModID);
        harmony.Patch(AccessTools.Method(typeof(EntityTalkUtil), nameof(EntityTalkUtil.Talk)),
            prefix: new HarmonyMethod(typeof(SUIKYHBICCTFAFSystem), nameof(BeforeTalk)));
    }

    public override void Dispose() => harmony?.UnpatchAll(Mod.Info.ModID);

    // Starvation hits for 0.125 every 6s, and player.json plays smallhurt for hits of 2 or less
    // Other small hits go quiet too while saturation is 0
    static bool BeforeTalk(EnumTalkType talkType, Entity ___entity) =>
        talkType != EnumTalkType.Smallhurt || ___entity != capi.World.Player?.Entity
        || !(___entity.WatchedAttributes.GetTreeAttribute("hunger")?.GetFloat("currentsaturation") <= 0);
}
