using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using MoonVault;

public static class VaultPrefabs
{
    const string Folder="Assets/Resources/Prefabs";
    const string Path="Assets/Scenes/MoonVault.unity";
    static Sprite Art(string key) {return AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/Art/"+key+".png");}

    static void Picture(string name,string key,int w,int h) {
        string file=Folder+"/"+name+".prefab";
        if(AssetDatabase.LoadAssetAtPath<GameObject>(file))return;
        var r=VaultCanvas.Node(null,name,0,0,w,h);
        var img=r.gameObject.AddComponent<Image>();img.raycastTarget=false;img.sprite=Art(key);
        PrefabUtility.SaveAsPrefabAsset(r.gameObject,file);
        Object.DestroyImmediate(r.gameObject);
    }

    [MenuItem("Moon Vault/Prepare prefabs")]
    public static void Create() {
        if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Resources","Prefabs");
        Picture("Hero","Actors/Hero0",61,72);
        Picture("Coin","Loot/Coin",28,32);
        Picture("Enemy","Actors/Guard",64,46);
        var scene=UnityEngine.SceneManagement.SceneManager.GetSceneByPath(Path);
        bool opened=!scene.isLoaded;
        if(opened) scene=EditorSceneManager.OpenScene(Path,OpenSceneMode.Additive);
        try {
            if(scene.isDirty)throw new System.Exception("Save MoonVault.unity before building.");
            foreach(var root in scene.GetRootGameObjects()) if(root.GetComponent<Canvas>())return;
            var canvas=new GameObject("Game Canvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(canvas,scene);
            canvas.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
            var scale=canvas.GetComponent<CanvasScaler>();
            scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scale.referenceResolution=new Vector2(1440,810);
            scale.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
            var frame=VaultCanvas.Node(canvas.transform,"Base 16x9",0,0,1440,810);
            frame.anchorMin=frame.anchorMax=new Vector2(.5f,.5f);
            frame.anchoredPosition=Vector2.zero;
            frame.gameObject.AddComponent<RectMask2D>();
            var bg=VaultCanvas.Node(frame,"Backdrop",720,405,1440,810).gameObject.AddComponent<Image>();
            bg.sprite=Art("World/MoonCity");bg.raycastTarget=false;
            foreach(string layer in new[]{"Platforms","Actors","Interface","Effects","Dialogs"})
                VaultCanvas.Node(frame,layer,720,405,1440,810);
            EditorSceneManager.SaveScene(scene,Path);
        } finally {if(opened)EditorSceneManager.CloseScene(scene,true);}
    }
}
