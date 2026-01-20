using UnityEngine;
using UnityEngine.Pool;

[RequireComponent(typeof(PolygonCollider2D))]
[RequireComponent(typeof(EnemyCollisionHandler))]
[RequireComponent(typeof(EnemyBulletSpawner))]
public class Enemy : MonoBehaviour
{
    private EnemyCollisionHandler _collisionHandler;
    private ObjectPool<Enemy> _pool;
    private EnemyBulletSpawner _bulletSpawner;

    public ObjectPool<Enemy> Pool { set => _pool = value; }

    private void Awake()
    {
        _collisionHandler = GetComponent<EnemyCollisionHandler>();
        _bulletSpawner = GetComponent<EnemyBulletSpawner>();
    }

    private void OnEnable()
    {
        _bulletSpawner.Spawn();
        _collisionHandler.BulletCollided += Release;
    }

    private void OnDisable()
    {
        _collisionHandler.BulletCollided -= Release;
    }

    public void Release()
    {
        _bulletSpawner.Reset();
        _pool.Release(this);
    }
}