using BasketballGame.UI;

namespace BasketballGame.Score.Commands
{
    public class AddScoreCommand
    {
        private ScoreSystem ScoreSystem = ScoreSystem.Instance;
        private UIManager UIManager = UIManager.Instance;
        
        public void Execute(int score)
        {
            ScoreSystem.AddScore(score);
            UIManager.SetScore(ScoreSystem.GetScore());
        }
    }
}