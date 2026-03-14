using Unity.VisualScripting;
using UnityEngine;

public class SceneBall : MonoBehaviour
{
    [SerializeField] BallCapacity ballCapacity;
    [SerializeField] BallMover ballMover;

    public BallCapacity GetBallCapacity => ballCapacity;
    public BallMover GetBallMover => ballMover;
}
