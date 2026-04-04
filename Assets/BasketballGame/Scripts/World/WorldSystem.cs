using UnityEngine;

namespace BasketballGame.World
{
    public class WorldSystem : MonoBehaviour
    {
        public static WorldSystem Instance;
        public Transform root;
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }
        
        private void OnDestroy()
        {
            Instance = null;
        }
    }
}