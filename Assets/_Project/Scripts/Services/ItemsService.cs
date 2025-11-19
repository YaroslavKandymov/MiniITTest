using System;
using Cysharp.Threading.Tasks;
using MiniITTest.Interfaces;
using MiniITTest.Items;
using MiniITTest.Other;
using R3;
using UnityEngine;

namespace MiniITTest.Services
{
    public class ItemsService : IDisposable
    {
        private readonly ItemsMover _itemsMover;
        private readonly GridGenerator _gridGenerator;
        private readonly MergeService _mergeService;
        private readonly CompositeDisposable _disposables = new();

        public ItemsService(ItemsMover itemsMover, GridGenerator gridGenerator, MergeService mergeService)
        {
            _itemsMover = itemsMover;
            _gridGenerator = gridGenerator;
            _mergeService = mergeService;
        }

        public async UniTask Initialize()
        {
            _itemsMover.Released
                .Subscribe(OnReleased)
                .AddTo(_disposables);

            await UniTask.CompletedTask;
        }

        void IDisposable.Dispose()
        {
            _disposables?.Dispose();
        }

        private void OnReleased(IDragable dragable)
        {
            if (dragable is not ItemView view)
                return;

            var item = _gridGenerator.GetItem(dragable.Transform.position);

            Debug.Log(item);
            if (item == null)
            {
                HandleEmptyGridPosition(view);
            }
            else
            {
                HandleBusyGridPosition(view, item);
            }
        }

        private void HandleEmptyGridPosition(ItemView view)
        {
            if (_gridGenerator.TryPutOnGrid(view) == false)
            {
                _itemsMover.ReturnItem(view);
            }
        }

        private void HandleBusyGridPosition(ItemView view, ItemView item)
        {
            var success = _mergeService.TryMerge(view, item);

            if (success == false)
            {
                _itemsMover.ReturnItem(view);
            }
            else
            {
                _gridGenerator.RemoveItem(view);
            }
        }
    }
}