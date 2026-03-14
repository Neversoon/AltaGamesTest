using System.Collections.Generic;
using UnityEngine;

public class LevelData : MonoBehaviour
{
    [SerializeField] SceneBall sceneBall;
    [SerializeField] Bridge bridge;
    [SerializeField] FinalDoor finalDoor;
    List<Entity> entities;

    public SceneBall GetSceneBall => sceneBall;
    public Bridge GetBridge => bridge;
    public FinalDoor GetFinalDoor => finalDoor;

    public List<Entity> GetEntities => entities;

    public void SetEntity(List<Entity> entities)
    {
        this.entities = entities; 
    }
}