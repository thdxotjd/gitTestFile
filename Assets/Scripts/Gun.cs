using UnityEngine;
//사용자가 fire 버튼(mouse 0)을 누르면 총알을 생성한다.
//속성 : 총알,총구
public class Gun : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePos;
    // Update is called once per frame
    void Update()
    {
        //0(왼족),1(휠 클릭),2(오른쪽)
        if (Input.GetMouseButtonDown(0))
        { 
            // 총알을 생성한다.
            GameObject bullet = Instantiate(bulletPrefab);
            bullet.transform.position =firePos.position;
            bullet.GetComponent<Bullet>().dir = firePos.forward;
        }
    }
}
