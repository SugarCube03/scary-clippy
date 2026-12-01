// using UnityEngine;


// [RequireComponent(typeof(Animator))]
// public class Animation : MonoBehaviour
// {

//         private Animator animator;
//         //private PlayerMovement movement;
//         private Vector2 lastMoveDir = Vector2.down;
//         private void Awake()
//         {
//             animator = GetComponent<Animator>();
//             //movement = GetComponent<PlayerMovement>();
//         }
//         private void Update()
//         {
//             Vector2 moveDir = movement.GetMovementDirection();
//             bool isMoving = moveDir.sqrMagnitude > 0.01f;
//             animator.SetBool("IsMoving", isMoving);
//             if (isMoving)
//             {
//                 lastMoveDir = moveDir;
//                 animator.SetFloat("MoveX", moveDir.x);
//                 animator.SetFloat("MoveY", moveDir.y);
//             }
//             else
//             {
//                 // Keep facing last direction when idle
//                 animator.SetFloat("MoveX", lastMoveDir.x);
//                 animator.SetFloat("MoveY", lastMoveDir.y);
//             }
//         }
//     }

//     // Start is called once before the first execution of Update after the MonoBehaviour is created
//     void Start()
//     {
        
//     }

//     // Update is called once per frame
//     void Update()
//     {
        
//     }
// }
