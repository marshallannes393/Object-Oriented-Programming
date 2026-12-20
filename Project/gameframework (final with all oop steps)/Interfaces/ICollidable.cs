using System.Drawing;

namespace GameFramework
{
    public interface ICollidable
    {
        Rectangle Bounds { get; }
        bool CollidesWith(ICollidable other);
    }
}
