using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // 声明角色
    Transform player;
    // 角色在y轴和z轴上的距离
    public float height, distance;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // 根据名字获取角色
        player = GameObject.Find("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        Quaternion dir = Quaternion.LookRotation(player.position - transform.position);
        // 摄像机始终指向角色
        transform.rotation = Quaternion.Lerp(transform.rotation, dir, Time.deltaTime);
        // 始终在角色身后偏上方的位置
        transform.position = player.position + Vector3.up * height + Vector3.back * distance;
    }
}
