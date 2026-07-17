using UnityEngine;

namespace Game.Contracts
{
    // implement on anything "Interactable" that wants a hover prompt (e.g. "[E] Pick up")
    public interface IHoverPromptProvider
    {
        // itemInHand is GameObject, not ItemData - this assembly can't see Game.Items
        string GetHoverPrompt(GameObject itemInHand);
    }
}
