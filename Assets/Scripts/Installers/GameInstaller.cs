using Game.Contracts.Signals;
using Game.Core;
using Zenject;

namespace Game.Installers
{
    // scene composition root: signals + core service bindings
    public class GameInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            SignalBusInstaller.Install(Container);

            Container.DeclareSignal<ItemDragSignal>();
            Container.DeclareSignal<ItemButtonUpSignal>();
            Container.DeclareSignal<ItemAddToHandsSignal>();
            Container.DeclareSignal<ItemRemoveFromHandsSignal>();

            Container.BindInterfacesTo<CameraProvider>().AsSingle();
            Container.BindInterfacesTo<CursorService>().AsSingle();
            Container.BindInterfacesTo<ModalUIStack>().AsSingle();
        }
    }
}
