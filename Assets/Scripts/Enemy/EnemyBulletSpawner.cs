using System.Collections;
using UnityEngine;

public class EnemyBulletSpawner : BulletSpawner
{
    [SerializeField] private float _delay = 3;
    private Coroutine _coroutine;

    public void Spawn()
    {
        _coroutine = StartCoroutine(InitialSpawn(_delay));
    }

    private IEnumerator InitialSpawn(float delay)
    {
        while (true)
        {
            yield return new WaitForSeconds(delay);

            _pool.Get();
        }
    }
}
