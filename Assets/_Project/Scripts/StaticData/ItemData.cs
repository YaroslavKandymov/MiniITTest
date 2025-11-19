using System;
using MiniITTest.Enums;
using UnityEngine;

namespace MiniITTest.StaticData
{
    [Serializable]
    public class ItemData
    {
        [SerializeField] private ItemType _type;
        [SerializeField] private Sprite[] _sprites;

        public ItemType Type => _type;

        public Sprite GetSprite(int index)
        {
            if (_sprites == null)
                return null;
    
            if (index < 0)
                return null;
    
            if (index >= _sprites.Length)
                return null;
    
            return _sprites[index];
        }
    }
}