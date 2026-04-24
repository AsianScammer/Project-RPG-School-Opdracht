using UnityEngine;

//Voegt automatisch de componenten toe aan het object als ze er nog niet zijn.
[RequireComponent(typeof(MovementInput))]
[RequireComponent(typeof(Movement))]
public class MovementHandler : MonoBehaviour
{
    private MovementInput _movementInput;
    private Movement _movement;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _movementInput = GetComponent<MovementInput>();
        _movement = GetComponent<Movement>();
    }

    // Update is called once per frame
    void Update()
    {
        _movement.Move(_movementInput.GetInput());
    }
}
