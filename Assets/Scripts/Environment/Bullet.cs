using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Pool;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CircleCollider2D))]
public class Bullet : MonoBehaviour, IInteractable
{
    private ObjectPool<Bullet> _pool;
    private Rigidbody2D _rigidbody;
    private bool _isTargetCollided = false;

    public ObjectPool<Bullet> Pool { set => _pool = value; }
    public Rigidbody2D Rigidbody => _rigidbody;
    public bool IsTargetCollided => _isTargetCollided;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    public void TargetCollided()
    {
        _isTargetCollided = true;

        Release();

        _isTargetCollided = false;
    }

    public void Release()
    {
        _pool.Release(this);
    }
}