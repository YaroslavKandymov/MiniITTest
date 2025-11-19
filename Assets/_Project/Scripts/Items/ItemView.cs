using MiniITTest.Enums;
using MiniITTest.Interfaces;
using MiniITTest.StaticData;
using R3;
using UnityEngine;

namespace MiniITTest.Items
{
    public class ItemView : MonoBehaviour, IDragable
    {
        [SerializeField] private SpriteRenderer _spriteRenderer;
        [SerializeField] private ItemScaleAnimationPlayer _scaleAnimationPlayer;
        [SerializeField] private int _layersCount;

        private readonly ReactiveProperty<int> _level = new();

        private ItemData _data;

        public Transform Transform => transform;

        public ReadOnlyReactiveProperty<int> Level => _level;

        public ItemType ItemType { get; private set; }

        public void Initialize(ItemData data)
        {
            _data = data;

            ItemType = _data.Type;
            _level.Value = 0;
            _spriteRenderer.sprite = _data.GetSprite(_level.Value);
        }

        public void StartDrag()
        {
            _spriteRenderer.sortingOrder += _layersCount;
        }

        public void EndDrag()
        {
            _spriteRenderer.sortingOrder -= _layersCount;
        }

        public void Upgrade()
        {
            _level.Value++;
            _spriteRenderer.sprite = _data.GetSprite(_level.Value);
            
            _scaleAnimationPlayer.Play().Forget();
        }
    }
}