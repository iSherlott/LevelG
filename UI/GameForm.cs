using LevelG.Game;
using LevelG.Game.World;
using LevelG.Core.Camera;
using LevelG.Core.Input;
using LevelG.Core.Diagnostics;
using Timer = System.Windows.Forms.Timer;

namespace LevelG.UI
{
    public class GameForm : Form
    {
        private Player player;
        private TileMap world;
        private Camera2D camera;
        private MiniMap miniMap;
        private ChunkStreamingService streaming;

        private readonly FPSCounter fps = new();
        private readonly Timer gameTimer = new();

        private const int WorldHeight = 120;
        private const int Seed = 42;

        public GameForm()
        {
            Text = "LevelG";
            ClientSize = new Size(1280, 720);
            DoubleBuffered = true;

            // =========================
            // WORLD (procedural por chunk)
            // =========================
            world = new TileMap(WorldHeight, Seed);

            // =========================
            // PLAYER SPAWN
            // =========================
            int spawnX = 5000 * TileMap.TileSize;
            int spawnY = -3 * TileMap.TileSize;

            player = new Player(spawnX, spawnY);

            // =========================
            // CAMERA
            // =========================
            camera = new Camera2D(ClientSize)
            {
                Zoom = 0.6f
            };

            // =========================
            // STREAMING + MINIMAP
            // =========================
            streaming = new ChunkStreamingService(world.ChunkManager);
            miniMap = new MiniMap(world.ChunkManager, player);

            // =========================
            // GAME LOOP (UI THREAD)
            // =========================
            gameTimer.Interval = 16;
            gameTimer.Tick += (_, _) =>
            {
                player.Update(
                    Keyboard.IsDown(Keys.A),
                    Keyboard.IsDown(Keys.D),
                    Keyboard.IsDown(Keys.Space),
                    world
                );

                int cx = (int)(player.Bounds.X / TileMap.TileSize) / Game.World.Chunk.Size;
                int cy = (int)(player.Bounds.Y / TileMap.TileSize) / Chunk.Size;

                _ = streaming.UpdateAsync(cx, cy);

                camera.Follow(player.Bounds);
                Invalidate();
            };
        }

        protected override async void OnShown(System.EventArgs e)
        {
            base.OnShown(e);

            using var loading = new LoadingForm(this);
            loading.Show();

            // preload inicial em background
            await Task.Run(() =>
            {
                int cx = 5000 / Chunk.Size;

                for (int y = -5; y <= 5; y++)
                    for (int x = -8; x <= 8; x++)
                        world.ChunkManager.GetOrCreateChunk(cx + x, y);
            });

            loading.Close();
            gameTimer.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            fps.Frame();

            var g = e.Graphics;
            g.Clear(Color.SkyBlue);

            // ===== MUNDO (COM CÂMERA) =====
            camera.Apply(g);
            world.Draw(g, camera, extraChunks: 1);
            player.Draw(g);
            g.ResetTransform();

            // ===== UI (SEM CÂMERA) =====
            miniMap.Draw(g, ClientSize.Width);

            g.DrawString(
                $"FPS: {fps.FPS}",
                Font,
                Brushes.Lime,
                10,
                ClientSize.Height - 30
            );
        }
    }
}
