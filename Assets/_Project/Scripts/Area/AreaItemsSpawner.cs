using System;
using Cysharp.Threading.Tasks;
using MiniITTest.Enums;
using MiniITTest.Extensions;
using MiniITTest.Interfaces;
using MiniITTest.Other;
using MiniITTest.StaticData;
using R3;
using UnityEngine;

namespace MiniITTest.Area
{
    public class AreaItemsSpawner : IDisposable
    {
        private readonly GridGenerator _gridGenerator;
        private readonly IObjectFactory _factory;
        private readonly SpawnerData _spawnerData;
        private readonly ItemsHierarchy _itemsHierarchy;
        private readonly Transform _parent;
        private readonly CompositeDisposable _disposables = new();

        public AreaItemsSpawner(
            GridGenerator gridGenerator,
            IObjectFactory factory,
            SpawnerData spawnerData,
            ItemsHierarchy itemsHierarchy,
            Transform itemsParent)
        {
            _gridGenerator = gridGenerator;
            _factory = factory;
            _spawnerData = spawnerData;
            _itemsHierarchy = itemsHierarchy;
            _parent = itemsParent;
        }

        void IDisposable.Dispose()
        {
            _disposables?.Dispose();
        }

        public async UniTask StartWork()
        {
            Observable
                .Timer(
                    TimeSpan.FromSeconds(_spawnerData.SpawnInterval), 
                    TimeSpan.FromSeconds(_spawnerData.SpawnInterval))
                .Subscribe(Spawn)
                .AddTo(_disposables);

            await UniTask.CompletedTask;
        }

        private void Spawn(Unit unit)
        {
            if (_gridGenerator.HaveEmptyPlace == false)
                return;

            var item = _factory.Create(_itemsHierarchy.Template, _parent);
            item.Initialize(_itemsHierarchy.GetRandomItem());
            
            _gridGenerator.TryPutOnGridRandomPosition(item);
        }
    }
}