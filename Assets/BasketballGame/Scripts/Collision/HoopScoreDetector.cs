using BasketballGame.Score.Commands;
using UnityEngine;

namespace BasketballGame.Collision
{
    public class HoopScoreDetector : MonoBehaviour
    {
        private bool _enteredFromTop;
        
        public void OnHoopTopTriggerEnter(GameObject other)
        {
            if(other.CompareTag("Ball"))
                _enteredFromTop = true;
        }
        
        public void OnHoopBottomTriggerEnter(GameObject other)
        {
            if (other.CompareTag("Ball") && _enteredFromTop)
            {
                new AddScoreCommand().Execute(1);
                _enteredFromTop = false;
            }
        }

        public void OnBallExit(GameObject other)
        {
            if (other.CompareTag("Ball"))
                _enteredFromTop = false;
        }
    }
}