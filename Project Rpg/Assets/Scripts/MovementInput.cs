using UnityEngine;

public class MovementInput : MonoBehaviour
{
    private readonly KeyCode _moveRight = KeyCode.D;
    private readonly KeyCode _moveLeft = KeyCode.A;
    private readonly KeyCode _moveUp = KeyCode.W;
    private readonly KeyCode _moveDown = KeyCode.S;
    
    
    public Vector2 GetInput()
    {
        return new Vector2(Input.GetKey(_moveRight) ? 1 : Input.GetKey(_moveLeft) ? -1 : 0, 
            Input.GetKey(_moveUp) ? 1 : Input.GetKey(_moveDown) ? -1 : 0);
    }
}
