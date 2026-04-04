using DG.Tweening;
using TMPro;
using UnityEngine;

namespace BasketballGame.UI
{
    public class ScoreText : MonoBehaviour
    {
        [SerializeField] 
        private TextMeshProUGUI txtScore;
        
        [Header("Animation")]
        [SerializeField] private float punchScale = 0.25f;
        [SerializeField] private float duration = 0.25f;
        [SerializeField] private int vibrato = 8;
        [SerializeField] private float elasticity = 0.9f;

        private Tween punchTween;

        public void SetScore(int score)
        {
            txtScore.text = $"Score: {score}";
            PlayPunch();
        }

        private void PlayPunch()
        {
            if (txtScore == null)
                return;
            
            punchTween?.Kill();

            var t = txtScore.transform;
            t.localScale = Vector3.one;

            punchTween = t.DOPunchScale(
                Vector3.one * punchScale,
                duration,
                vibrato,
                elasticity
            );
        }

        private void OnDestroy()
        {
            punchTween?.Kill();
        }
    }
}