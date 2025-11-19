using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using MiniITTest.Interfaces;
using MiniITTest.Other;
using MiniITTest.StaticData;
using R3;
using UnityEngine;

namespace MiniITTest.Items
{
    public class ItemsMover : IDisposable
    {
        public Observable<IDragable> Released => _released;

        private readonly ItemMoverData _itemMoverData;
        private readonly InputRayCaster _inputRayCaster;
        private readonly Camera _camera;
        private readonly UserInput _userInput;

        private readonly CompositeDisposable _disposables = new();
        private readonly Subject<IDragable> _released = new();
        
        private IDragable _currentItem;

        private Vector3 _startPosition;
        private RaycastHit2D _hit;

        public ItemsMover(
            ItemMoverData itemMoverData,
            InputRayCaster inputRayCaster,
            Camera camera,
            UserInput userInput)
        {
            _itemMoverData = itemMoverData;
            _inputRayCaster = inputRayCaster;
            _camera = camera;
            _userInput = userInput;
        }

        public async UniTask Initialize()
        {
            _userInput.MouseDownClicked
                .Subscribe(OnMouseDownClicked)
                .AddTo(_disposables);

            _userInput.MouseUpClicked
                .Subscribe(OnMouseUpClicked)
                .AddTo(_disposables);

            Observable
                .EveryUpdate()
                .Subscribe(_ => DragTarget())
                .AddTo(_disposables);

            await UniTask.CompletedTask;
        }

        void IDisposable.Dispose()
        {
            _disposables?.Dispose();
        }

        public void ReturnItem(IDragable dragable)
        {
            dragable.Transform
                .DOLocalMove(_startPosition, _itemMoverData.MoveTime)
                .SetEase(_itemMoverData.Ease);
        }

        private void OnMouseDownClicked(Unit unit)
        {
            var cast = _inputRayCaster.CastRay(ref _hit);

            if (cast == false)
                return;

            if (_hit.collider.TryGetComponent(out IDragable item))
            {
                _currentItem = item;
                _startPosition = _currentItem.Transform.position;
                
                _currentItem.StartDrag();
            }
        }

        private void OnMouseUpClicked(Unit unit)
        {
            _released?.OnNext(_currentItem);

            _currentItem.EndDrag();
            _currentItem = null;
        }

        private void DragTarget()
        {
            if (_currentItem != null)
            {
                var targetPosition = _camera.ScreenToWorldPoint(Input.mousePosition) + _itemMoverData.MoveOffset;
                _currentItem.Transform.position = targetPosition;
            }
        }
    }
}