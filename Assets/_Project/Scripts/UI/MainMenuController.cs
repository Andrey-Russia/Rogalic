using UnityEngine;
using UnityEngine.SceneManagement;


namespace GunSuprise.UI
{
    public sealed class MainMenuController : MonoBehaviour
    {
        private bool _isLoading;

        public void Play()
        {
            if (_isLoading)
            {
                return;
            }

            _isLoading = true;
            SceneManager.LoadSceneAsync(1);
        }

        public void Quit()
        {
            if (_isLoading)
            {
                return;
            }

            Application.Quit();
        }
    }
}