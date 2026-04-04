using System;
using DG.Tweening;
using UnityEngine;

namespace BasketballGame.Ball
{
    public class BallTrail : MonoBehaviour
    {
        [SerializeField] 
        private TrailRenderer trailRenderer;
        
        [SerializeField] 
        private float trailDurationAfterShoot = 0.35f;

        private Tween _disableTrailTween;

        private void Start()
        {
            trailRenderer.enabled = false;
        }

        public void PlayTrail()
        {
            _disableTrailTween?.Kill();
            SetTrailEnabled(true, true);
            _disableTrailTween = DOVirtual.DelayedCall(trailDurationAfterShoot, () =>
            {
                SetTrailEnabled(false, false);
            });
        }
        
        private void SetTrailEnabled(bool isEnable, bool clearFirst)
        {
            if (trailRenderer == null)
                return;

            if (clearFirst)
                trailRenderer.Clear();

            trailRenderer.enabled = isEnable;
        }

        private void OnDestroy()
        {
            _disableTrailTween?.Kill();
        }
    }
}