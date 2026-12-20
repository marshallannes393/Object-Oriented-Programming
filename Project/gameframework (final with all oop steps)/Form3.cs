using GameFramework;
using GameFramework;
using System;
using System.Windows.Forms;

namespace gameforproject
{
    public partial class Form3 : Form
    {
        Game game;

        public Form3()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            game = new Game(10, this);
            game.addGameObject(Properties.Resources.enemyLaser01, 40, 10, false);
            game.addGameObject(Properties.Resources.enemyBlack3, 120, 10, false);
            game.addGameObject(Properties.Resources.enemyGreen4, 250, 10, true);
            game.addGameObject(Properties.Resources.meteorBrown_med1, 350, 10, true);
            game.addGameObject(Properties.Resources.meteorGrey_med1, 450, 10, true);

            GameLoopTimer.Enabled = true;
        }

        private void GameLoopTimer_Tick(object sender, EventArgs e)
        {
            game.update();
        }
    }
}
