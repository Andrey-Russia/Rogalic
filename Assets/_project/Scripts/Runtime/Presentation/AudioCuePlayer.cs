using UnityEngine;

namespace Rogalik
{
    public sealed class AudioCuePlayer : MonoBehaviour
    {
        [SerializeField] private AudioSource _source;
        [SerializeField] private AudioClip _throw;
        [SerializeField] private AudioClip _hit;
        [SerializeField] private AudioClip _hurt;
        [SerializeField] private AudioClip _chest;
        [SerializeField] private AudioClip _dash;
        [SerializeField] private AudioClip _victory;
        [SerializeField] private AudioClip _defeat;
        public void PlayThrow() => _source.PlayOneShot(_throw, 0.5f);
        public void PlayHit() => _source.PlayOneShot(_hit, 0.6f);
        public void PlayHurt() => _source.PlayOneShot(_hurt, 0.8f);
        public void PlayChest() => _source.PlayOneShot(_chest, 0.8f);
        public void PlayDash() => _source.PlayOneShot(_dash, 0.5f);
        public void PlayVictory() => _source.PlayOneShot(_victory, 0.8f);
        public void PlayDefeat() => _source.PlayOneShot(_defeat, 0.8f);
    }
}
