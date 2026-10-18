using UnityEngine;

public class PlayerAnimationEvents : MonoBehaviour
{
    private PlayerAttack playerAttack;

    private void Awake()
    {
        playerAttack = GetComponentInParent<PlayerAttack>();
    }

    public void AnimationHit()
    {
        Debug.Log("AnimationHit event çaðrýldý!");

        if (playerAttack != null)
            playerAttack.AnimationHit();
        else
            Debug.LogError("PlayerAttack bulunamadý!");
    }

    public void AnimationHitboxStart()
    {
        if (playerAttack != null)
            playerAttack.AnimationHitboxStart();
    }

    public void AnimationHitboxEnd()
    {
        if (playerAttack != null)
            playerAttack.AnimationHitboxEnd();
    }

}
