using System.Collections.Generic;

namespace GameFramework
{
    public class CollisionSystem
    {
        public void ResolveCollisions(List<GameObject> objects)
        {
            for (int i = 0; i < objects.Count; i++)
            {
                GameObject a = objects[i];
                if (!a.IsActive) continue;

                for (int j = i + 1; j < objects.Count; j++)
                {
                    GameObject b = objects[j];
                    if (!b.IsActive) continue;

                    if (a.CollidesWith(b))
                    {
                        a.OnCollision(b);
                        b.OnCollision(a);

                        if (!a.IsActive) break;
                    }
                }
            }
        }
    }
}
