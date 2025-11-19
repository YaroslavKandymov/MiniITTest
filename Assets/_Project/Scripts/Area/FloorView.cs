using UnityEngine;

namespace MiniITTest.Area
{
    public class FloorView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _renderer;

        public SpriteRenderer Renderer => _renderer;
    }
}