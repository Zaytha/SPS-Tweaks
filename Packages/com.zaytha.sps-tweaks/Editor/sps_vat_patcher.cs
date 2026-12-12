#if UNITY_EDITOR
using UnityEditor;
using System.IO;
using UnityEngine;
using System.Linq;

[InitializeOnLoad]
public class VATSPSPatcher
{
    [MenuItem("Tools/Zaytha's SPS Tweaks/Patch")]
    public static void RunPatcher()
    {
        EditorUtility.DisplayDialog(
            "Zaytha SPS Tweaks", 
            "This patch is no longer needed to install the ZHomo. The lastest files on Jinxxy have behavior added to the shader.\n\nDue to a licensing change with vrcfury, this is the only way to upload the ZHomo now, sorry.", 
            "Got it."
        );
    }
}
#endif