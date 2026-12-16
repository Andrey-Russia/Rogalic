#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Rogalik.Editor
{
    public static class DefaultItemCatalogCreator
    {
        private const string RootPath = "Assets/_project/Data/DefaultItems";

        [MenuItem("Tools/Rogalik/Create Default Item Catalog")]
        public static void CreateCatalog()
        {
            if (AssetDatabase.IsValidFolder(RootPath))
            {
                Debug.LogWarning($"{RootPath} already exists. Existing assets were not changed.");
                return;
            }
            EnsureFolder(RootPath);
            var items = new List<ItemDefinition>();

            items.Add(CreateStat("Whetstone", "Точильный камень", ItemRarity.Common, StatKind.Damage, 1.2f));
            items.Add(CreateStat("WorkGloves", "Рабочие перчатки", ItemRarity.Common, StatKind.FireInterval, 0.85f));
            items.Add(CreateStat("LightBoots", "Лёгкие сапоги", ItemRarity.Common, StatKind.MovementSpeed, 1.1f));
            items.Add(CreateItem<HealItemEffect>("CopperFlask", "Медная фляга", ItemRarity.Common,
                "Восстанавливает 2 здоровья.", true, effect => effect.FindProperty("_amount").floatValue = 2f));
            items.Add(CreateStat("SpareBuckle", "Запасная пряжка", ItemRarity.Common, StatKind.MaximumHealth, 1f));

            items.Add(CreateWeapon("CrookedPickaxe", "Кривая кирка", ItemRarity.Rare, "Returns", "Кирка возвращается."));
            items.Add(CreateItem<WeaponItemEffect>("Piercer", "Пробойник", ItemRarity.Rare,
                "Кирка проходит через дополнительного врага.", false,
                effect => effect.FindProperty("_upgrade").FindPropertyRelative("ExtraTargets").intValue = 1));
            items.Add(CreateWeapon("ColdOre", "Холодная руда", ItemRarity.Rare, "Slows", "Замедляет врагов на 25% на 2 секунды."));
            items.Add(CreateStat("SpringSoles", "Пружинные подошвы", ItemRarity.Rare, StatKind.DashCooldown, 0.75f));

            items.Add(CreateWeapon("Gunpowder", "Пороховая пыль", ItemRarity.Epic, "Powder", "Метка взрывается через секунду: 6 урона по области."));
            items.Add(CreateWeapon("ShardCore", "Осколочное ядро", ItemRarity.Epic, "Shards", "Первое попадание создаёт 3 осколка по 3 урона."));
            items.Add(CreateItem<ShieldItemEffect>("LightShield", "Световой щит", ItemRarity.Epic,
                "Блокирует удар, восстанавливается через 3 зачищенные комнаты.", false, null));
            items.Add(CreateWeapon("StrikeEcho", "Эхо удара", ItemRarity.Epic, "Echo", "Каждый третий бросок выпускает дополнительную кирку."));
            items.Add(CreateWeapon("VeinHeart", "Сердце жилы", ItemRarity.Legendary, "GreatPickaxe", "Каждый четвёртый бросок: тройной урон и полное пробивание."));
            items.Add(CreateWeapon("UnluckyCrown", "Корона неудачника", ItemRarity.Legendary, "Crown", "Каждая текущая отметка удачи даёт +8% урона."));

            var table = ScriptableObject.CreateInstance<LootTable>();
            AssetDatabase.CreateAsset(table, RootPath + "/DefaultLootTable.asset");
            var serializedTable = new SerializedObject(table);
            SerializedProperty pools = serializedTable.FindProperty("_pools");
            pools.arraySize = 4;
            float[] weights = { 60f, 30f, 9f, 1f };
            for (int rarity = 0; rarity < 4; rarity++)
            {
                SerializedProperty pool = pools.GetArrayElementAtIndex(rarity);
                pool.FindPropertyRelative("Rarity").enumValueIndex = rarity;
                pool.FindPropertyRelative("Weight").floatValue = weights[rarity];
                List<ItemDefinition> group = items.FindAll(item => (int)item.Rarity == rarity);
                SerializedProperty entries = pool.FindPropertyRelative("Items");
                entries.arraySize = group.Count;
                for (int index = 0; index < group.Count; index++)
                    entries.GetArrayElementAtIndex(index).objectReferenceValue = group[index];
            }
            serializedTable.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(table);
            AssetDatabase.SaveAssets();
            Selection.activeObject = table;
            Debug.Log("Created 15 items, their effects and DefaultLootTable. Assign item icons in the Inspector.");
        }

        private static ItemDefinition CreateStat(string fileName, string displayName,
            ItemRarity rarity, StatKind stat, float multiplier)
        {
            string description = stat == StatKind.MaximumHealth ? "+1 к максимальному и текущему здоровью."
                : $"{stat}: множитель {multiplier:0.##}.";
            return CreateItem<StatItemEffect>(fileName, displayName, rarity, description, false, effect =>
            {
                effect.FindProperty("_stat").enumValueIndex = (int)stat;
                effect.FindProperty("_multiplier").floatValue = multiplier;
                effect.FindProperty("_extraHealth").floatValue = 1f;
            });
        }

        private static ItemDefinition CreateWeapon(string fileName, string displayName,
            ItemRarity rarity, string flag, string description) =>
            CreateItem<WeaponItemEffect>(fileName, displayName, rarity, description, false,
                effect => effect.FindProperty("_upgrade").FindPropertyRelative(flag).boolValue = true);

        private static ItemDefinition CreateItem<T>(string fileName, string displayName,
            ItemRarity rarity, string description, bool consumable, Action<SerializedObject> configure)
            where T : ItemEffect
        {
            T effect = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(effect, RootPath + "/" + fileName + "Effect.asset");
            var serializedEffect = new SerializedObject(effect);
            configure?.Invoke(serializedEffect);
            serializedEffect.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(effect);

            var item = ScriptableObject.CreateInstance<ItemDefinition>();
            AssetDatabase.CreateAsset(item, RootPath + "/" + fileName + ".asset");
            var serializedItem = new SerializedObject(item);
            serializedItem.FindProperty("_displayName").stringValue = displayName;
            serializedItem.FindProperty("_description").stringValue = description;
            serializedItem.FindProperty("_rarity").enumValueIndex = (int)rarity;
            serializedItem.FindProperty("_consumable").boolValue = consumable;
            SerializedProperty effects = serializedItem.FindProperty("_effects");
            effects.arraySize = 1;
            effects.GetArrayElementAtIndex(0).objectReferenceValue = effect;
            serializedItem.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(item);
            return item;
        }

        private static void EnsureFolder(string path)
        {
            string[] parts = path.Split('/');
            string current = parts[0];
            for (int index = 1; index < parts.Length; index++)
            {
                string next = current + "/" + parts[index];
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, parts[index]);
                current = next;
            }
        }
    }
}
#endif
