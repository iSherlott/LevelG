using System.Drawing;
using System.Windows.Forms;

namespace LevelG.UI
{
    public class StartMenuForm : Form
    {
        public StartMenuForm()
        {
            Text = "LevelG";
            ClientSize = new Size(400, 300);
            StartPosition = FormStartPosition.CenterScreen;

            var start = new Button { Text = "Iniciar", Dock = DockStyle.Top, Height = 50 };
            var cont = new Button { Text = "Continuar", Dock = DockStyle.Top, Height = 50 };
            var exit = new Button { Text = "Fechar", Dock = DockStyle.Top, Height = 50 };

            start.Click += (_, _) =>
            {
                Hide();
                var game = new GameForm();
                game.FormClosed += (_, _) => Close();
                game.Show();
            };

            exit.Click += (_, _) => Close();

            Controls.Add(exit);
            Controls.Add(cont);
            Controls.Add(start);
        }
    }
}
