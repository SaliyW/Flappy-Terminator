using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(BirdInputReader))]
public class BirdBulletSpawner : BulletSpawner
{
    private BirdInputReader _inputReader;

    public event UnityAction PointReceived;

    protected override void Awake()
    {
        base.Awake();

        _inputReader = GetComponent<BirdInputReader>();
    }

    public void TryFire()
    {
        if (_inputReader.IsFireKeyDown())
        {
            _pool.Get();
        }
    }

    protected override void ActionOnRelease(Bullet obj)
    {
        base.ActionOnRelease(obj);

        if (obj.IsTargetCollided)
        {
            PointReceived?.Invoke();
        }
    }
}