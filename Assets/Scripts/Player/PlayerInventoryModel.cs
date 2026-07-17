using Game.Items;

namespace Game.Player
{
    public enum HoldingState
    {
        None,
        Holding,
        Dragging
    }

    public class PlayerInventoryModel
    {
        public HoldingState currentState { get; set; }
        public CachedItem itemInHand { get; set; }
    }
}
