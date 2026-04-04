using BasketballGame.Camera;
using BasketballGame.Scoreboard;
using Cysharp.Threading.Tasks;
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
        [SerializeField]
        private ScoreboardMovement scoreboardMovement;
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

        public async UniTask PlayScoreboardMovement(int thresholdIndex)
        {
            await scoreboardMovement.BackToOriginal();
            switch (thresholdIndex)
            {
                case 1:
                    scoreboardMovement.PlayHorizontalMovement();
                    break;
                case 2:
                    scoreboardMovement.PlayCrossMovement();
                    break;
                case 3:
                    scoreboardMovement.PlayRandomMovement();
                    break;
            }
        }
    }
}