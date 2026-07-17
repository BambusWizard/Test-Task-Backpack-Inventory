using System.Collections.Generic;

namespace Game.Core
{
    public class ModalUIStack : IModalUIStack
    {
        private readonly List<object> stack = new();

        public void Push(object ui) => stack.Add(ui);

        public void Pop(object ui) => stack.Remove(ui);

        public bool IsTop(object ui) => stack.Count > 0 && ReferenceEquals(stack[^1], ui);
    }
}
