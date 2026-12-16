#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace Rogalik
{
    // Editor-only fixture; its GameObject is tagged EditorOnly and excluded from builds.
    public sealed class DemoPlayModeChecks : MonoBehaviour
    {
        [SerializeField] private CombatActor _player;
        [SerializeField] private PlayerInputSource _input;
        [SerializeField] private PlayerContext _context;
        [SerializeField] private CombatWorld _world;
        [SerializeField] private Camera _camera;
        [SerializeField] private RoomDirector _rooms;
        [SerializeField] private LuckMeter _luck;
        [SerializeField] private LootService _loot;
        [SerializeField] private RunState _state;
        [SerializeField] private CombatActor _firstEnemy;
        [SerializeField] private RewardChest _firstChest;
        [SerializeField] private Health _bossHealth;
        [SerializeField] private LuckShrine _lastShrine;
        private readonly List<string> _results = new();
        private int _errors;
        private int _failures;
        private Keyboard _keyboard;
        private Mouse _mouse;
        private readonly List<InputDevice> _suspendedPointers = new();
        private string _mode;

        private void Start()
        {
            string marker = Path.GetFullPath("Logs/RogalikSmokeTest.request");
            if (!File.Exists(marker)) return;
            _mode = File.ReadAllText(marker).Trim();
            File.Delete(marker);
            Application.logMessageReceived += HandleLog;
            foreach (InputDevice device in InputSystem.devices)
            {
                if (device is Mouse && device.enabled)
                {
                    _suspendedPointers.Add(device);
                    InputSystem.DisableDevice(device);
                }
            }
            _keyboard = InputSystem.AddDevice<Keyboard>("RogalikTestKeyboard");
            _mouse = InputSystem.AddDevice<Mouse>("RogalikTestMouse");
            StartCoroutine(RunChecks());
        }

        private void HandleLog(string condition, string stack, LogType type)
        {
            if (type != LogType.Exception && type != LogType.Error && type != LogType.Assert) return;
            _errors++;
            _results.Add("UNITY ERROR: " + condition);
        }

        private IEnumerator RunChecks()
        {
            yield return new WaitForSeconds(0.5f);
            Check(_player.Health.IsAlive && _player.Health.Current == 6f, "player starts at 6 HP");
            Check(_input.GameplayEnabled, "gameplay input enabled");
            if (_mode == "defeat")
            {
                _player.Health.RestoreFull();
                _player.Health.TryTakeDamage(new DamageInfo(1000f, _player.Position + Vector2.up));
                yield return new WaitForSecondsRealtime(1.2f);
                Check(!_player.IsAlive && !_input.GameplayEnabled && Time.timeScale == 0f, "death opens result and pauses game");
                Finish();
                yield break;
            }

            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(Key.Escape));
            yield return new WaitForSecondsRealtime(0.1f);
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState());
            yield return new WaitForSecondsRealtime(0.1f);
            Check(Time.timeScale == 0f && !_input.GameplayEnabled, "Escape pauses gameplay through Input System");
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(Key.Escape));
            yield return new WaitForSecondsRealtime(0.1f);
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState());
            yield return new WaitForSecondsRealtime(0.1f);
            Check(Time.timeScale == 1f && _input.GameplayEnabled, "Escape resumes gameplay through Input System");

            Vector2 start = _player.Position;
            KeyboardState keys = new(Key.D);
            InputSystem.QueueStateEvent(_keyboard, keys);
            yield return new WaitForSeconds(0.45f);
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState());
            yield return new WaitForSeconds(0.05f);
            Check(_player.Position.x > start.x + 0.8f, "WASD moves Rigidbody2D through Input System");
            Vector2 beforeDash = _player.Position;
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(Key.D, Key.Space));
            yield return new WaitForSeconds(0.22f);
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState());
            yield return new WaitForSeconds(0.05f);
            Check(_player.Position.x > beforeDash.x + 1f, "dash input moves player");
            _player.Health.TryTakeDamage(new DamageInfo(1f, _player.Position + Vector2.up));
            Check(_player.Health.Current == 5f, "damage reduces health");
            _player.Health.Heal(1f);
            Check(_player.Health.Current == 6f, "healing restores health");

            for (int index = 0; index < 9; index++) _luck.RecordPrimaryReward(ItemRarity.Common);
            Check(_luck.GuaranteesNext, "guarantee is ready after nine failures");
            _loot.OpenChest(false);
            Check(_state.Legendaries == 1 && _luck.Marks == 0, "guaranteed chest grants legendary and resets luck");
            _rooms.Advance();
            yield return new WaitForSeconds(0.2f);
            Check(_firstEnemy.gameObject.activeInHierarchy && _firstEnemy.IsAlive, "first combat room activates enemy");
            _player.Body.position = _firstEnemy.Position + Vector2.left * 2f;
            yield return new WaitForFixedUpdate();
            float deadline = Time.time + 8f;
            while (_firstEnemy.IsAlive && Time.time < deadline)
            {
                Vector2 screen = _camera.WorldToScreenPoint(_firstEnemy.Position);
                MouseState mouseState = new MouseState { position = screen }.WithButton(MouseButton.Left);
                InputState.Change(_mouse, mouseState);
                yield return null;
            }
            InputState.Change(_mouse, new MouseState());
            Check(!_firstEnemy.IsAlive && _rooms.ClearedCombatRooms == 1, "aimed projectiles kill enemy and clear room");
            if (_firstEnemy.IsAlive) _results.Add("DIAGNOSTIC: enemy HP=" + _firstEnemy.Health.Current
                + "; attack=" + _input.IsAttacking + "; pointer=" + _input.PointerPosition);
            if (_firstEnemy.IsAlive)
            {
                _world.DamageArea(Vector2.zero, 100f, 10000f, Faction.Player);
                yield return new WaitForSeconds(0.1f);
            }
            _player.Body.position = _firstChest.Position - Vector2.right * 0.5f;
            yield return new WaitForSeconds(0.1f);
            int previousChests = _state.OpenedChests;
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState(Key.E));
            yield return new WaitForSeconds(0.1f);
            InputSystem.QueueStateEvent(_keyboard, new KeyboardState());
            Check(_state.OpenedChests == previousChests + 1, "E opens unlocked chest through interactor");
            _loot.OpenChest(true);
            Check(_state.Curses == 1, "cursed chest applies one curse");
            while (_luck.Marks < 6) _luck.RecordPrimaryReward(ItemRarity.Common);
            _player.Health.RestoreFull();
            _player.Health.TryTakeDamage(new DamageInfo(1f, _player.Position));
            int marks = _luck.Marks;
            _lastShrine.Heal();
            Check(_player.Health.Current == _player.Health.Maximum && _luck.Marks == marks - 3,
                "shrine heals and spends three marks");
            _lastShrine.BreakSeal();
            Check(Mathf.Approximately(_bossHealth.Maximum, 510f), "seal weakens inactive boss from 600 to 510 HP");
            _context.EnableLightShield();
            yield return new WaitForSeconds(0.8f);
            _player.Health.TryTakeDamage(new DamageInfo(1f, _player.Position));
            Check(!_player.Health.HasShield && _player.Health.Current == _player.Health.Maximum, "shield absorbs damage");
            for (int index = 0; index < 3; index++) _context.NotifyRoomCleared();
            Check(_player.Health.HasShield, "light shield recharges after three rooms");

            for (int index = 0; index < 20 && !_bossHealth.gameObject.activeInHierarchy; index++)
            {
                _world.DamageArea(Vector2.zero, 100f, 10000f, Faction.Player);
                _rooms.Advance();
                yield return new WaitForSeconds(0.08f);
            }
            Check(_bossHealth.gameObject.activeInHierarchy, "room route reaches boss");
            Check(_rooms.ClearedCombatRooms == 12, "twelve combat rooms are tracked");
            _player.Health.ProtectFor(30f);
            _bossHealth.TryTakeDamage(new DamageInfo(300f, _player.Position));
            yield return new WaitForSeconds(7f);
            Check(_bossHealth.IsAlive, "boss phase and attacks run without early death");
            _world.DamageArea(Vector2.zero, 100f, 10000f, Faction.Player);
            yield return new WaitForSeconds(0.9f);
            _rooms.Advance();
            yield return new WaitForSecondsRealtime(0.3f);
            Check(!_input.GameplayEnabled && Time.timeScale == 0f, "boss exit opens victory result");
            Finish();
        }

        private void Check(bool condition, string description)
        {
            _results.Add((condition ? "PASS: " : "FAIL: ") + description);
            if (!condition) _failures++;
        }

        private void Finish()
        {
            _results.Add("Unity exceptions/errors during test: " + _errors);
            _results.Add("Failed checks: " + _failures);
            string path = Path.GetFullPath("Logs/RogalikSmokeTest_" + (_mode == "defeat" ? "defeat" : "victory") + ".txt");
            File.WriteAllLines(path, _results);
            Debug.Log("ROGALIK_SMOKE_TEST_FINISHED: " + path);
        }

        private void OnDestroy()
        {
            Application.logMessageReceived -= HandleLog;
            if (_keyboard != null && _keyboard.added) InputSystem.RemoveDevice(_keyboard);
            if (_mouse != null && _mouse.added) InputSystem.RemoveDevice(_mouse);
            foreach (InputDevice device in _suspendedPointers)
                if (device.added) InputSystem.EnableDevice(device);
        }
    }
}
#endif


