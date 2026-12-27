using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public static class Studio {
    [MenuItem("Dojo/Configure iPad")]
    public static void Configure(){
        PlayerSettings.productName="Macaw Dojo";
        PlayerSettings.iOS.targetDevice=iOSTargetDevice.iPadOnly;
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToLandscapeLeft=true;
        PlayerSettings.allowedAutorotateToLandscapeRight=true;
        PlayerSettings.allowedAutorotateToPortrait=true;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown=true;
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Studio.unity",true)};
        AssetDatabase.SaveAssets();
    }
    [MenuItem("Dojo/Validate routines")]
    public static void Validate(){
        var seen=new HashSet<string>();
        for(int id=0;id<Form.Count;id++){
            string key="";
            for(int beat=0;beat<3;beat++)key+=Form.Label(Form.Code(id,beat))+"|";
            if(!seen.Add(key))throw new System.Exception("Duplicate "+id);
        }
        if(!Resources.Load<Shader>("Plume") || seen.Count!=46656)
            throw new System.Exception("Check shader and routine count");
        Debug.Log("Verified "+seen.Count+" routines and Plume shader");
    }
}
