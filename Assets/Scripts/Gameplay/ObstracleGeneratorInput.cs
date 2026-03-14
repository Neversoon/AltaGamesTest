using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEngine.Events;
using System.Collections;

public class ObstacleGeneratorInput : MonoBehaviour
{
    [SerializeField] BallObstacle obstaclePrefab;

    Transform spawnPoint;
    SceneBall sceneBall;
    FinalDoor finalDoor;
    Bridge bridge;

    [SerializeField] float maxChargeTime = 2f;
    [SerializeField] float maxSize = 5f;

    float holdStartTime;
    bool isHolding;

    BallObstacle currentObstacle;

    List<Entity> entities;

    public InputAction shootAction;
    void OnEnable()
    {
        shootAction.Enable();
        shootAction.started += OnPress;
        shootAction.canceled += OnPress;
    }

    public void Init(List<Entity> entities, Transform spawnPoint, SceneBall sceneBall, FinalDoor finalDoor, Bridge bridge)
    {
        this.entities = entities;
        this.spawnPoint = spawnPoint;
        this.sceneBall = sceneBall;
        this.finalDoor = finalDoor;
        this.bridge = bridge;
    }

    void Update()
    {
        if (!isHolding || currentObstacle == null)
            return;

        float holdTime = Time.time - holdStartTime;

        float normalized = Mathf.Clamp01(holdTime / maxChargeTime);
        float size = Mathf.Lerp(GameRules.minBallSize + 0.5f, sceneBall.GetBallCapacity.sizeCurrent, normalized);

        currentObstacle.transform.localScale = Vector3.one * size;
    }

    public void OnPress(InputAction.CallbackContext ctx)
    {
        if (ctx.started)
        {
            holdStartTime = Time.time;
            isHolding = true;

            SpawnObstacle();
        }

        if (ctx.canceled && currentObstacle != null)
        {
            ReleaseObstacle();
        }
    }

    void SpawnObstacle()
    {
        currentObstacle =
            Instantiate(obstaclePrefab, spawnPoint.position, Quaternion.identity);

        currentObstacle.transform.localScale = Vector3.one;

        currentObstacle.Init(entities, OnObstacleDestroy, 2);
    }

    void ReleaseObstacle()
    {
        shootAction.Disable();
        isHolding = false;

        ObstacleMover mover = currentObstacle.GetComponent<ObstacleMover>();

        Vector3 direction = (finalDoor.transform.position - sceneBall.transform.position).normalized;

        mover.Init(direction);

        float nextSize = sceneBall.transform.localScale.x - currentObstacle.transform.localScale.x;

        if (nextSize < GameRules.minBallSize)
        {
            GameEvents.onGameLosed?.Invoke();
            shootAction.Disable();
            return;
        }

        sceneBall.GetBallCapacity.ChangeSize(nextSize);
        bridge.transform.localScale = new Vector3(bridge.transform.localScale.x, bridge.transform.localScale.y, sceneBall.GetBallCapacity.sizeCurrent);

        currentObstacle = null;
    }

    void OnObstacleDestroy(Vector3 pos)
    {
        Vector3 dir = (finalDoor.transform.position - sceneBall.transform.position).normalized;
        Vector3 target = sceneBall.transform.position + dir * Vector3.Distance(sceneBall.transform.position, pos);

        StartCoroutine(ObstracleDestroy(target));
    }

    IEnumerator ObstracleDestroy(Vector3 pos)
    {
        yield return sceneBall.GetBallMover.MoveRoutine(pos, 1.0f);
        if (Vector3.Distance(sceneBall.transform.position, finalDoor.transform.position) < GameRules.finalDoorDistance)
        {
            finalDoor.GetFinalDoorAnimation.PlayAnimation();
            
            yield return sceneBall.GetBallMover.MoveRoutine(finalDoor.transform.position + finalDoor.transform.forward * 2, 1.0f);
            GameEvents.onGameWinned?.Invoke();
            yield break;
        }

        shootAction.Enable();
    }

    void OnDisable()
    {
        shootAction.started -= OnPress;
        shootAction.canceled -= OnPress;
        shootAction.Disable();
    }
}