using System.Drawing;

namespace GameFramework
{
    public class PowerUp : GameObject
    {
        public int HealAmount { get; private set; }
        public int ScoreBonus { get; private set; }

        public PowerUp(Image img, int x, int y, int healAmount = 20, int scoreBonus = 15)
            : base(img, x, y, true)
        {
            StopAtFloor = false;
            HealAmount = healAmount;
            ScoreBonus = scoreBonus;
            Tag = "PowerUp";
        }

        public override void OnCollision(GameObject other)
        {
            if (other is Player)
            {
                IsActive = false;
            }
        }
    }
}

