using System.Drawing;
using System.Windows.Forms;

namespace GameFramework
{
    public class Bullet : GameObject
    {
        public int SpeedY { get; private set; }
        public bool IsPlayerBullet { get; private set; }
        public Player Owner { get; private set; }

        public Bullet(Image img, int x, int y, int speedY, bool isPlayerBullet, Player owner)
            : base(img, x, y, false)
        {
            SpeedY = speedY;
            IsPlayerBullet = isPlayerBullet;
            Owner = owner;
            Tag = isPlayerBullet ? "PlayerBullet" : "EnemyBullet";
        }

        public override void Update(Form container)
        {
            Move(0, SpeedY);
            if (Pb.Bottom < 0 || Pb.Top > container.ClientSize.Height)
            {
                IsActive = false;
            }
        }

        public override void OnCollision(GameObject other)
        {
            if (IsPlayerBullet)
            {
                if (other is Enemy)
                {
                    IsActive = false;
                    Owner?.AddScore(10);
                }
                else if (other.Tag == "Meteor")
                {
                    IsActive = false;
                    other.IsActive = false;
                    Owner?.AddScore(5);
                }
            }
            else if (other is Player)
            {
                IsActive = false;
            }
        }
    }
}
