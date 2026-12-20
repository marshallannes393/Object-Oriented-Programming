using System;
using System.Drawing;
using System.Windows.Forms;

namespace gameforproject
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        public Form2(Image backgroundScreen)
        {
            InitializeComponent();
            this.BackgroundImage = backgroundScreen;
            this.BackgroundImageLayout = ImageLayout.Stretch;
        }

        private void cmdExit_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Yes;
        }

        private void cmdRestart_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.No;
        }
    }
}
