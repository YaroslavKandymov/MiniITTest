using MiniITTest.Extensions;
using UnityEngine;

namespace MiniITTest.UI.Views
{
    public class UIScreenView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _canvasGroup;
        
        public void Open()
        {
            _canvasGroup.Open();
        }

        public void Close()
        {
            _canvasGroup.Close();
        }
    }
}