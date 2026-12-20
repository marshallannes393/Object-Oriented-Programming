using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace GameFramework
{
    public class Game
    {
        private readonly Form _form;
        private readonly List<GameObject> _gameObjects = new List<GameObject>();
        private readonly PhysicsSystem _physicsSystem;

        public Game(int gravity, Form form)
        {
            _form = form;
            _physicsSystem = new PhysicsSystem(gravity, form);
        }

        public void addGameObject(Image img, int x, int y, bool fallsUnderGravity)
        {
            GameObject obj = new GameObject(img, x, y, fallsUnderGravity);
            _gameObjects.Add(obj);
            _form.Controls.Add(obj.Pb);
        }

        public void update()
        {
            _physicsSystem.ApplyGravity(_gameObjects);
        }
    }
}
