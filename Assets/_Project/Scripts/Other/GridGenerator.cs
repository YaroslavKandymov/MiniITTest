using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using MiniITTest.Items;
using MiniITTest.StaticData;
using ObservableCollections;
using UnityEngine;

namespace MiniITTest.Other
{
    public class GridGenerator
    {
        private readonly ObservableDictionary<Vector3Int, ItemView> _collisionsMatrix;
        private readonly AreaData _areaData;

        public bool HaveEmptyPlace => HasPlace();
        public IReadOnlyObservableDictionary<Vector3Int, ItemView> CollisionsMatrix => _collisionsMatrix;

        public GridGenerator(AreaData areaData)
        {
            _areaData = areaData;

            _collisionsMatrix = new();
        }

        public async UniTask Initialize()
        {
            for (int i = -_areaData.Size.x / 2; i < _areaData.Size.x / 2 + 1; i++)
            {
                for (int j = -_areaData.Size.y / 2; j < _areaData.Size.y / 2 + 1; j++)
                {
                    _collisionsMatrix.Add(new Vector3Int(i, j, 0), null);
                }
            }

            await UniTask.CompletedTask;
        }

        public void TryPutOnGridRandomPosition(ItemView template)
        {
            if (template == null)
                return;

            if (HasPlace() == false)
                return;

            var gridPosition = GetRandomPositionOnGrid();

            PutOnGrid(gridPosition, template);
        }

        public bool TryPutOnGrid(ItemView item)
        {
            if (item == null)
                return false;

            if (HasPlace() == false)
                return false;

            var gridPosition = WorldToGridPosition(item.transform.position);

            if (_collisionsMatrix.ContainsKey(gridPosition) == false)
                return false;

            RemoveItem(item);

            PutOnGrid(gridPosition, item);

            return true;
        }

        public ItemView GetItem(Vector3 position)
        {
            var gridPosition = WorldToGridPosition(position);

            return _collisionsMatrix
                .ContainsKey(gridPosition) == false
                ? null
                : (from pair in _collisionsMatrix where pair.Key == gridPosition select pair.Value)
                .FirstOrDefault();
        }

        public void RemoveItem(ItemView view)
        {
            foreach (var pair in _collisionsMatrix)
            {
                if (pair.Value == view)
                {
                    _collisionsMatrix[pair.Key] = null;

                    break;
                }
            }
        }

        private void PutOnGrid(Vector3Int gridPosition, ItemView template)
        {
            _collisionsMatrix[gridPosition] = template;

            var position = GridToWorldPosition(gridPosition);
            var transform = template.transform;

            transform.position = position;
        }

        private Vector3Int GetRandomPositionOnGrid()
        {
            var nullValueKeys = _collisionsMatrix
                .Where(pair => pair.Value == null)
                .Select(pair => pair.Key)
                .ToList();

            return nullValueKeys
                .OrderBy(x => Random.value)
                .First();
        }

        private bool HasPlace()
        {
            return _collisionsMatrix.Any(i => i.Value == null);
        }

        private Vector3 GridToWorldPosition(Vector3Int gridPosition)
        {
            return new Vector3(
                gridPosition.x * _areaData.CellSize,
                gridPosition.y * _areaData.CellSize,
                gridPosition.z * _areaData.CellSize);
        }

        private Vector3Int WorldToGridPosition(Vector3 worldPosition)
        {
            return new Vector3Int(
                Mathf.RoundToInt(worldPosition.x / _areaData.CellSize),
                Mathf.RoundToInt(worldPosition.y / _areaData.CellSize),
                Mathf.RoundToInt(worldPosition.z / _areaData.CellSize));
        }
    }
}