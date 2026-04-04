using UnityEngine;

namespace BasketballGame.Collision
{
    public class HoopTopTrigger : MonoBehaviour
    {
        [SerializeField] 
        private HoopScoreDetector detector;

        private void OnTriggerEnter(Collider other)
        {
            detector.OnHoopTopTriggerEnter(other.gameObject);
        }
    }
}