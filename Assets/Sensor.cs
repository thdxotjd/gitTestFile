using UnityEngine;

//센서 에어리어에 들어오는 물체를 정보를 트리거 한다
// 나 자신의 충돌체만 있으면됌
public class Sensor : MonoBehaviour
{
    
    //접촉 물체의 콜라이더 정보
    //<param name="other">
    private void OnTriggerEnter(Collider other)
    {
        print("감지 시작 : "+other.name);
    }
    private void OnTriggerStay(Collider other)
    {
        print("감지 중 : " + other.name);
    }
    private void OnTriggerExit(Collider other)
    {
        print("감지 종료 : " + other.name);
    }
}
