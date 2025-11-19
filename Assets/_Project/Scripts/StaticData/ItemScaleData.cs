using UnityEngine;

namespace MiniITTest.StaticData
{
    [CreateAssetMenu(fileName = "new ItemScaleData", menuName = "StaticData/ItemScaleData")]
    public class ItemScaleData : ScriptableObject
    {
        [SerializeField] private Vector3 _scale;
        [SerializeField] private float _time;
        [SerializeField] private AnimationCurve _ease;

        public Vector3 Scale => _scale;
        public float Time => _time;
        public AnimationCurve Ease => _ease;
    }
}