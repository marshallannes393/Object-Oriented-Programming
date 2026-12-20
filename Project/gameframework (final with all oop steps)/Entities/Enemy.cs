using System.Drawing;
using System.Windows.Forms;

namespace GameFramework
{
    public class Enemy : GameObject
    {
        private int _direction;
        private readonly int _speed;
        private readonly int _fireInterval;
        private int _fireCounter;

        public Image LaserImage { get; private set; }

        public Enemy(Image img, Image laserImg, int x, int y, int speed, int direction, int fireInterval)
            : base(img, x, y, false)
        {
            LaserImage = laserImg;
            _speed = speed;
            _direction = direction >= 0 ? 1 : -1;
            _fireInterval = fireInterval;
            _fireCounter = 0;
            Tag = "Enemy";
        }

        public override void Update(Form container)
        {
            Move(_direction * _speed, 0);
            if (Pb.Right > container.ClientSize.Width)
            {
                _direction = -1;
            }
            if (Pb.Left <= 2)
            {
                _direction = 1;
            }
            _fireCounter++;
        }

        public Bullet TryFire()
        {
            if (_fireCounter >= _fireInterval)
            {
                _fireCounter = 0;
                int x = Pb.Left + (Pb.Width / 2) - 5;
                int y = Pb.Bottom;
                return new Bullet(LaserImage, x, y, 20, false, null);
            }
            return null;
        }

        public override void OnCollision(GameObject other)
        {
            if (other is Bullet bullet && bullet.IsPlayerBullet)
            {
                IsActive = false;
            }
        }
    }
}
