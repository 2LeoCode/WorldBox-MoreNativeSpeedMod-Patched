using HarmonyLib;
using NCMS;
using static MapBox;
using UnityEngine;

namespace MoreNativeSpeed{
    [ModEntry]
    class Main : MonoBehaviour{
        void Awake(){
            Harmony.CreateAndPatchAll(typeof(SpeedModifier));
            Traverse.Create(MapBox.instance.selected_buttons.clockButton.sizeButtons.transform.GetChild(5).GetComponent<PowerButton>()).Method("init").GetValue();
        }
    }
}
