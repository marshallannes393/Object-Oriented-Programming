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
        private readonly CollisionSystem _collisionSystem;

        public Game(int gravity, Form form)
        {
            _form = form;
            _physicsSystem = new PhysicsSystem(gravity, form);
            _collisionSystem = new CollisionSystem();
        }

        // Kept for Lecture 03 / Form3 compatibility
        public void addGameObject(Image img, int x, int y, bool fallsUnderGravity)
        {
            AddObject(new GameObject(img, x, y, fallsUnderGravity));
        }

        public void AddObject(GameObject obj)
        {
            _gameObjects.Add(obj);
            _form.Controls.Add(obj.Pb);
            if (obj is Player player)
            {
                _form.Controls.Add(player.HealthBar);
            }
        }

        public void update()
        {
            List<GameObject> spawned = new List<GameObject>();

            foreach (GameObject obj in _gameObjects)
            {
                if (!obj.IsActive) continue;

                obj.Update(_form);

                if (obj is Enemy enemy)
                {
                    Bullet shot = enemy.TryFire();
                    if (shot != null)
                    {
                        spawned.Add(shot);
                    }
                }
            }

            foreach (GameObject obj in spawned)
            {
                AddObject(obj);
            }

            _physicsSystem.ApplyGravity(_gameObjects);
            _collisionSystem.ResolveCollisions(_gameObjects);
            CleanupInactive();
        }

        public int CountActiveEnemies()
        {
            int count = 0;
            foreach (GameObject obj in _gameObjects)
            {
                if (obj.IsActive && obj is Enemy)
                {
                    count++;
                }
            }
            return count;
        }

        public void Clear()
        {
            foreach (GameObject obj in _gameObjects)
            {
                _form.Controls.Remove(obj.Pb);
                obj.Pb.Dispose();
                if (obj is Player player)
                {
                    _form.Controls.Remove(player.HealthBar);
                    player.HealthBar.Dispose();
                }
            }
            _gameObjects.Clear();
        }

        private void CleanupInactive()
        {
            for (int i = _gameObjects.Count - 1; i >= 0; i--)
            {
                GameObject obj = _gameObjects[i];
                if (!obj.IsActive)
                {
                    _form.Controls.Remove(obj.Pb);
                    obj.Pb.Dispose();
                    if (obj is Player player)
                    {
                        _form.Controls.Remove(player.HealthBar);
                        player.HealthBar.Dispose();
                    }
                    _gameObjects.RemoveAt(i);
                }
            }
        }
    }
}
