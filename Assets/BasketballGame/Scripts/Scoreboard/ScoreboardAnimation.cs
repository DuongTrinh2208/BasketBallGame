using System;
using DG.Tweening;
using UnityEngine;

namespace BasketballGame.Scoreboard
{
    public class ScoreboardAnimation : MonoBehaviour
    {
        [SerializeField] private Renderer backboardRenderer;
        [SerializeField] private string colorProperty = "_BaseColor";
        [SerializeField] private Color normalColor = Color.white;
        [SerializeField] private Color flashColor = Color.green;
        [SerializeField] private float flashInDuration = 0.08f;
        [SerializeField] private float flashOutDuration = 0.2f;
        
        private Material _backboardMaterial;
        private Sequence _backboardFlashSequence;

        private void Start()
        {
            _backboardMaterial = backboardRenderer.material;
        }

        public void OnScore()
        {
            if (_backboardMaterial == null || !_backboardMaterial.HasProperty(colorProperty))
                return;

            _backboardFlashSequence?.Kill();

            _backboardMaterial.SetColor(colorProperty, normalColor);

            _backboardFlashSequence = DOTween.Sequence();
            _backboardFlashSequence.Append(
                DOTween.To(
                    () => _backboardMaterial.GetColor(colorProperty),
                    c => _backboardMaterial.SetColor(colorProperty, c),
                    flashColor,
                    flashInDuration
                )
            );
            _backboardFlashSequence.Append(
                DOTween.To(
                    () => _backboardMaterial.GetColor(colorProperty),
                    c => _backboardMaterial.SetColor(colorProperty, c),
                    normalColor,
                    flashOutDuration
                )
            );
        }
    }
}