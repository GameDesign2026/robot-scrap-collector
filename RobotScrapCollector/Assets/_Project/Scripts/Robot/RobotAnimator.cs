using UnityEngine;
// SAHİBİ: Hamza — robotun yerdeki hızını Animator'a söyler
public class RobotAnimator : MonoBehaviour
{
    [SerializeField] private Animator animator;   // Visual'daki Animator
    private Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    void Update()
    {
        Vector3 v = rb.linearVelocity;
        v.y = 0f;                                      // düşmek gitmek değil
        animator.SetFloat("MoveSpeed", v.magnitude);   // hız → parametre
    }
}