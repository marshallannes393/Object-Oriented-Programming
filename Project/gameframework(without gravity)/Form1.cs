using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using EZInput;

namespace gameforproject
{
    public partial class Form1 : Form
    {
        PictureBox pbPlayerShip;
        ProgressBar pbPlayerHealth;

        PictureBox enemyBlack;
        PictureBox enemyBlue;
        string enemyBlackDirection = "MovingRight";
        string enemyBlueDirection = "MovingLeft";
        bool isBlackLive = true;
        bool isBlueLive = true;

        List<PictureBox> playerFires = new List<PictureBox>();
        List<PictureBox> enemyFires = new List<PictureBox>();
        int enemyBlackTimeToFire = 15;
        int enemyBlueTimeToFire = 20;
        int enemyBlackLastTimeToFire = 0;
        int enemyBlueLastTimeToFire = 0;

        List<PictureBox> meteorsList = new List<PictureBox>();
        int meteorGenerationTime = 10;
        int lastMeteorGenerationTime = 0;

        Random rand = new Random();
        int score = 0;

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Restart();
        }

        private void timeGameLoop_Tick(object sender, EventArgs e)
        {
            // Move Player Ship
            if (Keyboard.IsKeyPressed(Key.RightArrow) && pbPlayerShip.Right < this.ClientSize.Width)
            {
                pbPlayerShip.Left += 25;
            }
            if (Keyboard.IsKeyPressed(Key.LeftArrow) && pbPlayerShip.Left > 0)
            {
                pbPlayerShip.Left -= 25;
            }

            // Keep health bar under player ship
            pbPlayerHealth.Left = pbPlayerShip.Left;
            pbPlayerHealth.Top = pbPlayerShip.Bottom + 2;

            // Player Firing
            if (Keyboard.IsKeyPressed(Key.Space))
            {
                Image fireImage = Properties.Resources.laserBlue01;
                PictureBox pbFire = createFire(fireImage, pbPlayerShip);
                playerFires.Add(pbFire);
                this.Controls.Add(pbFire);
            }

            // Move & Remove Player Fires
            for (int idx = playerFires.Count - 1; idx >= 0; idx--)
            {
                playerFires[idx].Top -= 20;
                if (playerFires[idx].Bottom < 0)
                {
                    this.Controls.Remove(playerFires[idx]);
                    playerFires[idx].Dispose();
                    playerFires.RemoveAt(idx);
                }
            }

            // Move Enemies & Generate Enemy Fire
            if (isBlackLive)
            {
                moveEnemy(enemyBlack, ref enemyBlackDirection);
                enemyBlackLastTimeToFire++;
                if (enemyBlackLastTimeToFire >= enemyBlackTimeToFire)
                {
                    Image fireImage = Properties.Resources.enemyLaser02;
                    PictureBox pbFire = createFire(fireImage, enemyBlack);
                    enemyFires.Add(pbFire);
                    this.Controls.Add(pbFire);
                    enemyBlackLastTimeToFire = 0;
                }
            }

            if (isBlueLive)
            {
                moveEnemy(enemyBlue, ref enemyBlueDirection);
                enemyBlueLastTimeToFire++;
                if (enemyBlueLastTimeToFire >= enemyBlueTimeToFire)
                {
                    Image fireImage = Properties.Resources.enemyLaser01;
                    PictureBox pbFire = createFire(fireImage, enemyBlue);
                    enemyFires.Add(pbFire);
                    this.Controls.Add(pbFire);
                    enemyBlueLastTimeToFire = 0;
                }
            }

            // Move & Remove Enemy Fires
            for (int idx = enemyFires.Count - 1; idx >= 0; idx--)
            {
                enemyFires[idx].Top += 20;
                if (enemyFires[idx].Top > this.ClientSize.Height)
                {
                    this.Controls.Remove(enemyFires[idx]);
                    enemyFires[idx].Dispose();
                    enemyFires.RemoveAt(idx);
                }
            }

            // Spawn & Move Falling Meteors
            lastMeteorGenerationTime++;
            if (lastMeteorGenerationTime >= meteorGenerationTime)
            {
                Image img = Properties.Resources.meteorBrown_med1;
                PictureBox pbMeteor = createMeteor(img);
                meteorsList.Add(pbMeteor);
                this.Controls.Add(pbMeteor);
                lastMeteorGenerationTime = 0;
            }

            for (int idx = meteorsList.Count - 1; idx >= 0; idx--)
            {
                moveMeteor(meteorsList[idx]);
                if (meteorsList[idx].Top > this.ClientSize.Height)
                {
                    this.Controls.Remove(meteorsList[idx]);
                    meteorsList[idx].Dispose();
                    meteorsList.RemoveAt(idx);
                }
            }

            // Collision: Enemy Bullets vs Player Ship
            for (int idx = enemyFires.Count - 1; idx >= 0; idx--)
            {
                if (enemyFires[idx].Bounds.IntersectsWith(pbPlayerShip.Bounds))
                {
                    this.Controls.Remove(enemyFires[idx]);
                    enemyFires[idx].Dispose();
                    enemyFires.RemoveAt(idx);

                    if (pbPlayerHealth.Value > 0)
                    {
                        pbPlayerHealth.Value = Math.Max(0, pbPlayerHealth.Value - 10);
                    }

                    if (pbPlayerHealth.Value <= 0)
                    {
                        ShowGameEnd(Properties.Resources.GameOver);
                        return;
                    }
                }
            }

            // Collision: Player Bullets vs Meteors & Enemies
            for (int i = playerFires.Count - 1; i >= 0; i--)
            {
                bool removeBullet = false;
                PictureBox bullet = playerFires[i];

                for (int m = meteorsList.Count - 1; m >= 0; m--)
                {
                    if (meteorsList[m].Bounds.IntersectsWith(bullet.Bounds))
                    {
                        score += 5;
                        lblScore.Text = "Score: " + score.ToString();

                        this.Controls.Remove(meteorsList[m]);
                        meteorsList[m].Dispose();
                        meteorsList.RemoveAt(m);

                        removeBullet = true;
                        break;
                    }
                }

                if (!removeBullet && isBlackLive && bullet.Bounds.IntersectsWith(enemyBlack.Bounds))
                {
                    enemyBlack.Hide();
                    isBlackLive = false;
                    removeBullet = true;
                }

                if (!removeBullet && isBlueLive && bullet.Bounds.IntersectsWith(enemyBlue.Bounds))
                {
                    enemyBlue.Hide();
                    isBlueLive = false;
                    removeBullet = true;
                }

                if (removeBullet)
                {
                    this.Controls.Remove(bullet);
                    bullet.Dispose();
                    playerFires.RemoveAt(i);
                }
            }

            // Win Condition
            if (!isBlackLive && !isBlueLive)
            {
                ShowGameEnd(Properties.Resources.GameWin);
                return;
            }
        }

        private void createPlayer()
        {
            pbPlayerShip = new PictureBox();
            Image imgPlayer = Properties.Resources.playerShip1_blue;
            pbPlayerShip.Width = imgPlayer.Width;
            pbPlayerShip.Height = imgPlayer.Height;
            pbPlayerShip.Left = (this.ClientSize.Width - imgPlayer.Width) / 2;
            pbPlayerShip.Top = this.ClientSize.Height - (imgPlayer.Height + 60);
            pbPlayerShip.Image = imgPlayer;
            pbPlayerShip.BackColor = Color.Transparent;

            pbPlayerHealth = new ProgressBar();
            pbPlayerHealth.Minimum = 0;
            pbPlayerHealth.Maximum = 100;
            pbPlayerHealth.Value = 100;
            pbPlayerHealth.Step = 10;
            pbPlayerHealth.Width = 100;
            pbPlayerHealth.Height = 10;
            pbPlayerHealth.Left = pbPlayerShip.Left;
            pbPlayerHealth.Top = pbPlayerShip.Bottom + 2;

            this.Controls.Add(pbPlayerShip);
            this.Controls.Add(pbPlayerHealth);
        }

        private PictureBox createEnemy(Image img, int topPosition)
        {
            PictureBox pbEnemy = new PictureBox();
            int maxLeft = Math.Max(31, this.ClientSize.Width - img.Width);
            pbEnemy.Left = rand.Next(30, maxLeft);
            pbEnemy.Top = topPosition;
            pbEnemy.Height = img.Height;
            pbEnemy.Width = img.Width;
            pbEnemy.BackColor = Color.Transparent;
            pbEnemy.Image = img;
            return pbEnemy;
        }

        private void moveEnemy(PictureBox enemy, ref string enemyDirection)
        {
            if (enemyDirection == "MovingRight")
            {
                enemy.Left += 10;
            }
            if (enemyDirection == "MovingLeft")
            {
                enemy.Left -= 10;
            }
            if ((enemy.Left + enemy.Width) > this.ClientSize.Width)
            {
                enemyDirection = "MovingLeft";
            }
            if (enemy.Left <= 2)
            {
                enemyDirection = "MovingRight";
            }
        }

        private PictureBox createFire(Image fireImage, PictureBox source)
        {
            PictureBox pbFire = new PictureBox();
            pbFire.Image = fireImage;
            pbFire.Width = fireImage.Width;
            pbFire.Height = fireImage.Height;
            pbFire.BackColor = Color.Transparent;
            pbFire.Location = new System.Drawing.Point(
            source.Left + (source.Width / 2) - 5,
            source.Top);
            return pbFire;
        }

        private PictureBox createMeteor(Image img)
        {
            PictureBox pbMeteor = new PictureBox();
            int maxLeft = Math.Max(1, this.ClientSize.Width - img.Width);
            pbMeteor.Left = rand.Next(0, maxLeft);
            pbMeteor.Top = 0;
            pbMeteor.Width = img.Width;
            pbMeteor.Height = img.Height;
            pbMeteor.BackColor = Color.Transparent;
            pbMeteor.Image = img;
            return pbMeteor;
        }

        private void moveMeteor(PictureBox meteor)
        {
            meteor.Top += 10;
        }

        private void ShowGameEnd(Image img)
        {
            timeGameLoop.Enabled = false;
            Form2 gameOver = new Form2(img);
            DialogResult result = gameOver.ShowDialog();
            if (result == DialogResult.No)
            {
                Restart();
            }
            else
            {
                this.Close();
            }
        }

        private void Restart()
        {
            score = 0;
            lblScore.Text = "Score: 0";
            this.Controls.Clear();

            createPlayer();

            playerFires = new List<PictureBox>();
            enemyFires = new List<PictureBox>();
            meteorsList = new List<PictureBox>();
            rand = new Random();

            enemyBlackDirection = "MovingRight";
            enemyBlueDirection = "MovingLeft";
            enemyBlackTimeToFire = 15;
            enemyBlueTimeToFire = 20;
            enemyBlueLastTimeToFire = 0;
            enemyBlackLastTimeToFire = 0;
            isBlackLive = true;
            isBlueLive = true;

            meteorGenerationTime = 10;
            lastMeteorGenerationTime = 0;

            Image ib = Properties.Resources.enemyBlack3;
            enemyBlack = createEnemy(ib, 0);
            Image il = Properties.Resources.enemyBlue3;
            enemyBlue = createEnemy(il, enemyBlack.Height + 2);

            this.Controls.Add(enemyBlack);
            this.Controls.Add(enemyBlue);
            this.Controls.Add(lblScore);
            lblScore.BringToFront();

            timeGameLoop.Enabled = true;
        }
    }
}
