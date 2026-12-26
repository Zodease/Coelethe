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
        if (playerAttack != null)
            playerAttack.AnimationHit();
        else
            Debug.LogError("PlayerAnimationEvents: PlayerAttack not found!", this);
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
