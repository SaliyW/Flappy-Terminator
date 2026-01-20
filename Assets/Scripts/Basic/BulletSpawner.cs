using UnityEngine;
using UnityEngine.Pool;

public abstract class BulletSpawner : MonoBehaviour
{
    [SerializeField] protected Transform _muzzle;
    [SerializeField] protected Bullet _prefab;
    [SerializeField] protected float _bulletVelocity = 20;
    [SerializeField] protected int _poolCapacity = 5;
    [SerializeField] protected int _poolMaxSize = 10;
    [SerializeField] protected Transform _container;

    protected ObjectPool<Bullet> _pool;

    protected virtual void Awake()
    {
        _pool = new ObjectPool<Bullet>(
            createFunc: () => ActionOnCreate(),
            actionOnGet: (obj) => ActionOnGet(obj),
            actionOnRelease: (obj) => ActionOnRelease(obj),
            actionOnDestroy: (obj) => ActionOnDestroy(obj),
            collectionCheck: true,
            defaultCapacity: _poolCapacity,
            maxSize: _poolMaxSize);
    }

    public void Reset()
    {
        _pool.Clear();

        if (_container.childCount > 0)
        {
            foreach (Transform child in _container)
            {
                Destroy(child.gameObject);
            }
        }
    }

    protected Bullet ActionOnCreate()
    {
        Bullet bullet = Instantiate(_prefab);
        bullet.Pool = _pool;

        return bullet;
    }

    protected void ActionOnGet(Bullet obj)
    {
        obj.transform.SetPositionAndRotation(_muzzle.position, _muzzle.rotation);
        obj.gameObject.SetActive(true);
        obj.transform.parent = _container;
        obj.Rigidbody.linearVelocityX = _bulletVelocity;
    }

    protected virtual void ActionOnRelease(Bullet obj)
    {
        obj.gameObject.SetActive(false);
        obj.Rigidbody.linearVelocityX = 0;
    }

    protected void ActionOnDestroy(Bullet obj)
    {
        Destroy(obj.gameObject);
    }
}