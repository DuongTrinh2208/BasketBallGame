using DG.Tweening;
using UnityEngine;

namespace BasketballGame.Camera
{
    public class CameraShake : MonoBehaviour
    {
        [SerializeField] private float duration = 0.25f;
        [SerializeField] private float strength = 0.25f;
        [SerializeField] private int vibrato = 12;
        [SerializeField] private float randomness = 90f;

        private Tween shakeTween;

        public void Shake()
        {
            shakeTween?.Kill();

            shakeTween = transform.DOShakePosition(
                duration,
                strength,
                vibrato,
                randomness,
                fadeOut: true
            );
        }

        private void OnDestroy()
        {
            shakeTween?.Kill();
        }
    }
}