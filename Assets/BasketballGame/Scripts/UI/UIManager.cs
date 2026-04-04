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
    }
}
