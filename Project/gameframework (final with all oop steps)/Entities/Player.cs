using System;
using System.Drawing;
using System.Windows.Forms;

namespace GameFramework
{
    public class Player : GameObject
    {
        public ProgressBar HealthBar { get; private set; }
        public int Health { get; private set; }
        public int Score { get; private set; }
        public int Speed { get; set; }

        public Player(Image img, int x, int y, int maxHealth = 100, int speed = 25)
            : base(img, x, y, false)
        {
            Health = maxHealth;
            Score = 0;
            Speed = speed;
            Tag = "Player";

            HealthBar = new ProgressBar
            {
                Minimum = 0,
                Maximum = maxHealth,
                Value = maxHealth,
                Step = 10,
                Width = 100,
                Height = 10
            };
            SyncHealthBar();
        }

        public override void Move(int dx, int dy)
        {
            base.Move(dx, dy);
            SyncHealthBar();
        }

        public void SyncHealthBar()
        {
            HealthBar.Left = Pb.Left;
            HealthBar.Top = Pb.Bottom + 2;
        }

        public void MoveLeft()
        {
            if (Pb.Left > 0) Move(-Speed, 0);
        }

        public void MoveRight(int containerWidth)
        {
            if (Pb.Right < containerWidth) Move(Speed, 0);
        }

        public Bullet Shoot(Image bulletImg)
        {
            int x = Pb.Left + (Pb.Width / 2) - 5;
            int y = Pb.Top;
            return new Bullet(bulletImg, x, y, -20, true, this);
        }

        public void TakeDamage(int amount)
        {
            Health = Math.Max(0, Health - amount);
            HealthBar.Value = Health;
            if (Health <= 0)
            {
                IsActive = false;
            }
        }

        public void Heal(int amount)
        {
            Health = Math.Min(HealthBar.Maximum, Health + amount);
            HealthBar.Value = Health;
        }

        public void AddScore(int points)
        {
            Score += points;
        }

        public override void OnCollision(GameObject other)
        {
            if (other is Bullet bullet && !bullet.IsPlayerBullet)
            {
                TakeDamage(10);
            }
            else if (other is PowerUp powerUp)
            {
                Heal(powerUp.HealAmount);
                AddScore(powerUp.ScoreBonus);
            }
        }
    }
}
