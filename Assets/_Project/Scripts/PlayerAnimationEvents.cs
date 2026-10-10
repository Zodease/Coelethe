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
}
