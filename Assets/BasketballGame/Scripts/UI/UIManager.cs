using TMPro;
using UnityEngine;

namespace BasketballGame.UI
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance;

        [SerializeField] 
        private ScoreText txtScore;
    
        [SerializeField]
        private ScorePopup scorePopup;
        
        [SerializeField]
        private TextMessage textMessage;
        
        void Start()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }
    
        public void SetScore(int score)
        {
           txtScore.SetScore(score);
        }

        private void OnDestroy()
        {
            Instance = null;
        }

        public void PlayScorePopup(string message)
        {
            var popup = Instantiate(scorePopup, transform);
            popup.Play(message);
        }
        
        public void PlayTextMessage(string message)
        {
            textMessage.SetMessage(message);
            textMessage.PlayFadeAnim();
        }
    }
}
