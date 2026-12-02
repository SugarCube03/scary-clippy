using UnityEngine;

//[RequireComponent(typeof(Animator))]
public class AnimationEditor : MonoBehaviour
{
    [SerializeField] private float animationSpeed = 1f;

    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
        SetAnimationSpeed(animationSpeed);
    }

    public void SetAnimationSpeed(float speed)
    {
        animator.speed = speed;
    }
}