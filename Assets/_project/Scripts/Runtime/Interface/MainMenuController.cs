using UnityEngine;
using UnityEngine.SceneManagement;

namespace Rogalik
{
    public sealed class MainMenuController : MonoBehaviour
    {
        [SerializeField] private string _gameScene = "SampleScene";
        private bool _loading;

        public void Play()
        {
            if (_loading) return;
            _loading = true;
            Time.timeScale = 1f;
            SceneManager.LoadSceneAsync(_gameScene);
        }

        public void Quit() => Application.Quit();
    }
}
