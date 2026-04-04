using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace BasketballGame.Scoreboard
{
    public class ScoreboardMovement : MonoBehaviour
    {
        [SerializeField] private Transform root;
        [SerializeField] private float moveDuration = 0.8f;
        [SerializeField] private Ease ease = Ease.InOutSine;

        [SerializeField]
        private ScoreboardHorizontalMovement horizontalMovement;
        [SerializeField]
        private ScoreboardCrossMovement crossMovement;
        [SerializeField]
        private ScoreboardRandomMovement randomMovement;
        
        private Vector3 _startPosition;
        private Tween _moveBackTween;
        private void Awake()
        {
            _startPosition = root.localPosition;
        }

        public void PlayHorizontalMovement()
        {
            horizontalMovement.PlayHorizontal(_startPosition, moveDuration, ease);
        }

        public void PlayCrossMovement()
        {
            crossMovement.PlayCross(_startPosition, moveDuration, ease);
        }
        
        public void PlayRandomMovement()
        {
            randomMovement.PlayRandomMovement(_startPosition, moveDuration, ease);
        }

        public async UniTask BackToOriginal()
        {
            StopAll();

            _moveBackTween?.Kill();

            _moveBackTween = root.DOLocalMove(_startPosition, moveDuration)
                .SetEase(ease);

            await _moveBackTween.AsyncWaitForCompletion();
        }
        
        private void StopAll()
        {
            horizontalMovement.StopMove();
            crossMovement.StopMove();
            randomMovement.StopMove();

            _moveBackTween?.Kill();
        }
        
        private void OnDestroy()
        {
            horizontalMovement.StopMove();
            crossMovement.StopMove();
            randomMovement.StopMove();
        }
    }
}