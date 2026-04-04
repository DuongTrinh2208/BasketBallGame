namespace BasketballGame.Score
{
    public class ScoreSession
    {
        public int Score { get; private set; }
        
        public void AddScore(int score)
        {
            Score += score;
        }
        
        public void Reset()
        {
            Score = 0;
        }
    }
}