using UnityEngine;
using UnityEngine.Events;

public class EnemyCollisionHandler : MonoBehaviour
{
    public UnityAction BulletCollided;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Bullet bullet))
        {
            BulletCollided?.Invoke();
            bullet.TargetCollided();
        }
    }
}