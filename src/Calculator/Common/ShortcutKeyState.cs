// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using System.Collections.Generic;

namespace CalculatorApp.Common
{
    internal sealed class ShortcutKeyState
    {
        private readonly HashSet<int> m_pressedKeys = new HashSet<int>();

        internal bool EnablePending { get; set; }

        internal bool HonorWhenEnabled { get; set; } = true;

        internal void KeyDown(int key)
        {
            m_pressedKeys.Add(key);
        }

        internal void KeyUp(int key)
        {
            m_pressedKeys.Remove(key);
        }

        internal bool HasPressedKeys(Func<int, bool> isKeyDown)
        {
            // Text input and focus changes do not always deliver paired key events.
            m_pressedKeys.RemoveWhere(key => !isKeyDown(key));
            return m_pressedKeys.Count != 0;
        }
    }
}
