using DG.Tweening;
using UnityEngine;

namespace BasketballGame.Scoreboard
{
    public class ScoreboardCrossMovement : MonoBehaviour
    {
        [SerializeField] private Transform root;
        [SerializeField] private float crossHorizontalRange = 2f;
        [SerializeField] private float crossVerticalRange = 1.5f;
        
        private Sequence _moveSequence;
        
        public void PlayCross(Vector3 startPosition, float moveDuration, Ease ease)
        {
            Vector3 left = startPosition + Vector3.left * crossHorizontalRange;
            Vector3 right = startPosition + Vector3.right * crossHorizontalRange;
            Vector3 up = startPosition + Vector3.up * crossVerticalRange;
            Vector3 down = startPosition + Vector3.down * crossVerticalRange;

            _moveSequence = DOTween.Sequence().SetLoops(-1);

            root.localPosition = startPosition;

            _moveSequence.Append(root.DOLocalMove(left, moveDuration).SetEase(ease));
            _moveSequence.Append(root.DOLocalMove(startPosition, moveDuration).SetEase(ease));

            _moveSequence.Append(root.DOLocalMove(right, moveDuration).SetEase(ease));
            _moveSequence.Append(root.DOLocalMove(startPosition, moveDuration).SetEase(ease));

            _moveSequence.Append(root.DOLocalMove(up, moveDuration).SetEase(ease));
            _moveSequence.Append(root.DOLocalMove(startPosition, moveDuration).SetEase(ease));

            _moveSequence.Append(root.DOLocalMove(down, moveDuration).SetEase(ease));
            _moveSequence.Append(root.DOLocalMove(startPosition, moveDuration).SetEase(ease));
        }
        
        public void StopMove()
        {
            _moveSequence?.Kill();
        }
    }
}