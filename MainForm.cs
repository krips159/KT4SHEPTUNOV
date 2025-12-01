using Microsoft.VisualBasic.ApplicationServices;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace kt4
{
    public partial class MainForm : Form
    {

        public MainForm()
        {
            string filePath = "tickets.txt";

            Label label = new Label()
            {
                Text = "×ÈÒÀÀÀÀÀÉÉÉÉ",
                Location = new Point(20, 20),
                AutoSize = true,
            };

            Button button = new Button()
            {
                Text = "íó õîðîøî, ïðî÷òó äàííûå",
                Location = new Point(20, 50),
                AutoSize = true,
            };
            button.Click += (s, e) =>
            {
                label.Text = File.ReadAllText("tickets.txt");
            };
            Controls.Add(label);
            Controls.Add(button);
        }
    }
}
