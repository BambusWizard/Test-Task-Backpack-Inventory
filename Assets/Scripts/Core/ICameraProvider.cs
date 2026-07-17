using UnityEngine;

namespace Game.Core
{
    // use instead of Camera.main, which breaks once more than one camera is tagged MainCamera
    public interface ICameraProvider
    {
        Camera Active { get; }

        void Register(Camera camera);

        void Unregister(Camera camera);
    }
}
