using System.Collections.Generic;
using System.Linq;
using MiniITTest.Enums;
using MiniITTest.Items;
using UnityEngine;

namespace MiniITTest.StaticData
{
    [CreateAssetMenu(fileName = "new ItemsHierarchy", menuName = "StaticData/ItemsHierarchy")]
    public class ItemsHierarchy : ScriptableObject
    {
        [SerializeField] private ItemView _template;
        [SerializeField] private List<ItemData> _collections;

        public ItemView Template => _template;

        public bool IsNextItemExist(ItemType type, int level)
        {
            foreach (var collection in _collections)
            {
                if (collection.Type == type)
                {
                    return collection.GetSprite(level + 1) != null;
                }
            }

            return false;
        }

        public ItemData GetRandomItem()
        {
            if (_collections == null || _collections.Count == 0)
                return null;

            var randomCollection = _collections[Random.Range(0, _collections.Count)];

            return randomCollection;
        }
    }
}