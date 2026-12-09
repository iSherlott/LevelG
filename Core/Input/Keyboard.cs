using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace LevelG.Core.Input
{
    public static class Keyboard
    {
        [DllImport("user32.dll")]
        static extern short GetAsyncKeyState(Keys key);

        public static bool IsDown(Keys key)
        {
            return (GetAsyncKeyState(key) & 0x8000) != 0;
        }
    }
}
