using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using MiniITTest.StaticData;
using UnityEngine;

namespace MiniITTest.Items
{
    public class ItemScaleAnimationPlayer : MonoBehaviour
    {
        [SerializeField] private ItemScaleData _itemScaleData;
        
        private CancellationTokenSource _cancellationTokenSource;

        public async UniTaskVoid Play()
        {
            _cancellationTokenSource = new CancellationTokenSource();
            
            await transform
                .DOScale(_itemScaleData.Scale, _itemScaleData.Time)
                .SetEase(_itemScaleData.Ease)
                .WithCancellation(_cancellationTokenSource.Token);
            
            await transform
                .DOScale(Vector3.one, _itemScaleData.Time)
                .SetEase(_itemScaleData.Ease)
                .WithCancellation(_cancellationTokenSource.Token);
        }
    }
}