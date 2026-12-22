#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Localization.Components;
using TMPro;
using GunSurprise.Player;
using GunSurprise.Gameplay;
using GunSurprise.Combat;
using GunSurprise.Weapons;
using GunSurprise.UI;
using System.Linq;
using static UnityEngine.Object;

static class RogalicUiCheck
{
    [MenuItem("Tools/Rogalic/Fix labels %#&j")]
    static void Fix()
    {
        var scene = SceneManager.GetActiveScene();
        if (Application.isPlaying || scene.name != "MainMenu" || scene.isDirty) return;
        var panel = scene.GetRootGameObjects().Single(x => x.name == "MainMenuCanvas").transform.Find("SettingsWindow/Panel");
        foreach (var name in new[] { "TitleText", "VolumeLabel", "BrightnessLabel" })
        {
            var obj = panel.Find(name);
            var loc = obj.GetComponent<LocalizeStringEvent>();
            var so = new SerializedObject(loc);
            var evt = so.FindProperty("m_UpdateString.m_PersistentCalls.m_Calls").GetArrayElementAtIndex(0);
            evt.FindPropertyRelative("m_Target").objectReferenceValue = obj.GetComponent<TextMeshProUGUI>();
            if (name == "VolumeLabel") so.FindProperty("m_StringReference.m_TableEntryReference.m_KeyId").longValue = 45457022976L;
            so.ApplyModifiedProperties();
            EditorUtility.SetDirty(loc);
        }
        EditorSceneManager.MarkSceneDirty(scene);
        if (EditorSceneManager.SaveScene(scene)) Debug.Log("Settings labels saved");
    }
    static PlayerGiftWeapon player;
    static Health hp;
    static WaveController waves;
    static float start;
    static int wave;
    static string report;
    [MenuItem("Tools/Rogalic/Test HUD %#&k")]
    static void Test()
    {
        if (!Application.isPlaying || SceneManager.GetActiveScene().name != "Game") return;
        player = FindFirstObjectByType<PlayerGiftWeapon>();
        hp = player.GetComponent<Health>();
        waves = FindFirstObjectByType<WaveController>();
        if (hp.IsDead || player.GiftCount != 0) return;
        hp.ResetHealth();
        var array = new SerializedObject(player).FindProperty("_availableWeapons");
        var state = Random.state;
        try
        {
            foreach (var index in new[] { 3, 0, 1, 2, 3 })
            {
                for (int seed = 1; seed < 1000; seed++)
                {
                    Random.InitState(seed);
                    if (Random.Range(0, array.arraySize) != index) continue;
                    Random.InitState(seed);
                    player.ReceiveGift(300);
                    break;
                }
            }
        }
        finally { Random.state = state; }
        var gifts = new WeaponGift[5];
        player.CopyGifts(gifts);
        var slots = new SerializedObject(FindFirstObjectByType<WeaponQueueView>()).FindProperty("_slots");
        report = "";
        for (int i = 0; i < 5; i++)
        {
            var slot = (WeaponSlotView)slots.GetArrayElementAtIndex(i).objectReferenceValue;
            var icon = slot.GetComponentsInChildren<Image>().Single(x => x.name == "Icon");
            if (!icon.sprite || !icon.preserveAspect || icon.sprite != gifts[i].Data.Icon) throw new System.Exception("Slot " + i);
            report += gifts[i].Data.name + " ";
        }
        Debug.Log("Icons OK: " + report);
        wave = 0;
        start = Time.realtimeSinceStartup;
        EditorApplication.update -= Tick;
        EditorApplication.update += Tick;
    }
    static void Tick()
    {
        if (!EditorApplication.isPlaying || !player || !waves || Time.realtimeSinceStartup - start > 75)
        {
            EditorApplication.update -= Tick;
            if (EditorApplication.isPlaying) Time.timeScale = 1;
            return;
        }
        if (EditorApplication.isPaused) return;
        hp.ResetHealth();
        if (wave != waves.CurrentWave) { wave = waves.CurrentWave; Debug.Log("Wave " + wave); }
        if (player.ActiveWeaponData && !report.StartsWith("Active"))
        {
            var icon = FindFirstObjectByType<ActiveWeaponView>().GetComponentsInChildren<Image>(true).Single(x => x.name == "Icon");
            if (icon.sprite && icon.sprite == player.ActiveWeaponData.Icon && icon.preserveAspect)
            {
                report = "Active " + player.ActiveWeaponData.name;
                Debug.Log(report + " icon OK");
            }
        }
        if (wave == 3 && waves.RemainingSeconds == 0)
        {
            Time.timeScale = 1;
            EditorApplication.update -= Tick;
            Debug.Log("Wave 3 finished. Victory visible: " + (GameObject.Find("VictoryPanel") != null));
        }
        else if (Time.realtimeSinceStartup - start > 15) Time.timeScale = 5;
    }
}
#endif