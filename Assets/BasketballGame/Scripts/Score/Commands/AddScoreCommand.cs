using BasketballGame.UI;
using BasketballGame.World;

namespace BasketballGame.Score.Commands
{
    public class AddScoreCommand
    {
        private ScoreSystem ScoreSystem = ScoreSystem.Instance;
        private UIManager UIManager = UIManager.Instance;
        private WorldSystem WorldSystem = WorldSystem.Instance;
        public void Execute(int score)
        {
            ScoreSystem.AddScore(score);
            UIManager.SetScore(ScoreSystem.GetScore());
            UIManager.PlayScorePopup($"+{score}");
            WorldSystem.PlayScoreAnimation();
        }
    }
}