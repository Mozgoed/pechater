using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace pechater
{
    internal sealed class LayoutShortcut
    {
        public static readonly LayoutShortcut WinSpace = new LayoutShortcut("Win+Space", Keys.LWin, Keys.Space);
        public static readonly LayoutShortcut CtrlShift = new LayoutShortcut("Ctrl+Shift", Keys.LControlKey, Keys.LShiftKey);
        public static readonly LayoutShortcut AltShift = new LayoutShortcut("Alt+Shift", Keys.LMenu, Keys.LShiftKey);

        private readonly string name;
        public readonly Keys Modifier;
        public readonly Keys SecondKey;

        private LayoutShortcut(string name, Keys modifier, Keys secondKey)
        {
            this.name = name;
            Modifier = modifier;
            SecondKey = secondKey;
        }

        public override string ToString()
        {
            return name;
        }
    }

    internal sealed class LayoutKeyboard
    {
        private const int HOLD_MS = 180;
        private const int SETTLE_MS = 350;
        private const int SHIFT_DELAY_MS = 25;
        private const uint EXTENDED = 1;
        private const uint KEY_UP = 2;
        private const uint UNICODE = 4;
        private readonly LayoutShortcut shortcut;
        private IntPtr layout;
        private bool russian;

        public LayoutKeyboard(LayoutShortcut shortcut)
        {
            this.shortcut = shortcut;
            layout = ForegroundLayout();
            russian = IsRussian(layout);
        }

        private static IntPtr ForegroundLayout()
        {
            return GetKeyboardLayout(GetWindowThreadProcessId(GetForegroundWindow(), IntPtr.Zero));
        }

        private static bool IsRussian(IntPtr handle)
        {
            return (handle.ToInt64() & 0xffff) == 0x0419;
        }

        public void SelectLayout(char character)
        {
            if (character == ' ' || char.IsDigit(character))
                return;

            bool needsRussian = character >= '\u0400' && character <= '\u052f'
                || character >= '\u1c80' && character <= '\u1c8f'
                || character >= '\u2de0' && character <= '\u2dff'
                || character >= '\ua640' && character <= '\ua69f';
            if (needsRussian == russian)
                return;

            uint modifierFlags = shortcut.Modifier == Keys.LWin ? EXTENDED : 0;
            Send(Key(shortcut.Modifier, modifierFlags), Key(shortcut.SecondKey, 0));
            try
            {
                Thread.Sleep(HOLD_MS);
            }
            finally
            {
                Send(Key(shortcut.SecondKey, KEY_UP), Key(shortcut.Modifier, modifierFlags | KEY_UP));
            }
            Thread.Sleep(SETTLE_MS);
            russian = needsRussian;
            layout = ForegroundLayout();

            // A VDI client can forward the shortcut without changing its local layout.
            if (IsRussian(layout) != russian)
            {
                foreach (InputLanguage language in InputLanguage.InstalledInputLanguages)
                {
                    if (IsRussian(language.Handle) == russian)
                    {
                        layout = language.Handle;
                        break;
                    }
                }
            }
        }

        public void TypeCharacter(char character)
        {
            int code = character == '\n' ? (int)Keys.Return : VkKeyScanEx(character, layout);
            // Send punctuation literally so a missed Shift cannot turn ')' into '0'.
            if (code < 0 || code > 0x1ff || char.IsPunctuation(character) || char.IsSymbol(character))
            {
                Send(new Input(0, character, UNICODE), new Input(0, character, UNICODE | KEY_UP));
                // Keep successive Unicode packets separate even at maximum speed.
                Thread.Sleep(50);
                return;
            }

            Keys key = (Keys)(code & 0xff);
            bool shift = (code & 0x100) != 0;
            if (char.IsLetter(character) && Control.IsKeyLocked(Keys.CapsLock))
                shift = !shift;
            if (!shift)
            {
                Send(Key(key, 0), Key(key, KEY_UP));
                return;
            }

            Send(Key(Keys.LShiftKey, 0));
            try
            {
                Thread.Sleep(SHIFT_DELAY_MS);
                Send(Key(key, 0), Key(key, KEY_UP));
                Thread.Sleep(SHIFT_DELAY_MS);
            }
            finally
            {
                Send(Key(Keys.LShiftKey, KEY_UP));
            }
        }

        private static Input Key(Keys key, uint flags)
        {
            return new Input((ushort)key, (ushort)MapVirtualKey((uint)key, 0), flags);
        }

        private static void Send(params Input[] inputs)
        {
            if (SendInput((uint)inputs.Length, inputs, Marshal.SizeOf(typeof(Input))) != inputs.Length)
                throw new InvalidOperationException("Windows не удалось отправить нажатия клавиш.");
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct Input
        {
            public uint type;
            public InputData data;

            public Input(ushort key, ushort scan, uint flags)
            {
                type = 1; // INPUT_KEYBOARD
                data = new InputData { key = key, scan = scan, flags = flags };
            }
        }

        // The native INPUT union must also fit MOUSEINPUT on both x86 and x64.
        [StructLayout(LayoutKind.Explicit)]
        private struct InputData
        {
            [FieldOffset(0)] public ushort key;
            [FieldOffset(2)] public ushort scan;
            [FieldOffset(4)] public uint flags;
            [FieldOffset(0)] public MouseInput mouse;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MouseInput
        {
            public int x, y;
            public uint data, flags, time;
            public IntPtr extraInfo;
        }

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr window, IntPtr processId);

        [DllImport("user32.dll")]
        private static extern IntPtr GetKeyboardLayout(uint threadId);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern short VkKeyScanEx(char character, IntPtr layout);

        [DllImport("user32.dll")]
        private static extern uint MapVirtualKey(uint code, uint mapType);

        [DllImport("user32.dll")]
        private static extern uint SendInput(uint count, Input[] inputs, int size);
    }
}
