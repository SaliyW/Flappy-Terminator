using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BirdInputReader))]
[RequireComponent(typeof(BirdAnimations))]
public class BirdJumper : MonoBehaviour
{
    [SerializeField] private float _tapForce = 6;
    [SerializeField] private float _speed = 2.5f;
    
    private BirdAnimations _animations;
    private Rigidbody2D _rigidbody;
    private BirdInputReader _inputReader;
    private Vector3 _startPosition;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _inputReader = GetComponent<BirdInputReader>();
        _animations = GetComponent<BirdAnimations>();

        _startPosition = transform.position;
    }

    public void Reset()
    {
        transform.position = _startPosition;
        _rigidbody.linearVelocity = Vector2.zero;
    }

    public void TryJump()
    {
        if (_inputReader.IsJumpKeyDown())
        {
            _animations.SetJump();

            _rigidbody.linearVelocity = new Vector2(_speed, _tapForce);
        }
    }
}