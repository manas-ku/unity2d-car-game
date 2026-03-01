using UnityEngine;
using UnityEngine.InputSystem;

public class Driver : MonoBehaviour
{
    [SerializeField] float moveSpeed = 10f;
    [SerializeField] float steerSpeed = 200f;

    void Update()
    {
        float move = 0f;
        float steer = 0f;
        float dt = Time.deltaTime;
        if (Keyboard.current.wKey.isPressed)
        {
            move = 1f;
        }
        if (Keyboard.current.sKey.isPressed)
        {
            move = -1f;
        }
        if(Keyboard.current.wKey.isPressed && Keyboard.current.sKey.isPressed)
        {
            move=0f;
        }
        if (Keyboard.current.aKey.isPressed)
        {
            steer=1f;
        }
        if (Keyboard.current.dKey.isPressed)
        {
            steer=-1f;
        }
        float moveAmount = move*dt*moveSpeed;
        float steerAmount = steer*dt*steerSpeed;
        transform.Translate(0,moveAmount,0);
        transform.Rotate(0,0,steerAmount);
    }
}
