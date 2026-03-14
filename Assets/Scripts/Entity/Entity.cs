using UnityEngine;

public class Entity : MonoBehaviour
{
    [SerializeField] EntityView entityView;

    public EntityView GetEntityView => entityView;

    void Awake()
    {
        GameEvents.onGameWinned += DisableEntity;
    }

    void DisableEntity()
    {
        gameObject.SetActive(false);
    }

    void OnDestroy()
    {
        GameEvents.onGameWinned -= DisableEntity;
    }
}
