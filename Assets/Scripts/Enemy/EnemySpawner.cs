using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private float _delay;
    [SerializeField] private float _lowerPosition = -2;
    [SerializeField] private float _upperPosition = 2;
    [SerializeField] private int _poolCapacity = 5;
    [SerializeField] private int _poolMaxSize = 10;
    [SerializeField] private int _maxPoolCountActive = 5;
    [SerializeField] private Enemy _prefab;
    [SerializeField] private Transform _container;

    private List<float> _availablePositions = new();
    private Vector2 _prefabSize;
    private ObjectPool<Enemy> _pool;
    private float _timer = 0;

    private void Awake()
    {
        SetPrefabSize();
        GenerateAvailablePositions();

        _pool = new ObjectPool<Enemy>(
            createFunc: () => ActionOnCreate(),
            actionOnGet: (obj) => ActionOnGet(obj),
            actionOnRelease: (obj) => ActionOnRelease(obj),
            actionOnDestroy: (obj) => ActionOnDestroy(obj),
            collectionCheck: true,
            defaultCapacity: _poolCapacity,
            maxSize: _poolMaxSize);
    }

    private void Update()
    {
        TryGetEnemy();
    }

    public void Reset()
    {
        _pool.Clear();
        _availablePositions.Clear();
        GenerateAvailablePositions();

        if (_container.childCount > 0)
        {
            foreach (Transform child in _container)
            {
                Destroy(child.gameObject);
            }
        }
    }

    private void SetPrefabSize()
    {
        SpriteRenderer prefabSprite = _prefab.GetComponent<SpriteRenderer>();
        _prefabSize = prefabSprite.bounds.size;
    }

    private void TryGetEnemy()
    {
        if (_pool.CountActive < _maxPoolCountActive)
        {
            _timer += Time.deltaTime;

            if (_timer >= _delay)
            {
                _pool.Get();
                _timer = 0;
            }
        }
    }

    private void GenerateAvailablePositions()
    {
        float distanceMultiplier = 1.2f;

        for (float y = _lowerPosition; y <= _upperPosition; y += _prefabSize.y * distanceMultiplier)
        {
            _availablePositions.Add(y);
        }

        ShufflePositions();
    }

    private void ShufflePositions()
    {
        int randomIndex;
        float temp;

        for (int i = 0; i < _availablePositions.Count; i++)
        {
            randomIndex = Random.Range(i, _availablePositions.Count);
            temp = _availablePositions[i];
            _availablePositions[i] = _availablePositions[randomIndex];
            _availablePositions[randomIndex] = temp;
        }
    }

    private Vector3 SetSpawnPoint()
    {
        float spawnPositionY = transform.position.y;

        if (_availablePositions.Count == 0)
        {
            Debug.LogWarning("There are no available spawn positions.");
        }
        else
        {
            spawnPositionY = _availablePositions[0];
            _availablePositions.RemoveAt(0);
        }

        return new Vector3(transform.position.x, spawnPositionY, transform.position.z);
    }

    private Enemy ActionOnCreate()
    {
        Enemy enemy = Instantiate(_prefab);
        enemy.Pool = _pool;

        return enemy;
    }

    private void ActionOnGet(Enemy obj)
    {
        obj.transform.position = SetSpawnPoint();
        obj.transform.parent = _container;

        obj.gameObject.SetActive(true);
    }

    private void ActionOnRelease(Enemy obj)
    {
        _availablePositions.Add(obj.transform.position.y);
        obj.gameObject.SetActive(false);
    }

    private void ActionOnDestroy(Enemy obj)
    {
        Destroy(obj.gameObject);
    }
}