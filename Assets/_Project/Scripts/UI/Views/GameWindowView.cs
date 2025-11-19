using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace MiniITTest.UI.Views
{
    public class GameWindowView : UIScreenView
    {
        [SerializeField] private TextMeshProUGUI _itemsCountText;
        [SerializeField] private float _duration;
        [SerializeField] private float _returnDuration;
        [SerializeField] private float _startScale;
        [SerializeField] private float _middleScale;
        [SerializeField] private float _endScale;

        public void SetCount(string value, CancellationToken token)
        {
            var sequence = DOTween.Sequence();
    
            sequence.Append(_itemsCountText.transform.DOScale(_startScale, _duration));
            sequence.Join(_itemsCountText.DOFade(0, _duration));
    
            sequence.AppendCallback(() => _itemsCountText.text = value);
    
            sequence.Append(_itemsCountText.transform.DOScale(_middleScale, _duration));
            sequence.Join(_itemsCountText.DOFade(1, _duration));
  
            sequence.Append(_itemsCountText.transform.DOScale(_endScale, _returnDuration));

            sequence.WithCancellation(token);
        }
    }
}