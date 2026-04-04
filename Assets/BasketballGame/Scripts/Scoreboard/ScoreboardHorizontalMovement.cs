using DG.Tweening;
using UnityEngine;

namespace BasketballGame.Scoreboard
{
    public class ScoreboardHorizontalMovement : MonoBehaviour
    {
        [Header("Horizontal")]
        [SerializeField] private float horizontalRange = 2f;
        [SerializeField] private Transform root;
        
        private Sequence _moveSequence;
        
        public void PlayHorizontal(Vector3 startPosition, float moveDuration, Ease ease)
        {
            var right = startPosition + Vector3.right * horizontalRange;
            var left = startPosition + Vector3.left * horizontalRange;

            _moveSequence?.Kill();

            root.localPosition = startPosition;

            _moveSequence = DOTween.Sequence()
                .Append(root.DOLocalMove(right, moveDuration).SetEase(ease))
                .Append(root.DOLocalMove(left, moveDuration * 2f).SetEase(ease))
                .Append(root.DOLocalMove(startPosition, moveDuration).SetEase(ease))
                .SetLoops(-1);
        }
        
        public void StopMove()
        {
            _moveSequence?.Kill();
        }
    }
}