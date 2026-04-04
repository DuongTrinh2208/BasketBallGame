using UnityEngine;

namespace BasketballGame.Collision
{
    public class HoopBottomTrigger : MonoBehaviour
    {
        [SerializeField] private HoopScoreDetector detector;

        private void OnTriggerEnter(Collider other)
        {
            detector.OnHoopBottomTriggerEnter(other.gameObject);
        }

        private void OnTriggerExit(Collider other)
        {
            detector.OnBallExit(other.gameObject);
        }
    }
}