using UnityEngine;

//so otehr scripts can edit teh speed of an animated object easily, aslo so i can do it in teh inspector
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