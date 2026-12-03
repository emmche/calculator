// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using CalculatorApp.Common;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Calculator.Tests
{
    [TestClass]
    public class ShortcutKeyStateTests
    {
        [TestMethod]
        public void RepeatedKeyDownNeedsOnlyOneKeyUp()
        {
            var state = new ShortcutKeyState();
            state.KeyDown(69);
            state.KeyDown(69);
            state.KeyDown(69);
            Assert.IsTrue(state.HasPressedKeys(key => true));

            state.KeyUp(69);

            Assert.IsFalse(state.HasPressedKeys(key => true));
        }

        [TestMethod]
        public void ReleasedTextInputDoesNotBlockHeldPhysicalKey()
        {
            var state = new ShortcutKeyState();
            state.KeyDown(255);
            state.KeyDown(255);
            state.KeyDown(17);

            Assert.IsTrue(state.HasPressedKeys(key => key == 17));
            state.KeyUp(17);
            Assert.IsFalse(state.HasPressedKeys(key => true));
        }

        [TestMethod]
        public void LostKeyUpIsReconciledBeforeEnabling()
        {
            var state = new ShortcutKeyState();
            state.KeyDown(69);

            Assert.IsFalse(state.HasPressedKeys(key => false));
            Assert.IsFalse(state.HasPressedKeys(key => true));
        }

        [TestMethod]
        public void UnmatchedKeyUpDoesNotReleaseOtherKeysOrViews()
        {
            var firstView = new ShortcutKeyState();
            var secondView = new ShortcutKeyState();
            firstView.KeyDown(17);
            firstView.KeyDown(69);
            secondView.KeyDown(69);

            firstView.KeyUp(255);
            firstView.KeyUp(69);
            Assert.IsTrue(firstView.HasPressedKeys(key => true));
            firstView.KeyUp(17);
            Assert.IsFalse(firstView.HasPressedKeys(key => true));
            Assert.IsTrue(secondView.HasPressedKeys(key => true));
        }
    }
}
