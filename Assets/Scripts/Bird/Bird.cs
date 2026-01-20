using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(BirdJumper))]
[RequireComponent(typeof(BirdInputReader))]
[RequireComponent(typeof(BirdScoreCounter))]
[RequireComponent(typeof(BirdCollisionHandler))]
[RequireComponent(typeof(BirdAnimations))]
[RequireComponent(typeof(BirdBulletSpawner))]
public class Bird : MonoBehaviour
{
    [SerializeField] ScoreView _scoreView;

    private BirdJumper _jumper;
    private BirdScoreCounter _scoreCounter;
    private BirdCollisionHandler _collisionHandler;
    private BirdBulletSpawner _bulletSpawner;

    public event UnityAction Collided;

    private void Awake()
    {
        _jumper = GetComponent<BirdJumper>();
        _scoreCounter = GetComponent<BirdScoreCounter>();
        _collisionHandler = GetComponent<BirdCollisionHandler>();
        _bulletSpawner = GetComponent<BirdBulletSpawner>();
    }

    private void Update()
    {
        _jumper.TryJump();
        _bulletSpawner.TryFire();
    }

    private void OnEnable()
    {
        _collisionHandler.CollisionDetected += ProcessCollision;
        _scoreCounter.ScoreChanged += _scoreView.UpdateScoreDisplay;
        _scoreCounter.BestScoreChanged += _scoreView.UpdateBestScoreDisplay;
        _bulletSpawner.PointReceived += _scoreCounter.Add;
    }

    private void OnDisable()
    {
        _collisionHandler.CollisionDetected -= ProcessCollision;
        _scoreCounter.ScoreChanged -= _scoreView.UpdateScoreDisplay;
        _scoreCounter.BestScoreChanged -= _scoreView.UpdateBestScoreDisplay;
        _bulletSpawner.PointReceived -= _scoreCounter.Add;
    }

    public void Reset()
    {
        _scoreCounter.Reset();
        _jumper.Reset();
        _bulletSpawner.Reset();
    }

    private void ProcessCollision(IInteractable interactable)
    {
        if (interactable is Bullet || interactable is Ground)
        {
            Collided?.Invoke();
        }
    }
}