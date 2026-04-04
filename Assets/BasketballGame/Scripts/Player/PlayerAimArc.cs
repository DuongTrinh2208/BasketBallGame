using System;
using UnityEngine;

namespace BasketballGame.Player
{
    public class PlayerAimArc : MonoBehaviour
    {
        [SerializeField] private LineRenderer arcLine;
        [SerializeField] private int arcPoints = 30;
        [SerializeField] private float arcTimeStep = 0.05f;

        private void Start()
        {
            arcLine.enabled = false;
        }

        public void EnableArc(bool enable)
        {
            arcLine.enabled = enable;
        }
        
        public void UpdateArcPreview(Vector3 startPosition, Vector3 velocity)
        {
            if (arcLine == null)
                return;
            
            arcLine.positionCount = arcPoints;

            for (int i = 0; i < arcPoints; i++)
            {
                float t = i * arcTimeStep;
                Vector3 point = startPosition + velocity * t + Physics.gravity * (0.5f * t * t);
                arcLine.SetPosition(i, point);
            }
        }
    }
}