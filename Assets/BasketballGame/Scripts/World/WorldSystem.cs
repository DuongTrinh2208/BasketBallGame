using BasketballGame.Camera;
using BasketballGame.Scoreboard;
using UnityEngine;

namespace BasketballGame.World
{
    public class WorldSystem : MonoBehaviour
    {
        public static WorldSystem Instance;
        public Transform root;
        
        [SerializeField]
        private ScoreboardAnimation scoreboardAnimation;
        [SerializeField]
        private CameraShake cameraShake;
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }
        
        private void OnDestroy()
        {
            Instance = null;
        }

        public void PlayScoreAnimation()
        {
            scoreboardAnimation.OnScore();
            cameraShake.Shake();
        }
    }
}