using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class BallObstacle : MonoBehaviour
{
    List<Entity> entities;
    float infectionRadius = 1f;
    UnityAction<Vector3> onDestroy;

    public void Init(List<Entity> entities, UnityAction<Vector3> onDestroy, float infectionRadius = 1f)
    {
        this.entities = entities;
        this.infectionRadius = infectionRadius;
        this.onDestroy = onDestroy;
    }

    void Update()
    {
        ScanCollision();
    }

    void ScanCollision()
    {
        if (entities == null || entities.Count == 0)
            return;

        List<Entity> collisionEntities = new List<Entity>();

        float radiusSqr = transform.localScale.x;

        for (int i = 0; i < entities.Count; i++)
        {
            if ((entities[i].transform.position - transform.position).sqrMagnitude <= radiusSqr)
            {
                collisionEntities.Add(entities[i]);
            }
        }

        if (collisionEntities.Count == 0)
            return;

        List<Entity> toDestroy = new List<Entity>();

        float infectionSqr = infectionRadius * infectionRadius;

        for (int i = 0; i < entities.Count; i++)
        {
            for (int t = 0; t < collisionEntities.Count; t++)
            {
                if ((entities[i].transform.position -
                     collisionEntities[t].transform.position).sqrMagnitude <= infectionSqr)
                {
                    toDestroy.Add(entities[i]);
                }
            }
        }

        for (int i = 0; i < collisionEntities.Count; i++)
        {
            toDestroy.Add(collisionEntities[i]);
        }

        bool invoked = false;

        for(int i = 0; i < toDestroy.Count; i++)
        {
            if (!invoked)
            {
                onDestroy?.Invoke(toDestroy[i].transform.position);
                invoked = true;
            }

            entities.Remove(toDestroy[i]);
            Destroy(toDestroy[i].gameObject);
        }

        Destroy(gameObject);
    }
}