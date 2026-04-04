using TMPro;
using UnityEngine;

namespace BasketballGame.UI
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance;

        [SerializeField] private TextMeshProUGUI txtScore;
    
        void Start()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }
    
        public void SetScore(int score)
        {
            txtScore.text = $"Score: {score}";
        }

        private void OnDestroy()
        {
            Instance = null;
        }
    }
}
