using UnityEngine;

namespace Demo
{
    public abstract class BaseMenu : MonoBehaviour
    {
        [SerializeField] private CanvasGroup body;
        
        public void Show()
        {
            body.alpha = 1f;
            body.blocksRaycasts = true;
            OnShow();
        }

        public void Hide()
        {
            body.alpha = 0f;
            body.blocksRaycasts = false;
            OnHide();
        }

        protected virtual void OnShow()
        {
            
        }

        protected virtual void OnHide()
        {
            
        }
    }
}