using UnityEngine;

namespace Game.Core
{
    public class CursorService : ICursorService
    {
        public void EnableUIMode()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void EnableGameplayMode()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
