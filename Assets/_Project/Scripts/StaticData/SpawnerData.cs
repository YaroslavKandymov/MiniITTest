using UnityEngine;

namespace MiniITTest.StaticData
{
    [CreateAssetMenu(fileName = "new SpawnerData", menuName = "StaticData/SpawnerData")]
    public class SpawnerData : ScriptableObject
    {
        [SerializeField] private float _spawnInterval;

        public float SpawnInterval => _spawnInterval;
    }
}