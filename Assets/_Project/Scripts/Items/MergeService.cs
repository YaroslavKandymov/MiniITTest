using MiniITTest.Enums;
using MiniITTest.Interfaces;
using MiniITTest.StaticData;
using R3;
using UnityEngine;

namespace MiniITTest.Items
{
    public class MergeService
    {
        public Observable<Unit> Merged => _merged;
        
        private readonly ItemsHierarchy _itemsHierarchy;
        
        private readonly Subject<Unit> _merged = new();

        public MergeService(ItemsHierarchy itemsHierarchy)
        {
            _itemsHierarchy = itemsHierarchy;
        }

        public bool TryMerge(ItemView uniteObject, ItemView targetObject)
        {
            if (uniteObject.ItemType != targetObject.ItemType)
            {
                return false;
            }
      
            if (uniteObject.Level.CurrentValue != targetObject.Level.CurrentValue)
            {
                return false;
            }

            var nextItem = _itemsHierarchy.IsNextItemExist(targetObject.ItemType, targetObject.Level.CurrentValue);
         
            if (nextItem == false)
            {
                return false;
            }
            
            Object.Destroy(uniteObject.gameObject);
            
            _merged?.OnNext(Unit.Default);

            targetObject.Upgrade();
            
            return true;
        }
    }
}