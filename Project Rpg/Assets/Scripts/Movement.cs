using System;
using UnityEngine;

public class Movement : MonoBehaviour
{
    private Rigidbody2D _rb;

    private void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    public Vector2 Move(Vector2 input)
    {
       return _rb.linearVelocity = input;
    }
}
