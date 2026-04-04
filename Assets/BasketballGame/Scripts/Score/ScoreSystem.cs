using System;
using UnityEngine;

namespace BasketballGame.Score
{
    public class ScoreSystem : MonoBehaviour
    {
        public static ScoreSystem Instance;
        
        private ScoreSession _session;

        [SerializeField]
        private ScoreTracker scoreTracker;
        private void Start()
        {
            Init();
        }

        private void Init()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            
            _session = new ScoreSession();
            _session.Reset();
        }

        public void AddScore(int score)
        {
            _session.AddScore(score);
            scoreTracker.TrackScore(GetScore());
        }

        public int GetScore()
        {
            return _session.Score;
        }
        
        private void OnDestroy()
        {
            Instance = null;
        }
    }
}