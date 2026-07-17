using Game.Core;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.EditMode
{
    public class CameraProviderTests
    {
        [Test]
        public void Register_SetsActiveCamera()
        {
            var provider = new CameraProvider();
            var go = new GameObject("Cam");
            var camera = go.AddComponent<Camera>();

            provider.Register(camera);

            Assert.AreEqual(camera, provider.Active);

            Object.DestroyImmediate(go);
        }

        [Test]
        public void Unregister_OnlyClearsActive_WhenSameCamera()
        {
            var provider = new CameraProvider();
            var goA = new GameObject("CamA");
            var camA = goA.AddComponent<Camera>();
            var goB = new GameObject("CamB");
            var camB = goB.AddComponent<Camera>();

            provider.Register(camA);
            provider.Unregister(camB);
            Assert.AreEqual(camA, provider.Active);

            provider.Unregister(camA);
            Assert.IsNull(provider.Active);

            Object.DestroyImmediate(goA);
            Object.DestroyImmediate(goB);
        }
    }
}
