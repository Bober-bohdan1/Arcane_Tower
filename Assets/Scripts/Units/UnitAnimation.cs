
using UnityEngine;

public class UnitAnimation : MonoBehaviour
{
    [Header("Animator")]
    [SerializeField] private Animator animator;

    [Header("Назви параметрів")]
    [SerializeField] private string walkParameter = "Is_walk";
    [SerializeField] private string attackParameter = "Atack";
    [SerializeField] private string deathParameter = "Dead";

    private bool isDead;

    void Awake()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    public void SetWalking(bool walking)
    {
        if (animator == null || isDead)
            return;

        animator.SetBool(walkParameter, walking);
    }

    public void PlayAttack()
    {
        if (animator == null || isDead)
            return;

        animator.SetTrigger(attackParameter);
    }

    public void PlayDeath()
    {
        if (animator == null || isDead)
            return;

        isDead = true;

        animator.SetBool(walkParameter, false);
        animator.ResetTrigger(attackParameter);
        animator.SetTrigger(deathParameter);
    }
}
