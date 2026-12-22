using GunSurprise.Gameplay;
using TMPro;
using UnityEngine;

namespace GunSurprise.UI
{
    public sealed class WaveHudView : MonoBehaviour
    {
        [SerializeField] private WaveController _source;

        [SerializeField] private TMP_Text _waveText;

        [SerializeField] private TMP_Text _timerText;

        private void OnEnable()
        {
            _source.HudChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            _source.HudChanged -= Refresh;
        }

        private void Refresh()
        {
            _waveText.SetText("{0}/{1}", _source.CurrentWave, _source.TotalWaves);

            _timerText.SetText("{0}", _source.RemainingSeconds);
        }
    }
}