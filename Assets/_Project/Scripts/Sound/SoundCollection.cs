using UnityEngine;

namespace MiniITTest.Sound
{
    public class SoundCollection : MonoBehaviour
    {
        [SerializeField] private AudioSource _clickSound;
        [SerializeField] private AudioSource _mergeSound;

        public AudioSource ClickSound => _clickSound;
        public AudioSource MergeSound => _mergeSound;
    }
}