using MiniITTest.StaticData;
using UnityEngine;

namespace MiniITTest.Items
{
    public class InputRayCaster
    {
        private readonly Camera _camera;
        private readonly InputSystemData _inputSystemData;

        public InputRayCaster(Camera camera, InputSystemData inputSystemData)
        {
            _camera = camera;
            _inputSystemData = inputSystemData;
        }

        public bool CastRay(ref RaycastHit2D hit)
        {
            var worldPosition = _camera.ScreenToWorldPoint(Input.mousePosition);

            hit = Physics2D.Raycast(worldPosition, Vector2.zero, _inputSystemData.RaycastDistance, _inputSystemData.LayerMask);
            
            if (hit.collider)
            {
                return true;
            }
            
            return false;
        }
    }
}