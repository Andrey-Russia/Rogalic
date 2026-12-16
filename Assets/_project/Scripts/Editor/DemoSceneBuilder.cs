#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Rogalik.Editor
{
    public static class DemoSceneBuilder
    {
        private const string Root = "Assets/_project/DemoGenerated";
        private const string Art = "Assets/_project/Art";
        private static readonly Dictionary<string, Sprite[]> s_sprites = new();
        private static readonly List<Interactable> s_interactables = new();
        private static Material s_spriteMaterial;
        private static TMP_FontAsset s_font;
        private static Transform s_systems;
        private static Transform s_effects;
        private static CombatWorld s_world;
        private static RunState s_state;
        private static LuckMeter s_luck;
        private static InputSystemReader s_input;
        private static CombatActor s_player;
        private static PlayerStats s_stats;
        private static PlayerContext s_context;
        private static PlayerInventory s_inventory;
        private static LootService s_loot;
        private static PlayerWeapon s_weapon;
        private static PlayerInteractor s_interactor;
        private static RoomDirector s_director;
        private static RunController s_run;
        private static CameraFollow s_follow;
        private static Camera s_camera;
        private static ProjectilePool s_pickaxePool;
        private static ProjectilePool s_shardPool;
        private static ProjectilePool s_spitPool;
        private static ProjectilePool s_orePool;
        private static ChestChoicePanel s_chestPanel;
        private static ShrinePanel s_shrinePanel;
        private static Health s_bossHealth;
        private static CombatActor s_firstEnemy;
        private static RewardChest s_firstChest;
        private static LuckShrine s_lastShrine;
        private static HudPresenter s_hud;
        private static InputActionAsset s_actions;
        private static AudioCuePlayer s_audio;
        private static GameObject s_impactEffect;
        private static GameObject s_deathEffect;
        private static readonly Dictionary<string, InputActionReference> s_actionReferences = new();
        private static readonly Color s_ink = new(0.035f, 0.047f, 0.075f, 1f);
        private static readonly Color s_panel = new(0.07f, 0.09f, 0.13f, 0.98f);
        private static readonly Color s_amber = new(1f, 0.7f, 0.25f, 1f);
        private static readonly Color s_cyan = new(0.3f, 0.9f, 0.93f, 1f);

        [MenuItem("Tools/Rogalik/Build Playable Demo")]
        public static void BuildDemo()
        {
            if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play Mode first.");
            try
            {
                EditorUtility.DisplayProgressBar("Rogalik", "Preparing art and UI resources", 0.05f);
                EnsureFolder(Root + "/Scenes");
                EnsureFolder(Root + "/Prefabs");
                EnsureFolder(Root + "/Input");
                EnsureFolder(Root + "/Fonts");
                s_sprites.Clear();
                s_interactables.Clear();
                PrepareArt();
                PrepareFont();
                PrepareInput();
                DefaultItemCatalogCreator.CreateCatalog();
                EditorUtility.DisplayProgressBar("Rogalik", "Building gameplay scene", 0.3f);
                BuildGameplay();
                EditorUtility.DisplayProgressBar("Rogalik", "Building main menu", 0.85f);
                BuildMainMenu();
                var scenes = new List<EditorBuildSettingsScene>
                {
                    new(Root + "/Scenes/MainMenu.unity", true),
                    new(Root + "/Scenes/RogalikDemo.unity", true)
                };
                foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
                    if (scenes.All(value => value.path != scene.path)) scenes.Add(scene);
                EditorBuildSettings.scenes = scenes.ToArray();
                AssetDatabase.SaveAssets();
                EditorSceneManager.OpenScene(Root + "/Scenes/MainMenu.unity");
                File.WriteAllText(Path.GetFullPath("Logs/RogalikDemoBuild.txt"), "SUCCESS " + DateTime.Now);
                Debug.Log("ROGALIK_DEMO_READY: MainMenu and RogalikDemo scenes saved. Press Play.");
            }
            catch (Exception exception)
            {
                File.WriteAllText(Path.GetFullPath("Logs/RogalikDemoBuild.txt"), exception.ToString());
                Debug.LogException(exception);
            }
            finally { EditorUtility.ClearProgressBar(); }
        }

        private static void EnsureFolder(string path)
        {
            string current = "Assets";
            foreach (string part in path.Split('/').Skip(1))
            {
                string next = current + "/" + part;
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, part);
                current = next;
            }
        }

        private static void PrepareArt()
        {
            foreach (string path in Directory.GetFiles(Art, "*.png", SearchOption.AllDirectories))
            {
                string normalized = path.Replace('\\', '/');
                var importer = (TextureImporter)AssetImporter.GetAtPath(normalized);
                if (normalized.Contains("Concept")) continue;
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Multiple;
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.maxTextureSize = 2048;
                bool eight = normalized.Contains("8x8");
                importer.spritePixelsPerUnit = normalized.Contains("VaultWarden") ? 78f
                    : normalized.Contains("BossPhaseTransition") ? 156f : eight ? 156f : 313f;
                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                importer.SetTextureSettings(settings);
                foreach (string platform in new[] { "Standalone", "Android", "WebGL" })
                {
                    TextureImporterPlatformSettings platformSettings = importer.GetPlatformTextureSettings(platform);
                    platformSettings.overridden = false;
                    importer.SetPlatformTextureSettings(platformSettings);
                }
                importer.SaveAndReimport();
                Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(normalized).OfType<Sprite>()
                    .OrderByDescending(sprite => sprite.rect.y).ThenBy(sprite => sprite.rect.x).ToArray();
                int side = eight ? 8 : 4;
                if (sprites.Length < side * side)
                {
                    int cell = eight ? 156 : 313;
                    int offset = eight ? 3 : 1;
                    var metadata = new SpriteMetaData[side * side];
                    for (int row = 0; row < side; row++)
                        for (int column = 0; column < side; column++)
                            metadata[row * side + column] = new SpriteMetaData
                            {
                                name = Path.GetFileNameWithoutExtension(normalized) + "_" + row + "_" + column,
                                rect = new Rect(offset + column * cell, 1254 - offset - (row + 1) * cell, cell, cell),
                                alignment = (int)SpriteAlignment.Center,
                                pivot = Vector2.one * 0.5f
                            };
#pragma warning disable 618
                    importer.spritesheet = metadata;
#pragma warning restore 618
                    importer.SaveAndReimport();
                    sprites = AssetDatabase.LoadAllAssetsAtPath(normalized).OfType<Sprite>()
                        .OrderByDescending(sprite => sprite.rect.y).ThenBy(sprite => sprite.rect.x).ToArray();
                }
                s_sprites[Path.GetFileNameWithoutExtension(normalized)] = sprites;
            }
            string materialPath = Root + "/SpriteUnlit.mat";
            s_spriteMaterial = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if (s_spriteMaterial == null)
            {
                s_spriteMaterial = new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default"));
                AssetDatabase.CreateAsset(s_spriteMaterial, materialPath);
            }
            SetLayer(8, "Player"); SetLayer(9, "Enemy"); SetLayer(10, "Walls");
        }

        private static void SetLayer(int index, string name)
        {
            Object asset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0];
            var serialized = new SerializedObject(asset);
            serialized.FindProperty("layers").GetArrayElementAtIndex(index).stringValue = name;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void PrepareFont()
        {
            if (AssetDatabase.LoadAssetAtPath<Object>("Assets/TextMesh Pro/Resources/TMP Settings.asset") == null)
                AssetDatabase.ImportPackage("Packages/com.unity.ugui/Package Resources/TMP Essential Resources.unitypackage", false);
            string path = Root + "/Fonts/ArialCyrillic.asset";
            s_font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
            if (s_font != null) return;
            string fontPath = Root + "/Fonts/Arial.ttf";
            File.Copy(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf"), fontPath, true);
            AssetDatabase.ImportAsset(fontPath, ImportAssetOptions.ForceSynchronousImport);
            Font source = AssetDatabase.LoadAssetAtPath<Font>(fontPath);
            s_font = TMP_FontAsset.CreateFontAsset(source, 64, 8, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
            s_font.name = "Arial Cyrillic";
            s_font.TryAddCharacters("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя.,:;!?—−+%/[]() ");
            AssetDatabase.CreateAsset(s_font, path);
            AssetDatabase.AddObjectToAsset(s_font.material, s_font);
            foreach (Texture2D texture in s_font.atlasTextures) AssetDatabase.AddObjectToAsset(texture, s_font);
            AssetDatabase.SaveAssets();
        }

        private static void PrepareInput()
        {
            string path = Root + "/Input/DemoInput.inputactions";
            var asset = ScriptableObject.CreateInstance<InputActionAsset>();
            InputActionMap player = asset.AddActionMap("Player");
            player.AddAction("Move", InputActionType.Value, expectedControlLayout: "Vector2")
                .AddCompositeBinding("2DVector").With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
            player.AddAction("Point", InputActionType.Value, "<Pointer>/position", expectedControlLayout: "Vector2");
            player.AddAction("Attack", InputActionType.Button, "<Mouse>/leftButton");
            player.AddAction("Dash", InputActionType.Button, "<Keyboard>/space");
            player.AddAction("Interact", InputActionType.Button, "<Keyboard>/e");
            player.AddAction("Pause", InputActionType.Button, "<Keyboard>/escape");
            InputActionMap ui = asset.AddActionMap("UI");
            ui.AddAction("Point", InputActionType.PassThrough, "<Pointer>/position", expectedControlLayout: "Vector2");
            ui.AddAction("Click", InputActionType.PassThrough, "<Mouse>/leftButton", expectedControlLayout: "Button");
            ui.AddAction("Submit", InputActionType.Button, "<Keyboard>/enter");
            ui.AddAction("Cancel", InputActionType.Button, "<Keyboard>/escape");
            ui.AddAction("Navigate", InputActionType.PassThrough, expectedControlLayout: "Vector2")
                .AddCompositeBinding("2DVector").With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
            File.WriteAllText(path, asset.ToJson());
            Object.DestroyImmediate(asset);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            s_actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(path);
            s_actionReferences.Clear();
            foreach (InputActionMap map in s_actions.actionMaps)
                foreach (InputAction action in map.actions)
                {
                    string referencePath = Root + "/Input/" + map.name + "_" + action.name + ".asset";
                    var reference = AssetDatabase.LoadAssetAtPath<InputActionReference>(referencePath);
                    if (reference == null)
                    {
                        reference = InputActionReference.Create(action);
                        AssetDatabase.CreateAsset(reference, referencePath);
                    }
                    else reference.Set(action);
                    s_actionReferences[map.name + "/" + action.name] = reference;
                }
        }

        private static GameObject Go(string name, Transform parent = null, Vector2? position = null)
        {
            var gameObject = new GameObject(name);
            if (parent != null) gameObject.transform.SetParent(parent, false);
            if (position.HasValue) gameObject.transform.localPosition = position.Value;
            return gameObject;
        }

        private static T Component<T>(string name, Transform parent = null) where T : Component => Go(name, parent).AddComponent<T>();

        private static void Set(Object target, params object[] values)
        {
            var serialized = new SerializedObject(target);
            for (int index = 0; index < values.Length; index += 2)
            {
                string name = (string)values[index];
                SerializedProperty property = serialized.FindProperty(name);
                if (property == null) throw new InvalidOperationException(target.GetType().Name + "." + name + " not serialized");
                Write(property, values[index + 1]);
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(target);
        }

        private static void Write(SerializedProperty property, object value)
        {
            if (value == null || value is Object) property.objectReferenceValue = value as Object;
            else if (value is bool boolean) property.boolValue = boolean;
            else if (value is string text) property.stringValue = text;
            else if (value is float number) property.floatValue = number;
            else if (value is int integer) property.intValue = integer;
            else if (value is Enum enumeration) property.enumValueIndex = Convert.ToInt32(enumeration);
            else if (value is Array array)
            {
                property.arraySize = array.Length;
                for (int index = 0; index < array.Length; index++) Write(property.GetArrayElementAtIndex(index), array.GetValue(index));
            }
            else throw new NotSupportedException(value.GetType().Name);
        }

        private static Sprite Sprite(string atlas, int index) => s_sprites[atlas][index];
        private static Sprite[] Frames(string atlas, int start, int count) => s_sprites[atlas].Skip(start).Take(count).ToArray();

        private static SpriteRenderer Visual(string name, Transform parent, Sprite sprite, Vector2 position, int order = 10, float scale = 1f)
        {
            GameObject gameObject = Go(name, parent, position);
            gameObject.transform.localScale = Vector3.one * scale;
            SpriteRenderer renderer = gameObject.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.sharedMaterial = s_spriteMaterial;
            renderer.sortingOrder = order;
            return renderer;
        }

        private static SpriteAnimator Animator(SpriteRenderer renderer, CombatActor actor, bool directional, bool locomotion, string autoPlay = "Idle")
        {
            SpriteAnimator animator = renderer.gameObject.AddComponent<SpriteAnimator>();
            Set(animator, "_renderer", renderer, "_actor", actor, "_directional", directional,
                "_driveLocomotion", locomotion, "_autoPlayName", autoPlay);
            return animator;
        }

        private static void Animation(SpriteAnimator animator, string name, Sprite[] frames, float fps = 10f, bool loop = false)
        {
            var serialized = new SerializedObject(animator);
            SerializedProperty sequences = serialized.FindProperty("_sequences");
            int index = sequences.arraySize++;
            SerializedProperty sequence = sequences.GetArrayElementAtIndex(index);
            sequence.FindPropertyRelative("Name").stringValue = name;
            sequence.FindPropertyRelative("FramesPerSecond").floatValue = fps;
            sequence.FindPropertyRelative("Loop").boolValue = loop;
            Write(sequence.FindPropertyRelative("Frames"), frames);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static CombatActor CreateActor(string name, Transform parent, Vector2 position, string atlas,
            Faction faction, float healthValue, bool directional, out SpriteAnimator view)
        {
            GameObject gameObject = Go(name, parent, position);
            gameObject.layer = faction == Faction.Player ? 8 : 9;
            Rigidbody2D body = gameObject.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            body.freezeRotation = true;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            CapsuleCollider2D collider = gameObject.AddComponent<CapsuleCollider2D>();
            collider.size = faction == Faction.Player ? new Vector2(0.45f, 0.55f) : new Vector2(0.6f, 0.55f);
            collider.offset = new Vector2(0f, -0.12f);
            if (atlas.Contains("VaultWarden")) collider.size = new Vector2(1.35f, 1.3f);
            Health health = gameObject.AddComponent<Health>();
            Set(health, "_maximum", healthValue, "_damageInvulnerability", faction == Faction.Player ? 0.7f : 0f);
            CombatActor actor = gameObject.AddComponent<CombatActor>();
            Set(actor, "_world", s_world, "_health", health, "_body", body,
                "_hurtColliders", new Collider2D[] { collider }, "_faction", faction);
            SpriteRenderer renderer = Visual("Visual", gameObject.transform, Sprite(atlas, 0), Vector2.zero);
            view = Animator(renderer, actor, directional, true);
            DamageFlash flash = gameObject.AddComponent<DamageFlash>();
            Set(flash, "_health", health, "_renderer", renderer);
            EffectEmitter death = gameObject.AddComponent<EffectEmitter>();
            Set(death, "_prefab", s_deathEffect, "_origin", gameObject.transform, "_effectsParent", s_effects, "_lifetime", 0.75f);
            AddListener(health, "_diedEvent", death.Emit);
            AddListener(health, "_damagedEvent", faction == Faction.Player ? s_audio.PlayHurt : s_audio.PlayHit);
            return actor;
        }

        private static void DirectionalAnimations(SpriteAnimator view, string atlas, bool player)
        {
            Animation(view, "IdleDown", Frames(atlas, 0, 4), 4f, true);
            Animation(view, "IdleUp", Frames(atlas, 4, 4), 4f, true);
            Animation(view, "IdleRight", Frames(atlas, 8, 4), 4f, true);
            Animation(view, "Death", Frames(atlas, 12, 4), 7f);
            Animation(view, "WalkDown", Frames(atlas, 16, 8), 10f, true);
            Animation(view, "WalkUp", Frames(atlas, 24, 8), 10f, true);
            Animation(view, "WalkRight", Frames(atlas, 32, 8), 10f, true);
            Animation(view, "AttackDown", Frames(atlas, 40, 4), 10f);
            Animation(view, "AttackUp", Frames(atlas, 44, 4), 10f);
            Animation(view, "AttackRight", Frames(atlas, 48, 4), 10f);
            if (!player) return;
            Animation(view, "DashDown", Frames(atlas, 52, 4), 22f);
            Animation(view, "DashUp", Frames(atlas, 56, 4), 22f);
            Animation(view, "DashRight", Frames(atlas, 60, 4), 22f);
        }

        private static ProjectilePool CreatePool(string name, int spriteIndex, bool spin)
        {
            GameObject prototype = Go(name + "Prototype");
            prototype.SetActive(false);
            Projectile projectile = prototype.AddComponent<Projectile>();
            SpriteRenderer renderer = Visual("Visual", prototype.transform,
                Sprite("WeaponsAndProjectiles_Animations_4x4", spriteIndex), Vector2.zero, 30, 0.5f);
            Set(projectile, "_renderer", renderer, "_visual", renderer.transform,
                "_ordinarySprite", Sprite("WeaponsAndProjectiles_Animations_4x4", spriteIndex),
                "_greatSprite", Sprite("WeaponsAndProjectiles_Animations_4x4", spin ? 1 : spriteIndex),
                "_radius", 0.1f, "_spinSpeed", spin ? 720f : 0f, "_impactPrefab", s_impactEffect);
            string path = Root + "/Prefabs/" + name + ".prefab";
            PrefabUtility.SaveAsPrefabAssetAndConnect(prototype, path, InteractionMode.AutomatedAction);
            Projectile prefabProjectile = PrefabUtility.GetCorrespondingObjectFromSource(projectile);
            Object.DestroyImmediate(prototype);
            ProjectilePool pool = Component<ProjectilePool>(name, s_systems);
            Set(pool, "_prefab", prefabProjectile, "_container", s_effects, "_world", s_world,
                "_collisionLayers", (1 << 8) | (1 << 9) | (1 << 10), "_wallLayers", 1 << 10);
            return pool;
        }

        private static void BuildGameplay()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "RogalikDemo";
            s_systems = Go("Systems").transform;
            s_effects = Go("ProjectilesAndEffects").transform;
            s_world = Component<CombatWorld>("CombatWorld", s_systems);
            s_impactEffect = CreateEffectPrefab("HitEffect", "CombatEffects_8x8", 0);
            s_deathEffect = CreateEffectPrefab("DeathEffect", "CombatEffects_8x8", 16);
            Set(s_world, "_areaEffect", CreateEffectPrefab("ExplosionEffect", "CombatEffects_8x8", 48), "_effectsParent", s_effects);
            PrepareAudio();
            s_state = Component<RunState>("RunState", s_systems);
            s_luck = Component<LuckMeter>("LuckMeter", s_systems);
            s_input = Component<InputSystemReader>("PlayerInput", s_systems);
            Set(s_luck, "_runState", s_state, "_maximumMarks", 9);
            Set(s_input, "_move", s_actionReferences["Player/Move"], "_point", s_actionReferences["Player/Point"],
                "_attack", s_actionReferences["Player/Attack"], "_dash", s_actionReferences["Player/Dash"],
                "_interact", s_actionReferences["Player/Interact"], "_pause", s_actionReferences["Player/Pause"]);
            Transform anchor = Go("RoomCameraAnchor").transform;
            s_camera = Component<Camera>("Main Camera");
            s_camera.tag = "MainCamera";
            s_camera.transform.position = new Vector3(0f, 0f, -10f);
            s_camera.orthographic = true;
            s_camera.orthographicSize = 6f;
            s_camera.clearFlags = CameraClearFlags.SolidColor;
            s_camera.backgroundColor = s_ink;
            s_camera.gameObject.AddComponent<AudioListener>();
            s_follow = s_camera.gameObject.AddComponent<CameraFollow>();
            Set(s_follow, "_cameraTransform", s_camera.transform, "_target", anchor, "_smoothTime", 0.05f);
            s_pickaxePool = CreatePool("PickaxePool", 0, true);
            s_shardPool = CreatePool("ShardPool", 2, false);
            s_spitPool = CreatePool("SpitPool", 4, false);
            s_orePool = CreatePool("OrePool", 8, false);
            Set(s_pickaxePool, "_secondaryPool", s_shardPool);
            s_player = CreateActor("Player", null, new Vector2(-5f, 0f), "Miner_Animations_8x8",
                Faction.Player, 6f, true, out SpriteAnimator playerView);
            DirectionalAnimations(playerView, "Miner_Animations_8x8", true);
            s_stats = s_player.gameObject.AddComponent<PlayerStats>();
            var movement = s_player.gameObject.AddComponent<PlayerMovement>();
            var aim = s_player.gameObject.AddComponent<PlayerAim>();
            s_weapon = s_player.gameObject.AddComponent<PlayerWeapon>();
            s_interactor = s_player.gameObject.AddComponent<PlayerInteractor>();
            Transform muzzle = Go("Muzzle", s_player.transform).transform;
            Set(movement, "_input", s_input, "_stats", s_stats, "_actor", s_player, "_view", playerView);
            AddListener(movement, "_dashEvent", s_audio.PlayDash);
            Set(aim, "_input", s_input, "_actor", s_player, "_camera", s_camera, "_muzzle", muzzle);
            Set(s_weapon, "_input", s_input, "_stats", s_stats, "_actor", s_player, "_movement", movement,
                "_aim", aim, "_luck", s_luck, "_pool", s_pickaxePool, "_muzzle", muzzle, "_view", playerView);
            AddListener(s_weapon, "_firedEvent", s_audio.PlayThrow);
            Set(s_interactor, "_input", s_input, "_player", s_player);
            s_context = Component<PlayerContext>("PlayerContext", s_systems);
            Set(s_context, "_health", s_player.Health, "_stats", s_stats, "_weapon", s_weapon);
            s_inventory = Component<PlayerInventory>("Inventory", s_systems);
            Set(s_inventory, "_player", s_context);
            s_loot = Component<LootService>("LootService", s_systems);
            LootTable table = AssetDatabase.LoadAssetAtPath<LootTable>("Assets/_project/Data/DefaultItems/DefaultLootTable.asset");
            if (table == null) throw new InvalidOperationException("DefaultLootTable not found.");
            AssignItemIcons();
            Set(s_loot, "_table", table, "_luck", s_luck, "_inventory", s_inventory, "_runState", s_state, "_logOpenings", true);
            s_director = Component<RoomDirector>("RoomDirector", s_systems);
            Set(s_director, "_player", s_player, "_context", s_context, "_camera", s_follow,
                "_projectilePools", new[] { s_pickaxePool, s_shardPool, s_spitPool, s_orePool }, "_shuffleCombatBlocks", false);
            s_run = Component<RunController>("RunController", s_systems);
            BuildGameUI();
            Transform roomsRoot = Go("Rooms").transform;
            CombatRoom bossRoom = CreateRoom("17_VaultWarden", roomsRoot, true, true, false, -1, out GameObject bossContent);
            CombatActor boss = CreateEnemy(bossContent.transform, new Vector2(2.5f, 0f), 4);
            s_bossHealth = boss.Health;
            Set(bossRoom, "_enemies", new[] { boss.Health });
            BoxCollider2D arenaBounds = Go("ArenaBounds", bossContent.transform).AddComponent<BoxCollider2D>();
            arenaBounds.isTrigger = true;
            arenaBounds.size = new Vector2(13f, 7f);
            arenaBounds.gameObject.layer = 2;
            var summons = new CombatActor[4];
            var summonPoints = new Transform[4];
            for (int index = 0; index < 4; index++)
            {
                Vector2 point = new(index % 2 == 0 ? -3f : 3f, index < 2 ? 2f : -2f);
                summons[index] = CreateEnemy(bossContent.transform, point, 0);
                summons[index].gameObject.name = "SummonSlot_" + index;
                summons[index].gameObject.SetActive(false);
                summonPoints[index] = Go("SummonPoint_" + index, bossContent.transform, point).transform;
            }
            var bossBehaviour = (VaultWarden)s_enemyBehaviours[boss];
            Set(bossBehaviour, "_world", s_world, "_projectiles", s_orePool,
                "_warningPrefab", CreateWarningPrefab(), "_warningParent", s_effects,
                "_arenaBounds", arenaBounds, "_summons", summons, "_summonPoints", summonPoints);
            SpriteRenderer lantern = Visual("QuestLantern", bossContent.transform,
                Sprite("Shrine_Seal_Lantern_Animations_4x4", 12), new Vector2(5f, 0f), 15);
            lantern.gameObject.SetActive(false);
            var bossSerialized = new SerializedObject(bossRoom);
            UnityEventTools.AddBoolPersistentListener((UnityEngine.Events.UnityEvent)
                GetManagedField(bossRoom, "_clearedEvent"), lantern.gameObject.SetActive, true);
            EditorUtility.SetDirty(bossRoom);

            var order = new List<CombatRoom>();
            order.Add(CreateRoom("00_Camp", roomsRoot, false, false, false, -1, out GameObject camp));
            DecorateSafeRoom(camp.transform, false, false);
            for (int index = 0; index < 12; index++)
            {
                bool chest = index < 10;
                bool cursed = index == 2 || index == 6;
                CombatRoom room = CreateRoom($"{index + 1:00}_Mine", roomsRoot, true, false, cursed,
                    chest ? index : -1, out GameObject content);
                var enemies = new List<Health>();
                int count = index == 0 ? 1 : index < 4 ? 2 + index % 2 : 3 + index % 2;
                for (int enemy = 0; enemy < count; enemy++)
                {
                    Vector2 point = new(-0.5f + enemy % 2 * 3.5f, -2f + enemy / 2 * 3.5f);
                    int type = index < 2 ? 0 : index < 4 ? enemy % 2 : (index + enemy) % 4;
                    CombatActor enemyActor = CreateEnemy(content.transform, point, type);
                    enemies.Add(enemyActor.Health);
                    if (index == 0 && enemy == 0) s_firstEnemy = enemyActor;
                }
                Set(room, "_enemies", enemies.ToArray());
                if (index == 4 || index == 8 || index == 10) CreateSpikes(content.transform, new Vector2(0f, 0f));
                order.Add(room);
                if (index == 3 || index == 7)
                {
                    CombatRoom rest = CreateRoom($"Rest_{index}", roomsRoot, false, false, false, -1, out GameObject restContent);
                    DecorateSafeRoom(restContent.transform, true, false);
                    order.Add(rest);
                }
            }
            CombatRoom beforeBoss = CreateRoom("16_LastSanctuary", roomsRoot, false, false, false, -1, out GameObject sanctuary);
            DecorateSafeRoom(sanctuary.transform, true, true);
            order.Add(beforeBoss);
            order.Add(bossRoom);
            Set(s_director, "_rooms", order.ToArray());
            Set(s_interactor, "_candidates", s_interactables.ToArray());
            Set(s_hud, "_bossHealth", s_bossHealth);
            GameObject diagnosticRoot = Go("EditorOnly_PlayModeChecks");
            diagnosticRoot.tag = "EditorOnly";
            DemoPlayModeChecks checks = diagnosticRoot.AddComponent<DemoPlayModeChecks>();
            Set(checks, "_player", s_player, "_input", s_input, "_context", s_context,
                "_world", s_world, "_camera", s_camera, "_rooms", s_director,
                "_luck", s_luck, "_loot", s_loot, "_state", s_state,
                "_firstEnemy", s_firstEnemy, "_firstChest", s_firstChest,
                "_bossHealth", s_bossHealth, "_lastShrine", s_lastShrine);
            foreach (CombatRoom room in order)
            {
                var serialized = new SerializedObject(room);
                GameObject content = (GameObject)serialized.FindProperty("_contentRoot").objectReferenceValue;
                content.SetActive(false);
            }
            EditorSceneManager.SaveScene(scene, Root + "/Scenes/RogalikDemo.unity");
            s_enemyBehaviours.Clear();
        }

        private static readonly Dictionary<CombatActor, EnemyBehaviour> s_enemyBehaviours = new();

        private static object GetManagedField(object target, string name)
        {
            Type type = target.GetType();
            while (type != null)
            {
                var field = type.GetField(name, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                if (field != null) return field.GetValue(target);
                type = type.BaseType;
            }
            throw new MissingFieldException(name);
        }

        private static CombatActor CreateEnemy(Transform parent, Vector2 position, int type)
        {
            string[] atlases = { "Slime_Animations_4x4", "OreSpitter_Animations_8x8", "PossessedPickaxe_Animations_4x4",
                "ArmoredBeetle_Animations_8x8", "VaultWarden_Animations_8x8" };
            float[] health = { 20f, 25f, 30f, 45f, 600f };
            CombatActor actor = CreateActor(new[] { "Slime", "Spitter", "PossessedPickaxe", "Beetle", "VaultWarden" }[type],
                parent, position, atlases[type], Faction.Enemy, health[type], type == 1 || type == 3, out SpriteAnimator view);
            EnemyBehaviour brain;
            if (type == 1)
            {
                brain = actor.gameObject.AddComponent<RangedEnemy>();
                Set(brain, "_projectiles", s_spitPool);
                DirectionalAnimations(view, atlases[type], false);
            }
            else if (type == 3)
            {
                brain = actor.gameObject.AddComponent<ChaseEnemy>();
                Set(actor, "_frontalDamageMultiplier", 0.5f);
                DirectionalAnimations(view, atlases[type], false);
            }
            else if (type == 4)
            {
                brain = actor.gameObject.AddComponent<VaultWarden>();
                string[] names = { "Idle", "Walk", "Hammer", "Volley", "CaveIn", "Phase", "Death", "IdlePhase2" };
                for (int row = 0; row < 8; row++) Animation(view, names[row], Frames(atlases[type], row * 8, 8), 8f, row == 0 || row == 1 || row == 7);
            }
            else
            {
                brain = actor.gameObject.AddComponent<DashEnemy>();
                Set(brain, "_activationRange", type == 0 ? 2f : 3.5f, "_dashSpeed", type == 0 ? 4.5f : 8f,
                    "_dashDuration", type == 0 ? 0.25f : 0.35f);
                Animation(view, "Idle", Frames(atlases[type], 0, 4), 5f, true);
                Animation(view, "Walk", Frames(atlases[type], type == 0 ? 4 : 0, 4), 8f, true);
                Animation(view, "Windup", Frames(atlases[type], type == 0 ? 8 : 4, type == 0 ? 1 : 4), type == 0 ? 1f : 6f);
                Animation(view, "Attack", Frames(atlases[type], 8, 4), 12f);
                Animation(view, "Death", Frames(atlases[type], 12, 4), 8f);
            }
            Set(brain, "_actor", actor, "_target", s_player, "_runState", s_state, "_view", view,
                "_movementSpeed", type == 3 ? 1.4f : type == 4 ? 1f : 1.8f,
                "_contactRange", 0.8f);
            s_enemyBehaviours[actor] = brain;
            return actor;
        }

        private static AttackWarning CreateWarningPrefab()
        {
            GameObject prototype = Go("AttackWarning");
            LineRenderer line = prototype.AddComponent<LineRenderer>();
            line.sharedMaterial = s_spriteMaterial;
            line.startColor = line.endColor = new Color(1f, 0.22f, 0.18f, 0.9f);
            line.startWidth = line.endWidth = 0.05f;
            line.sortingOrder = 40;
            AttackWarning warning = prototype.AddComponent<AttackWarning>();
            Set(warning, "_line", line);
            PrefabUtility.SaveAsPrefabAssetAndConnect(prototype, Root + "/Prefabs/AttackWarning.prefab", InteractionMode.AutomatedAction);
            AttackWarning prefab = PrefabUtility.GetCorrespondingObjectFromSource(warning);
            Object.DestroyImmediate(prototype);
            return prefab;
        }

        private static CombatRoom CreateRoom(string name, Transform parent, bool combat, bool boss,
            bool cursed, int chestIndex, out GameObject content)
        {
            GameObject root = Go(name, parent);
            CombatRoom room = root.AddComponent<CombatRoom>();
            content = Go("Content", root.transform);
            Transform spawn = Go("PlayerSpawn", root.transform, new Vector2(-5f, 0f)).transform;
            BuildTerrain(content.transform, boss);
            SpriteRenderer doorRenderer = Visual("ExitDoor", content.transform,
                Sprite("Lift_Doors_Pedestal_Animations_4x4", 8), new Vector2(7.5f, 0f), 20, 1.7f);
            SpriteAnimator doorView = Animator(doorRenderer, null, false, false, "Closed");
            Animation(doorView, "Closed", Frames("Lift_Doors_Pedestal_Animations_4x4", 8, 1));
            Animation(doorView, "Open", Frames("Lift_Doors_Pedestal_Animations_4x4", 9, 3), 8f);
            BoxCollider2D blocker = Go("DoorBlocker", content.transform, new Vector2(7.5f, 0f)).AddComponent<BoxCollider2D>();
            blocker.gameObject.layer = 10;
            blocker.size = new Vector2(1f, 2f);
            RoomExit exit = doorRenderer.gameObject.AddComponent<RoomExit>();
            Set(exit, "_director", s_director, "_blockingCollider", blocker, "_view", doorView,
                "_prompt", boss ? "Забрать фонарь и вернуться домой" : "Спуститься дальше");
            s_interactables.Add(exit);
            RewardChest chest = null;
            if (chestIndex >= 0)
            {
                int offset = cursed ? 8 : 0;
                SpriteRenderer chestRenderer = Visual("RewardChest", content.transform,
                    Sprite("Chests_Animations_4x4", offset), new Vector2(4.6f, -2.5f), 15);
                SpriteAnimator chestView = Animator(chestRenderer, null, false, false, "Closed");
                Animation(chestView, "Closed", Frames("Chests_Animations_4x4", offset, 1));
                Animation(chestView, "Open", Frames("Chests_Animations_4x4", offset + 1, 6), 10f);
                chest = chestRenderer.gameObject.AddComponent<RewardChest>();
                Set(chest, "_loot", s_loot, "_view", chestView, "_cursed", cursed, "_choicePanel", s_chestPanel,
                    "_prompt", cursed ? "Открыть проклятый сундук" : "Открыть сундук");
                AddListener(chest, "_openedEvent", s_audio.PlayChest);
                s_interactables.Add(chest);
                if (chestIndex == 0) s_firstChest = chest;
            }
            Set(room, "_contentRoot", content, "_playerSpawn", spawn, "_enemies", Array.Empty<Health>(),
                "_chest", chest, "_exit", exit, "_countsAsCombat", combat, "_isBoss", boss);
            return room;
        }

        private static void BuildTerrain(Transform parent, bool boss)
        {
            SpriteRenderer floor = Visual("MineFloor", parent, Sprite("MineFloor_6Tiles_WithLegacyRails_4x4", 0), Vector2.zero, -100);
            floor.drawMode = SpriteDrawMode.Tiled;
            floor.size = new Vector2(15f, 9f);
            floor.color = boss ? new Color(0.68f, 0.61f, 0.75f) : new Color(0.78f, 0.8f, 0.84f);
            Wall("NorthWall", parent, new Vector2(0f, 4.5f), new Vector2(16f, 1f), 0);
            Wall("SouthWall", parent, new Vector2(0f, -4.5f), new Vector2(16f, 1f), 1);
            Wall("WestWall", parent, new Vector2(-7.5f, 0f), new Vector2(1f, 8f), 2);
            Wall("EastWallNorth", parent, new Vector2(7.5f, 2.75f), new Vector2(1f, 3.5f), 3);
            Wall("EastWallSouth", parent, new Vector2(7.5f, -2.75f), new Vector2(1f, 3.5f), 3);
            for (int index = 0; index < 4; index++)
            {
                Vector2 point = new(index % 2 == 0 ? -6f : 6f, index < 2 ? 3.15f : -3.15f);
                Visual("Crystal", parent, Sprite("MineDecorations_4x4", 9 + index % 3), point, -20);
            }
            for (int index = -4; index <= 4; index++)
                Visual("Rail", parent, Sprite("RailTracks_Clean_4x4", 0), new Vector2(index, -3.3f), -80);
            SpriteRenderer lamp = Visual("WallLamp", parent, Sprite("SpikesAndWallLamp_Animations_4x4", 8), new Vector2(-5f, 3.6f), 25);
            SpriteAnimator lampView = Animator(lamp, null, false, false);
            Animation(lampView, "Idle", Frames("SpikesAndWallLamp_Animations_4x4", 8, 4), 6f, true);
        }

        private static void Wall(string name, Transform parent, Vector2 position, Vector2 size, int sprite)
        {
            SpriteRenderer renderer = Visual(name, parent, Sprite("MineWalls_4x4", sprite), position, 20);
            renderer.drawMode = SpriteDrawMode.Tiled;
            renderer.size = size;
            renderer.gameObject.layer = 10;
            BoxCollider2D collider = renderer.gameObject.AddComponent<BoxCollider2D>();
            collider.size = size;
        }

        private static void DecorateSafeRoom(Transform parent, bool shrine, bool seal)
        {
            Visual("CampCart", parent, Sprite("MineDecorations_4x4", 6), new Vector2(-2f, 1.6f), 5);
            Visual("SupplyCrate", parent, Sprite("MineDecorations_4x4", 7), new Vector2(-3f, 1.6f), 5);
            if (!shrine) return;
            SpriteRenderer renderer = Visual("LuckShrine", parent, Sprite("Shrine_Seal_Lantern_Animations_4x4", 0), Vector2.zero, 15, 1.4f);
            SpriteAnimator view = Animator(renderer, null, false, false);
            Animation(view, "Idle", Frames("Shrine_Seal_Lantern_Animations_4x4", 0, 4), 5f, true);
            LuckShrine luckShrine = renderer.gameObject.AddComponent<LuckShrine>();
            Set(luckShrine, "_luck", s_luck, "_playerHealth", s_player.Health, "_bossHealth", s_bossHealth,
                "_runState", s_state, "_panel", s_shrinePanel, "_allowsBossSeal", seal,
                "_prompt", seal ? "Святилище: лечение и печать босса" : "Обменять удачу на лечение");
            s_interactables.Add(luckShrine);
            if (seal) s_lastShrine = luckShrine;
        }

        private static void CreateSpikes(Transform parent, Vector2 point)
        {
            SpriteRenderer renderer = Visual("SpikeTrap", parent, Sprite("SpikesAndWallLamp_Animations_4x4", 0), point, -10);
            SpriteAnimator view = Animator(renderer, null, false, false, "Retracted");
            Animation(view, "Retracted", Frames("SpikesAndWallLamp_Animations_4x4", 0, 1));
            Animation(view, "Warning", Frames("SpikesAndWallLamp_Animations_4x4", 1, 1));
            Animation(view, "Active", Frames("SpikesAndWallLamp_Animations_4x4", 2, 4), 10f);
            BoxCollider2D area = renderer.gameObject.AddComponent<BoxCollider2D>();
            area.isTrigger = true;
            area.size = Vector2.one * 0.7f;
            SpikeTrap trap = renderer.gameObject.AddComponent<SpikeTrap>();
            Set(trap, "_area", area, "_world", s_world, "_view", view, "_targetLayers", 1 << 8);
        }

        private static void AssignItemIcons()
        {
            string[] names = { "Whetstone", "WorkGloves", "LightBoots", "CopperFlask", "SpareBuckle", "CrookedPickaxe",
                "Piercer", "ColdOre", "SpringSoles", "Gunpowder", "ShardCore", "LightShield", "StrikeEcho", "VeinHeart", "UnluckyCrown" };
            for (int index = 0; index < names.Length; index++)
            {
                ItemDefinition item = AssetDatabase.LoadAssetAtPath<ItemDefinition>("Assets/_project/Data/DefaultItems/" + names[index] + ".asset");
                Set(item, "_icon", Sprite("ItemIcons_4x4", index));
            }
        }

        private static Transform CreateCanvas(string name)
        {
            var root = new GameObject(name, typeof(RectTransform));
            Canvas canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            root.AddComponent<GraphicRaycaster>();
            GameObject eventRoot = Go("EventSystem");
            eventRoot.AddComponent<EventSystem>();
            InputSystemUIInputModule module = eventRoot.AddComponent<InputSystemUIInputModule>();
            module.actionsAsset = s_actions;
            module.point = s_actionReferences["UI/Point"];
            module.leftClick = s_actionReferences["UI/Click"];
            module.submit = s_actionReferences["UI/Submit"];
            module.cancel = s_actionReferences["UI/Cancel"];
            module.move = s_actionReferences["UI/Navigate"];
            return root.transform;
        }

        private static RectTransform UiRect(string name, Transform parent, float x, float y, float width, float height)
        {
            var gameObject = new GameObject(name, typeof(RectTransform));
            var rect = (RectTransform)gameObject.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0f, 1f);
            rect.pivot = new Vector2(0f, 1f);
            rect.anchoredPosition = new Vector2(x, -y);
            rect.sizeDelta = new Vector2(width, height);
            return rect;
        }

        private static Image Panel(string name, Transform parent, float x, float y, float width, float height, Color color)
        {
            RectTransform rect = UiRect(name, parent, x, y, width, height);
            Image image = rect.gameObject.AddComponent<Image>();
            image.color = color;
            return image;
        }

        private static TMP_Text Text(string name, Transform parent, string text, float x, float y,
            float width, float height, float fontSize = 26f, Color? color = null, bool center = false)
        {
            RectTransform rect = UiRect(name, parent, x, y, width, height);
            TextMeshProUGUI label = rect.gameObject.AddComponent<TextMeshProUGUI>();
            label.font = s_font;
            label.text = text;
            label.fontSize = fontSize;
            label.color = color ?? new Color(0.88f, 0.9f, 0.94f);
            label.alignment = center ? TextAlignmentOptions.Center : TextAlignmentOptions.MidlineLeft;
            label.raycastTarget = false;
            label.textWrappingMode = TextWrappingModes.Normal;
            return label;
        }

        private static Button Button(string text, Transform parent, float x, float y, float width = 600f,
            float height = 72f, bool accent = false)
        {
            Image image = Panel(text, parent, x, y, width, height,
                accent ? new Color(0.25f, 0.18f, 0.08f) : new Color(0.11f, 0.14f, 0.19f));
            Button button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            ColorBlock colors = button.colors;
            colors.highlightedColor = new Color(1.35f, 1.25f, 1.1f);
            colors.pressedColor = new Color(0.7f, 0.8f, 0.9f);
            colors.disabledColor = new Color(0.45f, 0.45f, 0.45f);
            button.colors = colors;
            Outline outline = image.gameObject.AddComponent<Outline>();
            outline.effectColor = accent ? s_amber : new Color(0.25f, 0.35f, 0.44f);
            outline.effectDistance = new Vector2(2f, -2f);
            Text("Label", image.transform, text, 8f, 0f, width - 16f, height, 27f,
                accent ? s_amber : (Color?)null, true);
            return button;
        }

        private static Image Icon(string name, Transform parent, Sprite sprite, float x, float y, float size)
        {
            Image image = Panel(name, parent, x, y, size, size, Color.white);
            image.sprite = sprite;
            image.preserveAspect = true;
            image.raycastTarget = false;
            return image;
        }

        private static void BuildGameUI()
        {
            Transform canvas = CreateCanvas("GameUI");
            Image header = Panel("HUD Header", canvas, 0f, 0f, 1920f, 112f, s_panel);
            Panel("Amber Rule", canvas, 0f, 110f, 1920f, 2f, s_amber);
            TMP_Text healthText = Text("Health", header.transform, "HP", 30f, 14f, 400f, 82f, 32f, s_cyan);
            TMP_Text roomText = Text("Depth", header.transform, "НА ДНЕ УДАЧИ", 480f, 23f, 850f, 66f, 26f, null, true);
            TMP_Text luckText = Text("Luck", header.transform, "Удача", 1390f, 12f, 500f, 90f, 25f, s_amber);
            Image inventory = Panel("Inventory", canvas, 1680f, 170f, 220f, 570f, new Color(0.035f, 0.047f, 0.075f, 0.85f));
            Text("Inventory Title", inventory.transform, "СБОРКА", 16f, 12f, 190f, 40f, 22f, s_cyan);
            TMP_Text inventoryText = Text("Items", inventory.transform, "", 16f, 62f, 190f, 490f, 19f);
            inventoryText.alignment = TextAlignmentOptions.TopLeft;
            TMP_Text promptText = Text("Interaction Hint", canvas, "", 480f, 930f, 960f, 65f, 29f, s_amber, true);
            Text("Controls", canvas, "WASD — движение   •   ЛКМ — бросок   •   ПРОБЕЛ — рывок   •   E — действие   •   ESC — пауза",
                25f, 1010f, 1700f, 52f, 22f, new Color(0.6f, 0.68f, 0.77f));
            Image rewardPanel = Panel("Reward Card", canvas, 660f, 770f, 600f, 140f, s_panel);
            Image rewardIcon = Icon("Item Icon", rewardPanel.transform, Sprite("ItemIcons_4x4", 0), 14f, 18f, 104f);
            TMP_Text rewardText = Text("Reward", rewardPanel.transform, "", 136f, 12f, 450f, 116f, 23f);
            Image bossPanel = Panel("Boss HUD", canvas, 470f, 135f, 980f, 78f, s_panel);
            Text("Boss Name", bossPanel.transform, "СМОТРИТЕЛЬ ХРАНИЛИЩА", 20f, 2f, 940f, 30f, 20f, s_amber, true);
            Panel("Bar Background", bossPanel.transform, 20f, 40f, 940f, 22f, new Color(0.2f, 0.12f, 0.15f));
            Image bossBar = Panel("Boss Health Fill", bossPanel.transform, 20f, 40f, 940f, 22f, new Color(0.95f, 0.3f, 0.22f));
            bossBar.type = Image.Type.Filled;
            bossBar.fillMethod = Image.FillMethod.Horizontal;
            s_hud = Component<HudPresenter>("HudPresenter", s_systems);
            Set(s_hud, "_health", s_player.Health, "_luck", s_luck, "_inventory", s_inventory,
                "_interactor", s_interactor, "_rooms", s_director, "_state", s_state,
                "_healthText", healthText, "_luckText", luckText, "_roomText", roomText,
                "_promptText", promptText, "_inventoryText", inventoryText,
                "_rewardText", rewardText, "_rewardIcon", rewardIcon, "_rewardPanel", rewardPanel.gameObject,
                "_bossBar", bossBar, "_bossPanel", bossPanel.gameObject);
            rewardPanel.gameObject.SetActive(false);
            bossPanel.gameObject.SetActive(false);

            Image chestRoot = Panel("Chest Choice Overlay", canvas, 0f, 0f, 1920f, 1080f, new Color(0f, 0f, 0f, 0.82f));
            Image chestBox = Panel("Chest Choice", chestRoot.transform, 520f, 260f, 880f, 560f, s_panel);
            Text("Title", chestBox.transform, "ПРОКЛЯТЫЙ СУНДУК", 40f, 28f, 800f, 66f, 38f, s_amber, true);
            Text("Description", chestBox.transform,
                "Один предмет без штрафа — или два предмета и +1 к урону врагов до конца забега.\nВторая награда не может быть легендарной.",
                55f, 110f, 770f, 130f, 26f, null, true);
            Button ordinary = Button("СНЯТЬ ПРОКЛЯТИЕ · 1 ПРЕДМЕТ", chestBox.transform, 60f, 275f, 760f, 66f);
            Button cursed = Button("ПРИНЯТЬ ПРОКЛЯТИЕ · 2 ПРЕДМЕТА", chestBox.transform, 60f, 358f, 760f, 66f, true);
            Button closeChest = Button("ПОЗЖЕ", chestBox.transform, 60f, 441f, 760f, 60f);
            s_chestPanel = Component<ChestChoicePanel>("ChestChoicePresenter", s_systems);
            Set(s_chestPanel, "_input", s_input, "_panel", chestRoot.gameObject, "_curseButton", cursed);
            UnityEventTools.AddPersistentListener(ordinary.onClick, s_chestPanel.OpenNormally);
            UnityEventTools.AddPersistentListener(cursed.onClick, s_chestPanel.OpenCursed);
            UnityEventTools.AddPersistentListener(closeChest.onClick, s_chestPanel.Close);
            chestRoot.gameObject.SetActive(false);

            Image shrineRoot = Panel("Shrine Overlay", canvas, 0f, 0f, 1920f, 1080f, new Color(0f, 0f, 0f, 0.82f));
            Image shrineBox = Panel("Shrine Choice", shrineRoot.transform, 520f, 245f, 880f, 590f, s_panel);
            Text("Title", shrineBox.transform, "СВЯТИЛИЩЕ УДАЧИ", 40f, 25f, 800f, 66f, 38f, s_cyan, true);
            TMP_Text description = Text("Description", shrineBox.transform, "", 55f, 110f, 770f, 145f, 26f, null, true);
            Button heal = Button("ПЕРЕВЕСТИ ДУХ · +2 HP", shrineBox.transform, 60f, 285f, 760f, 66f, true);
            Button seal = Button("НАДЛОМИТЬ ПЕЧАТЬ БОССА", shrineBox.transform, 60f, 368f, 760f, 66f);
            Button closeShrine = Button("ВЕРНУТЬСЯ В ШАХТУ", shrineBox.transform, 60f, 451f, 760f, 60f);
            s_shrinePanel = Component<ShrinePanel>("ShrinePresenter", s_systems);
            Set(s_shrinePanel, "_input", s_input, "_panel", shrineRoot.gameObject,
                "_healButton", heal, "_sealButton", seal, "_description", description);
            UnityEventTools.AddPersistentListener(heal.onClick, s_shrinePanel.Heal);
            UnityEventTools.AddPersistentListener(seal.onClick, s_shrinePanel.BreakSeal);
            UnityEventTools.AddPersistentListener(closeShrine.onClick, s_shrinePanel.Close);
            shrineRoot.gameObject.SetActive(false);

            MainMenuController returnToMenu = Component<MainMenuController>("ReturnToMenu", s_systems);
            Set(returnToMenu, "_gameScene", "MainMenu");
            Image pauseRoot = Panel("Pause Overlay", canvas, 0f, 0f, 1920f, 1080f, new Color(0f, 0f, 0f, 0.85f));
            Image pauseBox = Panel("Pause", pauseRoot.transform, 610f, 250f, 700f, 580f, s_panel);
            Text("Title", pauseBox.transform, "ПАУЗА", 40f, 35f, 620f, 90f, 58f, s_amber, true);
            Button resume = Button("ПРОДОЛЖИТЬ", pauseBox.transform, 80f, 175f, 540f, 75f, true);
            Button restartPause = Button("НОВЫЙ ЗАБЕГ", pauseBox.transform, 80f, 278f, 540f, 75f);
            Button menuPause = Button("ГЛАВНОЕ МЕНЮ", pauseBox.transform, 80f, 381f, 540f, 75f);
            UnityEventTools.AddPersistentListener(resume.onClick, s_run.TogglePause);
            UnityEventTools.AddPersistentListener(restartPause.onClick, s_run.Restart);
            UnityEventTools.AddPersistentListener(menuPause.onClick, returnToMenu.Play);
            pauseRoot.gameObject.SetActive(false);
            Image resultRoot = Panel("Result Overlay", canvas, 0f, 0f, 1920f, 1080f, new Color(0.02f, 0.03f, 0.05f, 0.96f));
            TMP_Text resultText = Text("Run Result", resultRoot.transform, "", 610f, 150f, 700f, 470f, 35f, null, true);
            Button restart = Button("ЕЩЁ ОДИН ЗАБЕГ", resultRoot.transform, 690f, 670f, 540f, 78f, true);
            Button menu = Button("ГЛАВНОЕ МЕНЮ", resultRoot.transform, 690f, 775f, 540f, 78f);
            UnityEventTools.AddPersistentListener(restart.onClick, s_run.Restart);
            UnityEventTools.AddPersistentListener(menu.onClick, returnToMenu.Play);
            resultRoot.gameObject.SetActive(false);
            Set(s_run, "_input", s_input, "_playerHealth", s_player.Health, "_state", s_state, "_rooms", s_director,
                "_modals", new ModalPanel[] { s_chestPanel, s_shrinePanel }, "_pausePanel", pauseRoot.gameObject,
                "_resultPanel", resultRoot.gameObject, "_resultText", resultText, "_sceneName", "RogalikDemo");
            AddListener(s_run, "_wonEvent", s_audio.PlayVictory);
            AddListener(s_run, "_lostEvent", s_audio.PlayDefeat);
            Image reticle = Icon("Aim Reticle", canvas, Sprite("HUD_Icons_4x4", 12), 0f, 0f, 30f);
            ((RectTransform)reticle.transform).pivot = Vector2.one * 0.5f;
            AimReticle reticleController = Component<AimReticle>("AimReticleController", s_systems);
            Set(reticleController, "_input", s_input, "_canvas", (RectTransform)canvas,
                "_reticle", (RectTransform)reticle.transform, "_visual", reticle.gameObject);
        }

        private static void AddListener(Object target, string field, UnityEngine.Events.UnityAction action)
        {
            UnityEventTools.AddPersistentListener((UnityEngine.Events.UnityEvent)GetManagedField(target, field), action);
            EditorUtility.SetDirty(target);
        }

        private static GameObject CreateEffectPrefab(string name, string atlas, int start)
        {
            GameObject prototype = Go(name);
            SpriteRenderer renderer = prototype.AddComponent<SpriteRenderer>();
            renderer.sprite = Sprite(atlas, start);
            renderer.sharedMaterial = s_spriteMaterial;
            renderer.sortingOrder = 40;
            SpriteAnimator animator = Animator(renderer, null, false, false, "Effect");
            Animation(animator, "Effect", Frames(atlas, start, 8), 14f);
            prototype.AddComponent<TimedVisualEffect>();
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(prototype, Root + "/Prefabs/" + name + ".prefab");
            Object.DestroyImmediate(prototype);
            return prefab;
        }

        private static void PrepareAudio()
        {
            EnsureFolder(Root + "/Audio");
            s_audio = Component<AudioCuePlayer>("AudioCues", s_systems);
            AudioSource source = s_audio.gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.volume = 0.55f;
            Set(s_audio, "_source", source,
                "_throw", CreateSound("Throw", 0.13f, 520f, 180f, 0.15f),
                "_hit", CreateSound("Hit", 0.1f, 160f, 60f, 0.4f),
                "_hurt", CreateSound("Hurt", 0.2f, 220f, 75f, 0.25f),
                "_chest", CreateSound("Chest", 0.5f, 880f, 1320f, 0f),
                "_dash", CreateSound("Dash", 0.12f, 220f, 90f, 0.65f),
                "_victory", CreateSound("Victory", 0.85f, 440f, 1320f, 0f),
                "_defeat", CreateSound("Defeat", 0.75f, 330f, 110f, 0f));
        }

        private static AudioClip CreateSound(string name, float duration, float from, float to, float noise)
        {
            const int sampleRate = 22050;
            int count = Mathf.RoundToInt(sampleRate * duration);
            string path = Root + "/Audio/" + name + ".wav";
            using (var writer = new BinaryWriter(File.Create(path)))
            {
                writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF")); writer.Write(36 + count * 2);
                writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt ")); writer.Write(16);
                writer.Write((short)1); writer.Write((short)1); writer.Write(sampleRate);
                writer.Write(sampleRate * 2); writer.Write((short)2); writer.Write((short)16);
                writer.Write(System.Text.Encoding.ASCII.GetBytes("data")); writer.Write(count * 2);
                var random = new System.Random(1254 + name.Length);
                double phase = 0d;
                for (int index = 0; index < count; index++)
                {
                    float progress = index / (float)count;
                    float frequency = Mathf.Lerp(from, to, progress);
                    if (name == "Victory") frequency = new[] { 440f, 660f, 880f, 1320f }[Mathf.Min(3, (int)(progress * 4f))];
                    phase += Math.PI * 2d * frequency / sampleRate;
                    float sample = (float)Math.Sin(phase) * (1f - noise) + ((float)random.NextDouble() * 2f - 1f) * noise;
                    float envelope = Mathf.Min(progress * 100f, 1f) * Mathf.Pow(1f - progress, 2f);
                    writer.Write((short)(Mathf.Clamp(sample * envelope * 0.35f, -1f, 1f) * 32767f));
                }
            }
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        }

        private static void BuildMainMenu()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "MainMenu";
            Camera camera = Component<Camera>("Main Camera");
            camera.tag = "MainCamera";
            camera.transform.position = new Vector3(0f, 0f, -10f);
            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = s_ink;
            camera.gameObject.AddComponent<AudioListener>();
            MainMenuController controller = Component<MainMenuController>("MainMenuController");
            Set(controller, "_gameScene", "RogalikDemo");
            Transform canvas = CreateCanvas("MainMenuUI");
            Panel("Background", canvas, 0f, 0f, 1920f, 1080f, s_ink);
            Panel("Left Stripe", canvas, 190f, 190f, 5f, 690f, s_amber);
            Text("Kicker", canvas, "2D РОГАЛИК   /   ИГРА С УДАЧЕЙ", 245f, 190f, 1100f, 60f, 24f, s_cyan);
            Text("Title", canvas, "НА ДНЕ\n<color=#FFC058>УДАЧИ</color>", 235f, 255f, 1100f, 300f, 112f);
            Text("Subtitle", canvas, "Спустись в шахту. Собери свою комбинацию предметов.\nСохрани удачу ради легендарки — или потрать её, чтобы выжить.",
                245f, 555f, 1000f, 100f, 28f);
            Button play = Button("НАЧАТЬ ЗАБЕГ", canvas, 250f, 705f, 650f, 88f, true);
            Button quit = Button("ВЫЙТИ", canvas, 250f, 825f, 650f, 72f);
            UnityEventTools.AddPersistentListener(play.onClick, controller.Play);
            UnityEventTools.AddPersistentListener(quit.onClick, controller.Quit);
            Icon("Warden Art", canvas, Sprite("VaultWarden_Animations_8x8", 0), 1280f, 295f, 520f);
            Text("Boss Caption", canvas, "СМОТРИТЕЛЬ ЖДЁТ", 1280f, 835f, 520f, 60f, 24f, s_amber, true);
            Text("Footer", canvas, "WASD — движение  ·  ЛКМ — бросок  ·  ПРОБЕЛ — рывок  ·  E — действие  ·  ESC — пауза",
                245f, 980f, 1450f, 50f, 22f, new Color(0.52f, 0.6f, 0.68f));
            EditorSceneManager.SaveScene(scene, Root + "/Scenes/MainMenu.unity");
        }
    }
}
#endif
