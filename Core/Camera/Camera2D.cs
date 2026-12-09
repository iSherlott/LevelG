using System.Drawing;
using System.Drawing.Drawing2D;

namespace LevelG.Core.Camera
{
    public class Camera2D
    {
        public PointF Position { get; private set; }
        private float zoom = 0.6f;
        public float Zoom
        {
            get => zoom;
            set => zoom = value <= 0 ? 0.0001f : value;
        }

        public Size ViewportSize { get; }

        public Camera2D(Size viewport)
        {
            ViewportSize = viewport;
        }

        public void Follow(RectangleF target)
        {
            Position = new PointF(
                target.X + target.Width / 2,
                target.Y + target.Height / 2
            );
        }

        public void Apply(Graphics g)
        {
            var m = new Matrix();

            m.Translate(ViewportSize.Width / 2f, ViewportSize.Height / 2f);
            m.Scale(Zoom, Zoom);
            m.Translate(-Position.X, -Position.Y);

            g.Transform = m;
        }

        public PointF GetParallaxOffset(float factor)
        {
            return new PointF(
                -Position.X * factor,
                -Position.Y * factor
            );
        }
    }
}
