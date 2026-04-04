using BasketballGame.Ball;
using UnityEngine;

namespace BasketballGame.Player
{
    public class PlayerShootBallHandler : MonoBehaviour
    {
        private PlayerService PlayerService => PlayerService.Instance;
        
        [SerializeField] 
        private Transform shootOrigin;
        [SerializeField] 
        private float minForce = 6f;
        [SerializeField] 
        private float maxForce = 14f;
        [SerializeField] 
        private float upwardForceMultiplier = 0.35f;
        [SerializeField] 
        private float maxChargeTime = 1.2f;
        [SerializeField] 
        private float backSpinTorque = 2f;
        [SerializeField]
        private PlayerAimArc aimArc;
        
        private BallShootHandler _ballShootHandler;
        private bool _isAiming;
        private float _currentChargeTime;

        public void SetBallHandler(BallShootHandler ballShootHandler)
        {
            _ballShootHandler = ballShootHandler;
        }
        
        private void Update()
        {
            if (_ballShootHandler == null)
            {
                _isAiming = false;
                aimArc.EnableArc(false);
                return;
            }
            
            if (!_isAiming && Input.GetMouseButtonDown(0))
            {
                BeginAim();
            }

            if (_isAiming && Input.GetMouseButton(0))
            {
                UpdateAim();
            }

            if (_isAiming && Input.GetMouseButtonUp(0))
            {
                ShootBall();
            }
        }

        private void BeginAim()
        {
            _isAiming = true;
            _currentChargeTime = 0f;
            aimArc.EnableArc(true);
        }
        
        private void UpdateAim()
        {
            _currentChargeTime += Time.deltaTime;
            _currentChargeTime = Mathf.Clamp(_currentChargeTime, 0f, maxChargeTime);
            
            aimArc.UpdateArcPreview(shootOrigin.position, GetShotVelocity());
        }
        
        private void ShootBall()
        {
            if (_ballShootHandler == null)
                return;

            aimArc.EnableArc(false);
            var shotVelocity = GetShotVelocity();
            
            _ballShootHandler.Shoot(shotVelocity, backSpinTorque, shootOrigin);
            
            _ballShootHandler = null;
            _isAiming = false;
            
            PlayerService.OnShootBall();
        }

        private Vector3 GetShotVelocity()
        {
            float normalizedCharge = maxChargeTime <= 0f ? 1f : _currentChargeTime / maxChargeTime;
            float shotForce = Mathf.Lerp(minForce, maxForce, normalizedCharge);

            Vector3 forward = shootOrigin.forward * shotForce;
            Vector3 upward = Vector3.up * (shotForce * upwardForceMultiplier);

            return forward + upward;
        }
    }
}