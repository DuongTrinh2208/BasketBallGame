using System;
using System.Collections.Generic;
using BasketballGame.Score.Commands;
using UnityEngine;

namespace BasketballGame.Score
{
    public class ScoreTracker : MonoBehaviour
    {
        [SerializeField]
        private List<int> scoreThresholds = new List<int>();
        
        private int _currentThresholdIndex;

        private void Start()
        {
            _currentThresholdIndex = 0;
        }

        public void TrackScore(int score)
        {
            if (_currentThresholdIndex >= scoreThresholds.Count)
            {
                new TriggerThresholdCommand().Execute(3);
                return;
            }
            
            var threshold = scoreThresholds[_currentThresholdIndex];
            if (score >= threshold)
            {
                new TriggerThresholdCommand().Execute(threshold);
                _currentThresholdIndex++;
            }
        }
    }
}