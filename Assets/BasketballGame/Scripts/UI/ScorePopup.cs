using DG.Tweening;
using TMPro;
using UnityEngine;

namespace BasketballGame.UI
{
    public class ScorePopup : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TextMeshProUGUI scoreText;

        [Header("Animation")]
        [SerializeField] private float moveUpDistance = 1.5f;
        [SerializeField] private float duration = 0.8f;
        [SerializeField] private float startScale = 0.8f;
        [SerializeField] private float endScale = 1.15f;

        private Sequence _sequence;

        public void Play(string message)
        {
            scoreText.text = message;

            Transform cachedTransform = transform;
            Vector3 startPos = cachedTransform.position;
            Vector3 endPos = startPos + Vector3.up * moveUpDistance;

            cachedTransform.localScale = Vector3.one * startScale;

            _sequence?.Kill();
            _sequence = DOTween.Sequence();

            _sequence.Join(cachedTransform.DOMove(endPos, duration).SetEase(Ease.OutQuad));
            _sequence.Join(cachedTransform.DOScale(endScale, duration * 0.35f).SetEase(Ease.OutBack));
            _sequence.Join(scoreText.DOFade(0f, duration).SetEase(Ease.InQuad));

            _sequence.OnComplete(() =>
            {
                Destroy(gameObject);
            });
        }

        private void OnDestroy()
        {
            _sequence?.Kill();
        }
    }
}