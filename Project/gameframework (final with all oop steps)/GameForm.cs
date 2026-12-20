using System;
using System.Windows.Forms;
using EZInput;
using GameFramework;

namespace gameforproject
{
    public partial class GameForm : Form
    {
        private Game game;
        private Player player;
        private Random rand = new Random();

        private int meteorTimer = 0;
        private readonly int meteorInterval = 12;
        private int powerUpTimer = 0;
        private readonly int powerUpInterval = 90;

        public GameForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        private void GameForm_Load(object sender, EventArgs e)
        {
            game = new Game(10, this);
            StartGame();
        }

        private void GameLoopTimer_Tick(object sender, EventArgs e)
        {
            if (Keyboard.IsKeyPressed(Key.LeftArrow))
            {
                player.MoveLeft();
            }
            if (Keyboard.IsKeyPressed(Key.RightArrow))
            {
                player.MoveRight(this.ClientSize.Width);
            }
            if (Keyboard.IsKeyPressed(Key.Space))
            {
                game.AddObject(player.Shoot(Properties.Resources.laserBlue01));
            }

            meteorTimer++;
            if (meteorTimer >= meteorInterval)
            {
                System.Drawing.Image mImg = Properties.Resources.meteorBrown_med1;
                int maxX = Math.Max(1, this.ClientSize.Width - mImg.Width);
                GameObject meteor = new GameObject(mImg, rand.Next(0, maxX), 0, true)
                {
                    StopAtFloor = false,
                    Tag = "Meteor"
                };
                game.AddObject(meteor);
                meteorTimer = 0;
            }

            powerUpTimer++;
            if (powerUpTimer >= powerUpInterval)
            {
                System.Drawing.Image pImg = Properties.Resources.pill_green;
                int maxX = Math.Max(1, this.ClientSize.Width - pImg.Width);
                game.AddObject(new PowerUp(pImg, rand.Next(0, maxX), 0, 20, 15));
                powerUpTimer = 0;
            }

            game.update();
            lblScore.Text = "Score: " + player.Score;
            lblScore.BringToFront();

            if (player.Health <= 0)
            {
                ShowGameEnd(Properties.Resources.GameOver);
                return;
            }

            if (game.CountActiveEnemies() == 0)
            {
                ShowGameEnd(Properties.Resources.GameWin);
                return;
            }
        }

        private void StartGame()
        {
            game.Clear();
            meteorTimer = 0;
            powerUpTimer = 0;
            lblScore.Text = "Score: 0";

            System.Drawing.Image pImg = Properties.Resources.playerShip1_blue;
            int px = (this.ClientSize.Width - pImg.Width) / 2;
            int py = this.ClientSize.Height - (pImg.Height + 60);
            player = new Player(pImg, px, py);
            game.AddObject(player);

            System.Drawing.Image e1Img = Properties.Resources.enemyBlack3;
            int e1MaxX = Math.Max(31, this.ClientSize.Width - e1Img.Width);
            game.AddObject(new Enemy(e1Img, Properties.Resources.enemyLaser02, rand.Next(30, e1MaxX), 0, 10, 1, 15));

            System.Drawing.Image e2Img = Properties.Resources.enemyBlue3;
            int e2MaxX = Math.Max(31, this.ClientSize.Width - e2Img.Width);
            game.AddObject(new Enemy(e2Img, Properties.Resources.enemyLaser01, rand.Next(30, e2MaxX), e1Img.Height + 2, 10, -1, 20));

            lblScore.BringToFront();
            GameLoopTimer.Enabled = true;
        }

        private void ShowGameEnd(System.Drawing.Image img)
        {
            GameLoopTimer.Enabled = false;
            Form2 gameOver = new Form2(img);
            DialogResult result = gameOver.ShowDialog();
            if (result == DialogResult.No)
            {
                StartGame();
            }
            else
            {
                this.Close();
            }
        }
    }
}
