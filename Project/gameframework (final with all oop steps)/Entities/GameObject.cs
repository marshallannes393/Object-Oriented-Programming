using System.Drawing;
using System.Windows.Forms;

namespace GameFramework
{
    public class GameObject : IMovable, IPhysicsObject, ICollidable
    {
        public PictureBox Pb { get; protected set; }
        public bool FallsUnderGravity { get; set; }
        public bool StopAtFloor { get; set; }
        public bool IsActive { get; set; }
        public string Tag { get; set; }
        public Rectangle Bounds => Pb.Bounds;

        public GameObject(Image img, int x, int y, bool fallsUnderGravity)
        {
            Pb = new PictureBox
            {
                Image = img,
                Width = img.Width,
                Height = img.Height,
                Left = x,
                Top = y,
                BackColor = Color.Transparent,
                SizeMode = PictureBoxSizeMode.AutoSize
            };
            FallsUnderGravity = fallsUnderGravity;
            StopAtFloor = true;
            IsActive = true;
            Tag = string.Empty;
        }

        public virtual void Move(int dx, int dy)
        {
            Pb.Left += dx;
            Pb.Top += dy;
        }

        public virtual void Update(Form container)
        {
        }

        public virtual bool CollidesWith(ICollidable other)
        {
            return IsActive && other != null && Bounds.IntersectsWith(other.Bounds);
        }

        public virtual void OnCollision(GameObject other)
        {
        }
    }
}
