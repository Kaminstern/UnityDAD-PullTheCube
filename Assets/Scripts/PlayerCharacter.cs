using UnityEngine;

public class PlayerCharacter : MonoBehaviour
{
    // 刚体组件
    Rigidbody rigid;
    // 身体
    Transform body;
    // 手臂
    Transform hand;

    // 机器人移动速度
    public float moveSpeed;

    // 限制x和z轴上的最大移动距离
    public float limit_x, limit_z;

    // 声明一个涉嫌照射层，让射线只能照射到地面
    public LayerMask layer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // 获取刚体组件
        rigid = GetComponent<Rigidbody>();
        // 加载图片素材
        Texture image = Resources.Load<Texture>("Image");
        // 设置机器人纹理
        GetComponent<MeshRenderer>().material.mainTexture = image;
        // 根据名称获取机器人的身体
        body = transform.Find("Body");
        Material bodyMaterial = body.GetComponent<MeshRenderer>().material;
        // 将机器人的身体颜色设置为黑色
        bodyMaterial.color = Color.black;
        // 根据名称获取手臂
        hand = body.Find("Hands");
        BoxCollider[] hands = hand.GetComponentsInChildren<BoxCollider>();
        // 将两个手臂都设置成黑色
        foreach (BoxCollider hand in hands)
        {
            hand.GetComponent<MeshRenderer>().material.color = Color.black;
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    // 移动方法
    public void Move(float x, float z)
    {
        x *= Time.deltaTime * moveSpeed;
        z *= Time.deltaTime * moveSpeed;
        rigid.angularVelocity = new Vector3(x, rigid.angularVelocity.y, z);
    }

    // 移动位置限制方法
    public void PosLimit()
    {
        Vector3 pos = transform.position;
        if (pos.x < -limit_x)
        {
            pos.x = -limit_x;
        }
        else if (pos.x > limit_x)
        {
            pos.x = limit_x;
        }

        if (pos.z < -limit_z)
        {
            pos.z = -limit_z;
        }
        else if (pos.z > limit_z)
        {
            pos.z = limit_z;
        }
        transform.position = pos;
    }

    // 机器人上身控制方法
    public void BodyCharacter()
    {
        // 与机器人下身位置对齐
        body.position = transform.position + Vector3.up;
        Quaternion rota = new Quaternion(0, body.rotation.y, 0, body.rotation.w);
        // 锁定x和z轴的旋转
        body.rotation = rota;
        // 从摄像机的鼠标光标位置发射射线，得到射线与地面碰撞的位置，使机器人的身体朝向鼠标光标方向
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        // 声明照射点
        RaycastHit hit;
        if(Physics.Raycast(ray, out hit, 100, layer))
        {
            Debug.DrawLine(Camera.main.transform.position, hit.point, Color.red);
            Vector3 lookTarget = new Vector3(hit.point.x, body.position.y, hit.point.z);
            body.LookAt(lookTarget);
        }
    }

}
