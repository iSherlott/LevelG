using System.Drawing;
using LevelG.Game.World;

namespace LevelG.Game
{
    public class Player
    {
        // =========================
        // CONSTANTES
        // =========================
        private const float Width = 32f;
        private const float Height = 48f;

        private const float Speed = 4.0f;
        private const float Gravity = 0.8f;   // puxa para baixo (+Y)
        private const float JumpForce = -14.0f; // negativo = sobe

        // =========================
        // ESTADO
        // =========================
        private float x;
        private float y;

        private float velocityY;
        private bool onGround;

        // =========================
        // PROPRIEDADES
        // =========================
        public RectangleF Bounds => new RectangleF(x, y, Width, Height);

        // =========================
        // CONSTRUTOR
        // =========================
        public Player(float startX, float startY)
        {
            x = startX;
            y = startY;

            velocityY = 0;
            onGround = false;
        }

        // =========================
        // UPDATE (FÍSICA + INPUT)
        // =========================
        public void Update(bool left, bool right, bool jump, TileMap world)
        {
            // ---------------------------------
            // MOVIMENTO HORIZONTAL
            // ---------------------------------
            float moveX = 0;

            if (left) moveX -= Speed;
            if (right) moveX += Speed;

            if (moveX != 0)
            {
                x += moveX;

                if (world.Collides(Bounds))
                {
                    x -= moveX; // desfaz
                }
            }

            // ---------------------------------
            // PULO
            // ---------------------------------
            if (jump && onGround)
            {
                velocityY = JumpForce;
                onGround = false;
            }

            // ---------------------------------
            // GRAVIDADE
            // ---------------------------------
            velocityY += Gravity;

            // ---------------------------------
            // MOVIMENTO VERTICAL
            // ---------------------------------
            y += velocityY;

            if (world.Collides(Bounds))
            {
                y -= velocityY;

                // se estava caindo, agora está no chão
                if (velocityY > 0)
                    onGround = true;

                velocityY = 0;
            }
            else
            {
                onGround = false;
            }
        }

        // =========================
        // DRAW
        // =========================
        public void Draw(Graphics g)
        {
            g.FillRectangle(
                Brushes.Black,
                x,
                y,
                Width,
                Height
            );
        }
    }
}
