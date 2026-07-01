using System;
using HarmonyLib;
using KMod;
using PeterHan.PLib.Core;
using PeterHan.PLib.Options;


namespace 房间大小修改
{
    public class ModLoad : UserMod2
    {
        public override void OnLoad(Harmony harmony)
        {
            base.OnLoad(harmony);
            PUtil.InitLibrary(true);
            //LocString.CreateLocStringKeys(typeof(UII), "STRINGS.");
            new POptions().RegisterOptions(this, typeof(TestModSettings1));
        }
    }
}
