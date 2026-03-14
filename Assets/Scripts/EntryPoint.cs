using UnityEngine;
using System.Collections.Generic;

public class EntryPoint : MonoBehaviour
{
    [SerializeField] MainUI mainUI;
    [SerializeField] LevelData levelData;
    [SerializeField] ObstacleGeneratorInput obstacleGeneratorInput;

    void Awake()
    {
        Instantiate(mainUI);

        LevelData instansLevel = Instantiate(levelData);

        EntityGenerator entityGenerator = new EntityGenerator();

        Bridge bridge = instansLevel.GetBridge;
        SceneBall sceneBall = instansLevel.GetSceneBall;
        FinalDoor finalDoor = instansLevel.GetFinalDoor;

        Vector3 startPos = bridge.transform.position + Vector3.up;
        Vector3 endPos = bridge.transform.position + Vector3.up + bridge.transform.right * bridge.transform.localScale.x * 0.25f;
        float width = 6.0f;
        int count = 50;

        List<Entity> entities = entityGenerator.GenerateEntity(startPos, endPos, width, count);

        levelData.SetEntity(entities);

        bridge.transform.localScale = new Vector3(bridge.transform.localScale.x, bridge.transform.localScale.y, sceneBall.transform.localScale.z);

        ObstacleGeneratorInput instObstracleGeneratorInput = Instantiate(obstacleGeneratorInput);

        instObstracleGeneratorInput.Init(entities, sceneBall.transform, sceneBall, finalDoor, bridge);
    }
}
