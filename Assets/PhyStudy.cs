using Unity.VisualScripting;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // 속성 : regidbody, 방향,forceMode
    public Rigidbody rd;
    public Transform target;
    public float power;
    public Vector3 originPos;
    Vector3 dir;

    void Start()
    {
        rd = GetComponent<Rigidbody>(); // script   
        originPos = transform.position;
    }

    // space 버튼을 누르면, 나에게 타겟 방향으로 힘을 준다
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        { 
            
            dir = target.position - transform.position; // 크기와 방향이 있는 백터
            dir = dir.normalized * power;   // 크기가 1인 백터 * power

            rd.AddForce(dir,ForceMode.Impulse);
        }
        if (Input.GetKey(KeyCode.Z) && (Input.GetKey(KeyCode.Space)))
        {
            transform.position = originPos;

            rd.angularVelocity =Vector3.zero;
            rd.linearVelocity =Vector3.zero;

        }
        
    }
    // Collider와 Rigidbody 필수 -> 다른 콜라이더가 있는 물체와 접촉 확인
    //<param name="collision">충돌된 물체의 정보</param>
    private void OnCollisionEnter(Collision collision)
    {
        print("충돌 시작 : "+collision.collider.name);
        print(collision.contacts[0].point);
    }
    private void OnCollisionStay(Collision collision)
    {
        print("충돌 중 : " + collision.collider.name);
    }
    private void OnCollisionExit(Collision collision)
    {
        print("충돌 종료 : " + collision.collider.name);
    }
}
