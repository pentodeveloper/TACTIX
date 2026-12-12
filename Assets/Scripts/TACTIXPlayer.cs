using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public sealed class TACTIXPlayer : MonoBehaviour
{
    private Transform view;
    private Camera playerCamera;
    private CharacterController controller;
    private float pitch;
    private float verticalSpeed;
    private const float WalkSpeed=6f, RunSpeed=10f, JumpSpeed=7f, MouseSensitivity=2.2f;

    public void SetCamera(Transform cameraTransform, Camera cameraComponent)
    {
        view=cameraTransform; playerCamera=cameraComponent;
    }

    private void Awake() { controller=GetComponent<CharacterController>(); }

    private void Update()
    {
        var game=FindObjectOfType<TACTIXGame>();
        if(game==null || !game.IsPlaying) return;
        float mx=Input.GetAxis("Mouse X")*MouseSensitivity;
        float my=Input.GetAxis("Mouse Y")*MouseSensitivity;
        transform.Rotate(Vector3.up*mx);
        pitch=Mathf.Clamp(pitch-my,-85f,85f);
        view.localRotation=Quaternion.Euler(pitch,0,0);

        float x=Input.GetAxisRaw("Horizontal"), z=Input.GetAxisRaw("Vertical");
        Vector3 move=(transform.right*x+transform.forward*z).normalized;
        float speed=Input.GetKey(KeyCode.LeftShift)?RunSpeed:WalkSpeed;
        if(controller.isGrounded)
        {
            if(verticalSpeed<0) verticalSpeed=-2f;
            if(Input.GetKeyDown(KeyCode.Space)) verticalSpeed=JumpSpeed;
        }
        verticalSpeed+=Physics.gravity.y*Time.deltaTime;
        controller.Move((move*speed+Vector3.up*verticalSpeed)*Time.deltaTime);

        if(Input.GetMouseButtonDown(0))
        {
            if(Physics.Raycast(playerCamera.transform.position,playerCamera.transform.forward,out RaycastHit hit,60f))
            {
                var target=hit.collider.GetComponentInParent<TACTIXDrone>();
                if(target!=null) game.TargetHit(target);
            }
        }
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState=CursorLockMode.None; Cursor.visible=true;
            SendMessage("PauseFromPlayer",SendMessageOptions.DontRequireReceiver);
        }
    }
}
