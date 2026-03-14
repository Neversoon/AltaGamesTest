using System.Collections.Generic;
using UnityEngine;

public class EntityGenerator
{
    Entity entityPrefab;

    public EntityGenerator()
    {
        entityPrefab = Resources.Load<Entity>("Entity");
    }

    public List<Entity> GenerateEntity(
        Vector3 start,
        Vector3 end,
        float width,
        int count)
    {
        List<Entity> entities = new List<Entity>();

        Vector3 direction = (end - start).normalized;
        Vector3 right = Vector3.Cross(Vector3.up, direction).normalized;

        for (int i = 0; i < count; i++)
        {
            float t = Random.value;

            Vector3 pointOnLine = Vector3.Lerp(start, end, t);

            float widthOffset = Random.Range(-width * 0.5f, width * 0.5f);

            Vector3 position = pointOnLine + right * widthOffset;

            Entity entity = GameObject.Instantiate(entityPrefab, position, Quaternion.identity);

            entities.Add(entity);
        }

        return entities;
    }
}