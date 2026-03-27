using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;
using static MapBox;
using static Config;
using static AssetManager;
using ModDeclaration;
using UnityEngine.EventSystems;

namespace MoreNativeSpeed { 
    public static class SpeedModifier {
    public static Image CurrentSpeedIcon = null;

    public static Sprite iconClockX10 = Mod.EmbededResources.LoadSprite("MoreNativeSpeed.Resources.iconClockX10.png");
    public static Sprite iconClockX15 = Mod.EmbededResources.LoadSprite("MoreNativeSpeed.Resources.iconClockX15.png");
    public static Sprite iconClockX20 = Mod.EmbededResources.LoadSprite("MoreNativeSpeed.Resources.iconClockX20.png");
    public static Sprite iconClockX30 = Mod.EmbededResources.LoadSprite("MoreNativeSpeed.Resources.iconClockX30.png");
    public static Sprite iconClockX50 = Mod.EmbededResources.LoadSprite("MoreNativeSpeed.Resources.iconClockX50.png");
    public static Sprite iconClockX100 = Mod.EmbededResources.LoadSprite("MoreNativeSpeed.Resources.iconClockX100.png");
    public static Sprite iconClockX150 = Mod.EmbededResources.LoadSprite("MoreNativeSpeed.Resources.iconClockX150.png");
    public static Sprite iconClockX200 = Mod.EmbededResources.LoadSprite("MoreNativeSpeed.Resources.iconClockX200.png");
    public static Sprite iconClockX300 = Mod.EmbededResources.LoadSprite("MoreNativeSpeed.Resources.iconClockX300.png");
    public static Sprite iconClockX500 = Mod.EmbededResources.LoadSprite("MoreNativeSpeed.Resources.iconClockX500.png");
    public static Sprite iconClockX750 = Mod.EmbededResources.LoadSprite("MoreNativeSpeed.Resources.iconClockX750.png");
    public static Sprite iconClockX1000 = Mod.EmbededResources.LoadSprite("MoreNativeSpeed.Resources.iconClockX1000.png");
    public static Sprite iconClockX2000 = Mod.EmbededResources.LoadSprite("MoreNativeSpeed.Resources.iconClockX2000.png");
    
    static WorldTimeScaleAsset registerScale(string id, float multiplier) {
      var reference = AssetManager.time_scales.dict["x5"];
      var scale = new WorldTimeScaleAsset { id = id, multiplier = multiplier, ticks = reference.ticks, conway_ticks = reference.conway_ticks, sonic = reference.sonic, render_skip = reference.render_skip, path_icon = reference.path_icon, locale_key = reference.locale_key };

      AssetManager.time_scales.list.Add(scale);
      AssetManager.time_scales.dict[id] = scale;
      return scale;
    }

    static void registerButton(ref PowerButton __instance, int index, string label, Sprite icon, WorldTimeScaleAsset scale) {
        Vector3 space = __instance.transform.localPosition - MapBox.instance.selected_buttons.clockButton
                .sizeButtons.transform.GetChild(4).transform.localPosition;
        GameObject obj = GameObject.Instantiate(__instance.gameObject, __instance.transform.parent);
        obj.name = label;
        obj.transform.localPosition = __instance.transform.localPosition + space * (index - 5);
        obj.transform.GetChild(0).GetComponent<Text>().text = label;
        obj.transform.GetChild(1).gameObject.GetComponent<Image>().sprite = icon;
    }
    
    [HarmonyPostfix]
    [HarmonyPatch(typeof(PowerButton), "init")]
    public static void postInit(ref PowerButton __instance)
    {
        if (__instance.type == PowerButtonType.TimeScale && __instance.transform.name == "x5")
        {
            var x10 = registerScale("x10", 10f);
            var x15 = registerScale("x15", 15f);
            var x20 = registerScale("x20", 20f);
            var x30 = registerScale("x30", 30f);
            var x50 = registerScale("x50", 50f);
            var x100 = registerScale("x100", 100f);
            var x150 = registerScale("x150", 100f);
            var x200 = registerScale("x200", 200f);
            var x300 = registerScale("x300", 300f);
            var x500 = registerScale("x500", 500f);
            var x750 = registerScale("x750", 750f);
            var x1000 = registerScale("x1000", 1000f);
            var x2000 = registerScale("x2000", 2000f);

            registerButton(ref __instance, 6,  "x10",   iconClockX10,   x10);
            registerButton(ref __instance, 7,  "x15",   iconClockX15,   x15);
            registerButton(ref __instance, 8,  "x20",   iconClockX20,   x20);
            registerButton(ref __instance, 9,  "x30",   iconClockX30,   x30);
            registerButton(ref __instance, 10, "x50",   iconClockX50,   x50);
            registerButton(ref __instance, 11, "x100",  iconClockX100,  x100);
            registerButton(ref __instance, 12, "x150",  iconClockX150,  x150);
            registerButton(ref __instance, 13, "x200",  iconClockX200,  x200);
            registerButton(ref __instance, 14, "x300",  iconClockX300,  x300);
            registerButton(ref __instance, 15, "x500",  iconClockX500,  x500);
            registerButton(ref __instance, 16, "x750",  iconClockX750,  x750);
            registerButton(ref __instance, 17, "x1000", iconClockX1000, x1000);
            registerButton(ref __instance, 18, "x2000", iconClockX2000, x2000);
        }
    }
    [HarmonyPostfix]
    [HarmonyPatch(typeof(PowerClockButton), "Update")]
    public static void postUpdate(ref PowerClockButton __instance)
    {
        if (CurrentSpeedIcon == null)
            CurrentSpeedIcon = Traverse.Create(__instance).Field("currentSpeedIcon").GetValue() as Image;
        var clockIcon = PowerButton.get("clock").transform.GetChild(3).GetComponent<Image>();
        switch (__instance._latest_used) {
          case "x10":
            CurrentSpeedIcon.sprite = iconClockX10;
            clockIcon.sprite = iconClockX10;
            break;
          case "x15":
            CurrentSpeedIcon.sprite = iconClockX15;
            clockIcon.sprite = iconClockX15;
            break;
          case "x20":
            CurrentSpeedIcon.sprite = iconClockX20;
            clockIcon.sprite = iconClockX20;
            break;
          case "x30":
            CurrentSpeedIcon.sprite = iconClockX30;
            clockIcon.sprite = iconClockX30;
            break;
          case "x50":
            CurrentSpeedIcon.sprite = iconClockX50;
            clockIcon.sprite = iconClockX50;
            break;
          case "x100":
            CurrentSpeedIcon.sprite = iconClockX100;
            clockIcon.sprite = iconClockX100;
            break;
          case "x150":
            CurrentSpeedIcon.sprite = iconClockX150;
            clockIcon.sprite = iconClockX150;
            break;
          case "x200":
            CurrentSpeedIcon.sprite = iconClockX200;
            clockIcon.sprite = iconClockX200;
            break;
          case "x300":
            CurrentSpeedIcon.sprite = iconClockX300;
            clockIcon.sprite = iconClockX300;
            break;
          case "x500":
            CurrentSpeedIcon.sprite = iconClockX500;
            clockIcon.sprite = iconClockX500;
            break;
          case "x750":
            CurrentSpeedIcon.sprite = iconClockX750;
            clockIcon.sprite = iconClockX750;
            break;
          case "x1000":
            CurrentSpeedIcon.sprite = iconClockX1000;
            clockIcon.sprite = iconClockX1000;
            break;
          case "x2000":
            CurrentSpeedIcon.sprite = iconClockX2000;
            clockIcon.sprite = iconClockX2000;
            break;
        }
    }
  }
}
