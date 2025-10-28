using HarmonyLib;
using MelonLoader;
using Monitor;

[assembly: MelonInfo(typeof(TapInHoldFixLikeUTAGE.TapInHoldFixMod), "TapInHoldFixLikeUTAGE", "1.0.0", "ds_xiaoyi")]
[assembly: MelonGame("SEGA", "maimai DX")]

namespace TapInHoldFixLikeUTAGE
{
    //让普通模式也能像宴会场一样，在 Hold 音符期间正常判定其他音符
    public class TapInHoldFixMod : MelonMod
    {
        public override void OnInitializeMelon()
        {
            LoggerInstance.Msg("TapInHoldFixLikeUTAGE 已加载!");
        }

        [HarmonyPatch(typeof(NoteBase), "IsJudgeNote")]
        public class IsJudgeNotePatch
        {
            //Prefix 补丁
            [HarmonyPrefix]
            public static bool Prefix(NoteBase __instance, ref bool __result)
            {
                __result = !__instance.IsEnd();
                
                return false;
            }
        }
    }
}

