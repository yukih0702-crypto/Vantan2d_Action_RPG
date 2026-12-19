using UnityEngine;
using UnityEngine.InputSystem;

namespace Vantan2d.ActionRPG
{
    public class Player : MonoBehaviour
    {
        public enum Direction : int
        {
            Down = 0,
            Up,
            Left,
            Right
        }

        Rigidbody2D _rigidbody;

        Animator _animator;

        Direction _direction;

        Vector2 _lastMoveVec;

        public void OnMove(InputValue value)
        {
            var vec = value.Get<Vector2>();
            _lastMoveVec = vec;

            var norm = vec.normalized;
            if (norm == Vector2.zero)
            {
            }
            else if (Mathf.Abs(norm.x) > Mathf.Abs(norm.y))
            {
                var isLeft = norm.x < 0;
                if (isLeft)
                {
                    _direction = Direction.Left;
                }
                else
                {
                    _direction = Direction.Right;
                }
            }
            else
            {
                var isDown = norm.y < 0;
                if (isDown)
                {
                    _direction = Direction.Down;
                }
                else
                {
                    _direction = Direction.Up;
                }
            }
        }

        void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _animator = GetComponent<Animator>();
        }

        void FixedUpdate()
        {
            _rigidbody.linearVelocity = _lastMoveVec * 5f;

            _animator.SetInteger("Direction", (int)_direction);
        }
    }
}