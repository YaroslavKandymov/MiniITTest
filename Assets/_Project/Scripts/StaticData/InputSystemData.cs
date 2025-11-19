using UnityEngine;

namespace MiniITTest.StaticData
{
    [CreateAssetMenu(fileName = "new InputSystemData", menuName = "StaticData/InputSystemData", order = 0)]
    public class InputSystemData : ScriptableObject
    {
        [SerializeField] private float _raycastDistance;
        [SerializeField] private LayerMask _layerMask;

        public float RaycastDistance => _raycastDistance;
        public LayerMask LayerMask => _layerMask;
    }
}