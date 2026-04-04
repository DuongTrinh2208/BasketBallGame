using System;
using UnityEngine;

namespace BasketballGame.UI
{
    public class HelpScreen : MonoBehaviour
    {
        [SerializeField]
        private GameObject helpPanel;
        
        private bool _isShowing;

        private void Start()
        {
            _isShowing = false;
            helpPanel.SetActive(false);
        }

        public void OnHelpClick()
        {
            _isShowing = !_isShowing;
            helpPanel.SetActive(_isShowing);
        }
    }
}