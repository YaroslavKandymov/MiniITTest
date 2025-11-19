using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;

namespace MiniITTest.StaticData
{
    [CreateAssetMenu(fileName = "new ItemTakerData", menuName = "StaticData/ItemTakerData", order = 4)]
    public class ItemMoverData : ScriptableObject
    {
        [SerializeField] private float _moveTime;
        [SerializeField] private float _height;
        [SerializeField] private Vector3 _moveOffset;
        [SerializeField] private Ease _ease;
        
        public Vector3 MoveOffset => _moveOffset;
        public float MoveTime => _moveTime;
        public Ease Ease => _ease;
    }
}