using UnityEngine;
// 앞 방향으로 특정 속도로 날아간다
// 속성 : 방향,속도
public class Bullet : MonoBehaviour
{
    public Vector3 dir;
    public float speed = 10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // dir = transform.forward;
    }

    // Update is called once per frame
    void Update()
    {
        transform.localPosition += dir * speed * Time.deltaTime;
    }
}
