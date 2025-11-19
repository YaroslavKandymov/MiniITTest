using MiniITTest.Sound;
using UnityEngine;

namespace MiniITTest.StaticData
{
    [CreateAssetMenu(fileName = "new SoundData", menuName = "StaticData/SoundData")]
    public class SoundData : ScriptableObject
    {
        [SerializeField] private SoundCollection _soundCollection;

        public SoundCollection SoundCollection => _soundCollection;
    }
}