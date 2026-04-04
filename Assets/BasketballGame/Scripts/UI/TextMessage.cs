using DG.Tweening;
using TMPro;
using UnityEngine;

namespace BasketballGame.UI
{
    public class TextMessage : MonoBehaviour
    {
        [SerializeField] 
        private TextMeshProUGUI txtMessage;
        
        [SerializeField] 
        private float duration = 0.8f;
        [SerializeField]
        private float fadeDuration = 0.25f;
        
        private Sequence _sequence;
        
        private void Start()
        {
            SetAlpha(0f);
        }
        
        public void SetMessage(string message)
        {
            txtMessage.text = message;
        }
        
        public void PlayFadeAnim()
        {
           _sequence?.Kill();
           
            SetAlpha(0f);
            
            _sequence = DOTween.Sequence();
            _sequence.Append(txtMessage.DOFade(1f, fadeDuration));
            _sequence.AppendInterval(duration);
            _sequence.Append(txtMessage.DOFade(0f, fadeDuration));
        }

        private void SetAlpha(float alpha)
        {
            Color c = txtMessage.color;
            c.a = alpha;
            txtMessage.color = c;
        }

        private void OnDestroy()
        {
            _sequence?.Kill();
        }
    }
}