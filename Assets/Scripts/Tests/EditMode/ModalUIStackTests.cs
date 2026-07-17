using Game.Core;
using NUnit.Framework;

namespace Game.Tests.EditMode
{
    public class ModalUIStackTests
    {
        [Test]
        public void IsTop_TrueOnlyForMostRecentlyPushed()
        {
            var stack = new ModalUIStack();
            var panelA = new object();
            var panelB = new object();

            stack.Push(panelA);
            Assert.IsTrue(stack.IsTop(panelA));

            stack.Push(panelB);
            Assert.IsFalse(stack.IsTop(panelA));
            Assert.IsTrue(stack.IsTop(panelB));

            stack.Pop(panelB);
            Assert.IsTrue(stack.IsTop(panelA));
        }

        [Test]
        public void IsTop_FalseWhenStackEmpty()
        {
            var stack = new ModalUIStack();

            Assert.IsFalse(stack.IsTop(new object()));
        }
    }
}
