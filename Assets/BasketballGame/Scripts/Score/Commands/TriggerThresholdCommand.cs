using BasketballGame.UI;
using BasketballGame.World;
using Cysharp.Threading.Tasks;

namespace BasketballGame.Score.Commands
{
    public class TriggerThresholdCommand
    {
        private UIManager UIManager => UIManager.Instance;
        private WorldSystem WorldSystem => WorldSystem.Instance;
        public void Execute(int thresholdIndex)
        {
            var message = GetMessage(thresholdIndex);
            UIManager.PlayTextMessage(message);
            WorldSystem.PlayScoreboardMovement(thresholdIndex).Forget();
        }
        
        private string GetMessage(int thresholdIndex)
        {
            switch (thresholdIndex)
            {
                case 0:
                    return "Nice Shot! Let's kick things up a notch";
                case 1:
                    return "Fantastic! Let's get this ball rolling";
                case 2:
                    return "Amazing! Keep it going!";
                default:
                    return "Keep it up!";
            }
        }
    }
}