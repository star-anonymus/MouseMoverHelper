using System;
using System.Runtime.InteropServices;
using System.Threading;

class Program
{
    [DllImport("user32.dll")]
    private static extern bool SetCursorPos(int X, int Y);

    [DllImport("user32.dll")]
    private static extern bool GetCursorPos(out POINT lpPoint);

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT { public int X; public int Y; }

    [STAThread]
    static void Main(string[] args)
    {
        bool toggle = true;
        while (true)
        {
            if (GetCursorPos(out POINT point))
            {
                int newX = toggle ? point.X + 5 : point.X - 5; 
                int newY = toggle ? point.Y + 5 : point.Y - 5; 
                SetCursorPos(newX, newY);
                toggle = !toggle;
            }
            Thread.Sleep(15000); 
        }
    }
}