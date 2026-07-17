namespace Game.Core
{
    // LIFO stack of open modal panels - only the top one should react to Escape
    public interface IModalUIStack
    {
        void Push(object ui);

        void Pop(object ui);

        bool IsTop(object ui);
    }
}
