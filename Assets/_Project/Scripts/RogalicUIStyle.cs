#if UNITY_EDITOR
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

internal static class RogalicUIStyle
{
    const string Root = "Assets/_Project/";
    const string Sheet = Root + "Art/UI/ui.png";
    static Dictionary<string,Sprite> sprites;
    static Color Ink => new Color32(67,45,66,255);
    static Color Cream => new Color32(255,239,199,255);
    static Color White => Color.white;

    static void Atlas()
    {
        var importer = (TextureImporter)AssetImporter.GetAtPath(Sheet);
        var factory = new SpriteDataProviderFactories();
        factory.Init();
        var provider = factory.GetSpriteEditorDataProviderFromObject(importer);
        provider.InitSpriteEditorDataProvider();
        var rects = provider.GetSpriteRects();
        foreach (var r in rects)
        {
            switch(r.name)
            {
                case "ui_15": case "ui_20": r.border = Vector4.one*96; break;
                case "ui_21": r.border = new Vector4(40,32,40,32); break;
                case "ui_6": r.border = new Vector4(48,24,48,24); break;
            }
        }
        provider.SetSpriteRects(rects);
        provider.Apply();
        importer.filterMode = FilterMode.Point;
        importer.SaveAndReimport();
        sprites = AssetDatabase.LoadAllAssetsAtPath(Sheet).OfType<Sprite>().ToDictionary(x=>x.name);
        foreach (int i in new[]{6,15,20,21})
            if(sprites["ui_"+i].border.x==0) throw new Exception("Missing border "+i);
    }

    static T Find<T>(GameObject root,string name) where T:Component =>
        root.GetComponentsInChildren<T>(true).First(t=>t.name==name);

    static void Dirty(UnityEngine.Object o)
    {
        EditorUtility.SetDirty(o);
        if(PrefabUtility.IsPartOfPrefabInstance(o))
            PrefabUtility.RecordPrefabInstancePropertyModifications(o);
    }
    static Image Paint(Image im,int id,int scale,Color color,bool ray=false)
    {
        im.sprite = id<0 ? null : sprites["ui_"+id];
        im.type = scale>0 ? Image.Type.Sliced : Image.Type.Simple;
        im.pixelsPerUnitMultiplier = Mathf.Max(1,scale);
        im.fillCenter=true;
        im.preserveAspect=false;
        im.raycastTarget=ray;
        im.color=color;
        Dirty(im);
        return im;
    }
    static void TextColor(TMP_Text t,Color c)
    {
        t.color=c;
        t.raycastTarget=false;
        Dirty(t);
    }
    static void ButtonStyle(Button b)
    {
        var im=Paint(b.GetComponent<Image>(),21,2,White,true);
        b.targetGraphic=im;
        b.transition=Selectable.Transition.ColorTint;
        var colors=b.colors;
        colors.normalColor=White;
        colors.highlightedColor=colors.selectedColor=new Color32(255,239,207,255);
        colors.pressedColor=new Color32(204,162,133,255);
        colors.disabledColor=new Color32(158,158,158,200);
        colors.colorMultiplier=1;
        colors.fadeDuration=.1f;
        b.colors=colors;
        Dirty(b);
        foreach(var t in b.GetComponentsInChildren<TMP_Text>(true))
        {
            if (!t.gameObject.activeSelf) { t.gameObject.SetActive(true); Dirty(t.gameObject); }
            t.alignment=TextAlignmentOptions.Center;
            TextColor(t,Ink);
        }
    }
    static void Bar(Slider slider,Color color)
    {
        bool control=slider.handleRect!=null;
        var bg=Paint(Find<Image>(slider.gameObject,"Background"),6,4,White,control);
        var fill=Paint(slider.fillRect.GetComponent<Image>(),0,0,color);
        fill.type=Image.Type.Filled;
        fill.fillMethod=Image.FillMethod.Horizontal;
        fill.fillOrigin=0;
        fill.fillAmount=slider.normalizedValue;
        var area=(RectTransform)slider.fillRect.parent;
        float pad=control?16:6;
        area.anchorMin=new Vector2(0,.5f);
        area.anchorMax=new Vector2(1,.5f);
        area.pivot=Vector2.one*.5f;
        area.anchoredPosition=Vector2.zero;
        area.sizeDelta=new Vector2(-2*pad,12);
        slider.fillRect.anchorMin=Vector2.zero;
        slider.fillRect.anchorMax=Vector2.one;
        slider.fillRect.offsetMin=slider.fillRect.offsetMax=Vector2.zero;
        var r=bg.rectTransform;
        r.anchorMin=new Vector2(0,.5f);
        r.anchorMax=new Vector2(1,.5f);
        r.anchoredPosition=Vector2.zero;
        r.sizeDelta=new Vector2(0,20);
        Dirty(r); Dirty(area); Dirty(slider.fillRect); Dirty(fill);
        if(!control) return;
        var handle=slider.handleRect;
        var graphic=Paint(handle.GetComponent<Image>(),17,0,White,true);
        graphic.preserveAspect=true;
        var track=(RectTransform)handle.parent;
        track.anchorMin=new Vector2(0,.5f);
        track.anchorMax=new Vector2(1,.5f);
        track.anchoredPosition=Vector2.zero;
        track.sizeDelta=new Vector2(-32,32);
        handle.sizeDelta=new Vector2(32,0);
        Dirty(track); Dirty(handle); Dirty(graphic);
    }
    static void Shade(GameObject go) =>
        Paint(go.GetComponent<Image>(),-1,0,new Color(0,0,0,.65f),true);
    static void Settings(GameObject go)
    {
        Shade(go);
        var panel=Find<Image>(go,"Panel");
        Paint(panel,20,3,White,true);
        var group=panel.GetComponent<VerticalLayoutGroup>();
        group.padding=new RectOffset(40,40,40,40);
        Dirty(group);
        foreach(var t in go.GetComponentsInChildren<TMP_Text>(true)) TextColor(t,Ink);
        foreach(var s in go.GetComponentsInChildren<Slider>(true)) Bar(s,new Color32(255,210,124,255));
        var dd=Find<Image>(go,"LanguageDropdown");
        Paint(dd,15,4,White,true);
        Paint(Find<Image>(go,"Template"),15,4,White,true);
        var arrow=Find<Image>(go,"Arrow");
        arrow.gameObject.SetActive(true); Dirty(arrow.gameObject);
        var label=Find<TMP_Text>(go,"Label");
        label.margin=new Vector4(20,0,8,0);
        label.fontSizeMax=28;
        Dirty(label);
        foreach(var b in go.GetComponentsInChildren<Button>(true)) ButtonStyle(b);
    }
    static void Weapon(GameObject go,bool slot)
    {
        Paint(go.GetComponent<Image>(),15,slot?6:5,White);
        var icon=Find<Image>(go,"Icon");
        icon.type=Image.Type.Simple;
        icon.color=White;
        icon.preserveAspect=true;
        icon.raycastTarget=false;
        Dirty(icon);
        foreach(var t in go.GetComponentsInChildren<TMP_Text>(true)) TextColor(t,Ink);
        if(slot)
        {
            var marker=Find<Image>(go,"NextMarker");
            marker.color=new Color32(255,241,116,255);
            marker.raycastTarget=false;
            var charge=Find<TMP_Text>(go,"ChargeText");
            charge.rectTransform.anchoredPosition=new Vector2(0,16);
            charge.enableAutoSizing=true;
            charge.fontSizeMin=12; charge.fontSizeMax=18;
        }
    }
    static void Result(GameObject go)
    {
        Shade(go);
        var t=go.transform.Find("WindowBackground");
        if(!t)
        {
            t=new GameObject("WindowBackground",typeof(RectTransform),typeof(Image)).transform;
            t.SetParent(go.transform,false);
        }
        t.SetAsFirstSibling();
        var r=(RectTransform)t;
        r.anchorMin=r.anchorMax=r.pivot=Vector2.one*.5f;
        r.sizeDelta=new Vector2(720,400);
        r.anchoredPosition=Vector2.zero;
        Paint(t.GetComponent<Image>(),15,3,White);
        foreach(var text in go.GetComponentsInChildren<TMP_Text>(true))
            if(text.transform.parent==go.transform) TextColor(text,Ink);
    }
    static void Prefab(string name,Action<GameObject> style)
    {
        string path=Root+"Prefabs/UI/"+name+".prefab";
        var go=PrefabUtility.LoadPrefabContents(path);
        try
        {
            style(go);
            PrefabUtility.SaveAsPrefabAsset(go,path,out bool ok);
            if(!ok) throw new Exception(path);
        }
        finally { PrefabUtility.UnloadPrefabContents(go); }
    }
    static void SceneUI(string name)
    {
        string path=Root+"Scenes/"+name+".unity";
        var scene=SceneManager.GetSceneByPath(path);
        bool opened=!scene.isLoaded;
        if(opened) scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
        try
        {
            var canvas=scene.GetRootGameObjects().First(g=>g.name==name+"Canvas");
            if(name=="MainMenu")
            {
                Paint(canvas.transform.Find("Background").GetComponent<Image>(),14,0,White);
                TextColor(Find<TMP_Text>(canvas.transform.Find("MenuContent").gameObject,"TitleText"),Cream);
                var settings=canvas.transform.Find("SettingsWindow").gameObject;
                Settings(settings);
                foreach(var b in canvas.GetComponentsInChildren<Button>(true)) ButtonStyle(b);
                settings.SetActive(false);
                Dirty(settings);
                var content=canvas.transform.Find("MenuContent").gameObject;
                content.SetActive(true); Dirty(content);
            }
            else Bar(Find<Slider>(canvas,"AdrenalineSlider"),new Color32(103,220,255,255));
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene)) throw new Exception(path);
        }
        finally { if(opened && !scene.isDirty) EditorSceneManager.CloseScene(scene,true); }
    }
    [MenuItem("Tools/Rogalic/Style UI %#&u")]
    static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode) return;
        for(int i=0;i<SceneManager.sceneCount;i++)
            if(SceneManager.GetSceneAt(i).isDirty) throw new Exception("Save changes in Unity first.");
        Atlas();
        Prefab("MenuButton",g=>ButtonStyle(g.GetComponent<Button>()));
        Prefab("SettingsWindow",Settings);
        Prefab("WeaponSlot",g=>Weapon(g,true));
        Prefab("ActiveWeaponPanel",g=>Weapon(g,false));
        Prefab("HealthHud",g=>{
            Bar(Find<Slider>(g,"HealthSlider"),new Color32(255,80,89,255));
            TextColor(Find<TMP_Text>(g,"HealthText"),Cream);
        });
        Prefab("VictoryPanel",Result);
        Prefab("DefeatPanel",Result);
        SceneUI("Game");
        SceneUI("MainMenu");
        Debug.Log("Rogalic UI saved");
    }
}

#endif
