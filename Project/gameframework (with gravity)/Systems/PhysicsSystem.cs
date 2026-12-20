using System.Collections.Generic;
using System.Windows.Forms;

namespace GameFramework
{
    public class PhysicsSystem
    {
        private readonly int _gravity;
        private readonly Form _container;

        public PhysicsSystem(int gravity, Form container)
        {
            _gravity = gravity;
            _container = container;
        }

        public void ApplyGravity(List<GameObject> objects)
        {
            foreach (GameObject obj in objects)
            {
                if (obj.FallsUnderGravity && obj.Pb.Bottom < _container.ClientSize.Height)
                {
                    int step = _gravity;
                    if (obj.Pb.Bottom + step > _container.ClientSize.Height)
                    {
                        step = _container.ClientSize.Height - obj.Pb.Bottom;
                    }
                    obj.Move(0, step);
                }
            }
        }
    }
}
