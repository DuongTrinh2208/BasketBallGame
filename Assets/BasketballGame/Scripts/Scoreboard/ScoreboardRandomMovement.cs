using DG.Tweening;
using UnityEngine;

namespace BasketballGame.Scoreboard
{
    public class ScoreboardRandomMovement : MonoBehaviour
    {
        [Header("Random")]
        [SerializeField] private Transform root;
        [SerializeField] private Vector2 randomRangeX = new Vector2(-2f, 2f);
        [SerializeField] private Vector2 randomRangeY = new Vector2(-1.5f, 1.5f);
        [SerializeField] private Vector2 randomRangeZ = new Vector2(0f, 0f);
        [SerializeField] private float randomPauseDuration = 0.15f;
        
        private Sequence _moveSequence;
        
        public void PlayRandomMovement(Vector3 startPosition, float moveDuration, Ease ease)
        {
            _moveSequence = DOTween.Sequence().SetLoops(-1);

            for (int i = 0; i < 20; i++) // number of steps in loop cycle
            {
                Vector3 target = startPosition + new Vector3(
                    Random.Range(randomRangeX.x, randomRangeX.y),
                    Random.Range(randomRangeY.x, randomRangeY.y),
                    Random.Range(randomRangeZ.x, randomRangeZ.y)
                );

                _moveSequence.Append(root.DOLocalMove(target, moveDuration).SetEase(ease));
                _moveSequence.AppendInterval(randomPauseDuration);
            }
        }
        
        public void StopMove()
        {
            _moveSequence?.Kill();
        }
    }
}