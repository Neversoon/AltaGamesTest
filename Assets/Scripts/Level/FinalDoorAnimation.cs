using UnityEngine;

public class FinalDoorAnimation : MonoBehaviour
{
    [SerializeField] Animator finalAnimation;
    public void PlayAnimation()
    {
        finalAnimation.Play("Open");
    }
}
