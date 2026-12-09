using System.Diagnostics;

namespace LevelG.Core.Diagnostics
{
    public class FPSCounter
    {
        private int frames;
        private int fps;
        private readonly Stopwatch watch = Stopwatch.StartNew();

        public int FPS => fps;

        public void Frame()
        {
            frames++;

            if (watch.ElapsedMilliseconds >= 1000)
            {
                fps = frames;
                frames = 0;
                watch.Restart();
            }
        }
    }
}
