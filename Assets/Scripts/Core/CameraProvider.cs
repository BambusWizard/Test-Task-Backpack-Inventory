using UnityEngine;

namespace Game.Core
{
    public class CameraProvider : ICameraProvider
    {
        public Camera Active { get; private set; }

        public void Register(Camera camera) => Active = camera;

        public void Unregister(Camera camera)
        {
            if (Active == camera)
                Active = null;
        }
    }
}
