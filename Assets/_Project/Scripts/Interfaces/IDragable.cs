using UnityEngine;

namespace MiniITTest.Interfaces
{
    public interface IDragable
    {
        public Transform Transform { get; }
        public void StartDrag();
        public void EndDrag();
    }
}