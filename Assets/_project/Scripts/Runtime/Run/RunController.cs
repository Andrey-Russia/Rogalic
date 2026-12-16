using TMPro;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;

namespace Rogalik
{
    public sealed class RunController : MonoBehaviour
    {
        [SerializeField] private PlayerInputSource _input;
        [SerializeField] private Health _playerHealth;
        [SerializeField] private RunState _state;
        [SerializeField] private RoomDirector _rooms;
        [SerializeField] private ModalPanel[] _modals;
        [SerializeField] private GameObject _pausePanel;
        [SerializeField] private GameObject _resultPanel;
        [SerializeField] private TMP_Text _resultText;
        [SerializeField] private string _sceneName = "SampleScene";
        [SerializeField, Min(0f)] private float _deathAnimationDelay = 0.65f;
        [SerializeField] private UnityEvent _wonEvent = new();
        [SerializeField] private UnityEvent _lostEvent = new();
        private bool _finished;
        private bool _ending;
        private bool _paused;
        private float _elapsed;

        private void OnEnable()
        {
            _input.PauseRequested += TogglePause;
            _playerHealth.Died += Lose;
            _rooms.Completed += Win;
        }

        private void OnDisable()
        {
            _input.PauseRequested -= TogglePause;
            _playerHealth.Died -= Lose;
            _rooms.Completed -= Win;
            Time.timeScale = 1f;
        }

        private void Start()
        {
            Time.timeScale = 1f;
            _input.GameplayEnabled = true;
            _pausePanel.SetActive(false);
            _resultPanel.SetActive(false);
            _rooms.Begin();
        }

        private void Update() { if (!_finished && !_ending) _elapsed += Time.deltaTime; }

        public void TogglePause()
        {
            if (_finished || _ending) return;
            foreach (ModalPanel modal in _modals) if (modal.IsOpen) return;
            _paused = !_paused;
            Time.timeScale = _paused ? 0f : 1f;
            _input.GameplayEnabled = !_paused;
            _pausePanel.SetActive(_paused);
        }

        public void Restart()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(_sceneName);
        }

        public void Quit() => Application.Quit();
        private void Win() => Finish(true);
        private void Lose()
        {
            if (_finished || _ending) return;
            _ending = true;
            _input.GameplayEnabled = false;
            StartCoroutine(ShowLossAfterAnimation());
        }

        private IEnumerator ShowLossAfterAnimation()
        {
            yield return new WaitForSeconds(_deathAnimationDelay);
            Finish(false);
        }

        private void Finish(bool victory)
        {
            if (_finished) return;
            _finished = true;
            if (victory) _wonEvent.Invoke();
            else _lostEvent.Invoke();
            foreach (ModalPanel modal in _modals) modal.Close();
            _input.GameplayEnabled = false;
            _pausePanel.SetActive(false);
            _resultPanel.SetActive(true);
            Time.timeScale = 0f;
            _resultText.text = $"{(victory ? "Победа" : "Поражение")}\n"
                + $"Время: {Mathf.FloorToInt(_elapsed / 60f):00}:{Mathf.FloorToInt(_elapsed % 60f):00}\n"
                + $"Комнаты: {_rooms.ClearedCombatRooms}/{_rooms.TotalCombatRooms}\n"
                + $"Сундуки: {_state.OpenedChests}\nЛегендарки: {_state.Legendaries}\n"
                + $"Потрачено удачи: {_state.SpentMarks}\nПроклятия: {_state.Curses}";
        }
    }
}
