using Fusion;
using UnityEngine;
using UnityEngine.InputSystem;
using static Unity.Collections.Unicode;
public class PlayerMovement : NetworkBehaviour
{

    private Vector3 _velocity;
    private bool _jumpPressed;
    private CharacterController _controller;
    public float PlayerSpeed = 2f;
    public float JumpForce = 5f;
    public float GravityValue = -9.81f;
    public Camera Camera;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _controller = GetComponent<CharacterController>();
    }

    public override void Spawned()
    {
        if (HasStateAuthority == false)
            return;

        Camera = Camera.main;
        Camera.GetComponent<FirstPersonCamera>().Target = transform;
    }


    private void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame) 
        {
            _jumpPressed = true;
        }
    }

    // Update is called once per frame
    public override void FixedUpdateNetwork()
    {
        if (_controller.isGrounded) 
        {
            _velocity = new Vector3(0, -1, 0);
        }
        Quaternion cameraRotationY = Quaternion.Euler(0, Camera.transform.rotation.eulerAngles.y, 0);
        Vector3 move = cameraRotationY * new Vector3(Keyboard.current.dKey.ReadValue() - Keyboard.current.aKey.ReadValue(), 0, Keyboard.current.wKey.ReadValue() - Keyboard.current.sKey.ReadValue()) * Runner.DeltaTime * PlayerSpeed;
        _velocity.y += GravityValue * Runner.DeltaTime;
        if(_jumpPressed && _controller.isGrounded) 
        {
            _velocity.y += JumpForce;
        }

        Debug.Log(_controller);
        Debug.Log(move);
        Debug.Log(_velocity);
        Debug.Log(Runner.DeltaTime);

        _controller.Move(move + _velocity * Runner.DeltaTime);

        if(move != Vector3.zero) 
        {
            gameObject.transform.forward = move;
        }

        _jumpPressed =  false;
    }
}
