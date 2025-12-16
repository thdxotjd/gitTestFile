using System;
using UnityEngine;
using UnityEngine.InputSystem;


// 마우스 입력을 받아 시점을 변경
// 속성 : 회전 속도, 플레이어 몸통 게임 오브젝트(transform)
public class CamLook : MonoBehaviour
{
    public float rotSpeed;
    private float yRot;
    private float xRot;
    public Transform player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = transform.parent;
    }
    void Update()
    {
        TiltCam();
        RotateBody();
    }
    private void TiltCam()
    {
        float mouseY = Input.GetAxis("Mouse Y");
        // 카메라 시점의 반대로해야 정상적으로 보임,카메라의 시점은 +일 경우 시계방향으로 돔
        yRot += (-mouseY * rotSpeed * Time.deltaTime);
        yRot = Mathf.Clamp(yRot, -90f, 90f);
        transform.localRotation = Quaternion.Euler(yRot, 0, 0);
    }

    // Update is called once per frame
    
    private void RotateBody()
    {
        float mouseX = Input.GetAxis("Mouse X");
        xRot = mouseX * rotSpeed * Time.deltaTime;
        //xRot = Mathf.Clamp(xRot, -90f, 90f);
        player.localRotation = player.localRotation * Quaternion.Euler(0, xRot, 0);
    }
}
