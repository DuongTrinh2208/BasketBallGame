using UnityEngine;

namespace BasketballGame.Player
{
    public class PlayerPickupBallAnimation : MonoBehaviour
    {
        [Header("Renderer")]
        [SerializeField] private Renderer targetRenderer;

        [Header("Color")]
        [SerializeField] private string colorProperty = "_BaseColor"; // URP
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color holdingColor = Color.green;

        private MaterialPropertyBlock mpb;

        private void Awake()
        {
            if (targetRenderer == null)
                targetRenderer = GetComponentInChildren<Renderer>();

            mpb = new MaterialPropertyBlock();

            SetColor(normalColor);
        }

        public void SetHolding(bool isHolding)
        {
            SetColor(isHolding ? holdingColor : normalColor);
        }

        private void SetColor(Color color)
        {
            targetRenderer.GetPropertyBlock(mpb);
            mpb.SetColor(colorProperty, color);
            targetRenderer.SetPropertyBlock(mpb);
        }
    }
}