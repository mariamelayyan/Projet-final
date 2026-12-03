using UnityEngine;

public class EnemyHitbox : MonoBehaviour
{
    public Collider hitbox;

    void Awake()         => hitbox.enabled = false;
    public void EnableHitbox()  => hitbox.enabled = true;
    public void DisableHitbox() => hitbox.enabled = false;
}