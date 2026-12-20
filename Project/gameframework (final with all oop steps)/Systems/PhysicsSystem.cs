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
                if (!obj.IsActive || !obj.FallsUnderGravity)
                    continue;

                if (obj.StopAtFloor)
                {
                    if (obj.Pb.Bottom < _container.ClientSize.Height)
                    {
                        int step = _gravity;
                        if (obj.Pb.Bottom + step > _container.ClientSize.Height)
                        {
                            step = _container.ClientSize.Height - obj.Pb.Bottom;
                        }
                        obj.Move(0, step);
                    }
                }
                else
                {
                    obj.Move(0, _gravity);
                    if (obj.Pb.Top > _container.ClientSize.Height)
                    {
                        obj.IsActive = false;
                    }
                }
            }
        }
    }
}
