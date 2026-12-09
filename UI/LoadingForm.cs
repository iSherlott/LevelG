using System.Drawing;
using System.Windows.Forms;

namespace LevelG.UI
{
    public class LoadingForm : Form
    {
        private readonly ProgressBar bar = new();
        private readonly Label label = new();

        public LoadingForm(Form parent)
        {
            Text = "Carregando...";
            Size = new Size(300, 100);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            ControlBox = false;
            StartPosition = FormStartPosition.Manual;

            Location = new Point(
                parent.Left + (parent.Width - Width) / 2,
                parent.Top + (parent.Height - Height) / 2
            );

            label.Dock = DockStyle.Top;
            label.TextAlign = ContentAlignment.MiddleCenter;

            bar.Dock = DockStyle.Bottom;

            Controls.Add(label);
            Controls.Add(bar);
        }

        public void SetProgress(float value)
        {
            bar.Value = (int)(value * 100);
            label.Text = $"Carregando {bar.Value}%";
            Refresh();
        }
    }
}
