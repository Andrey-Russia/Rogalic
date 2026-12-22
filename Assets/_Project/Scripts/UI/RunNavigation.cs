using UnityEngine;
using UnityEngine.SceneManagement;

namespace GunSurprise.UI
{
    public sealed class RunNavigation : MonoBehaviour
    {
        [SerializeField] private string _mainMenuPath = "Assets/_Project/Scenes/MainMenu.unity";

        private bool _isLoading;

        public void Restart()
        {
            LoadScene(SceneManager.GetActiveScene().path);
        }

        public void ReturnToMenu()
        {
            LoadScene(_mainMenuPath);
        }

        private void LoadScene(string scenePath)
        {
            if (_isLoading)
            {
                return;
            }

            _isLoading = true;

            SceneManager.LoadSceneAsync(scenePath, LoadSceneMode.Single);
        }
    }
}