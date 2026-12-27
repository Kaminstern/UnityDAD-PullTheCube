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

    // 伸缩技能是否激活
    public bool stretching;

    // 判断伸缩的方向，初始为伸展方向
    bool stretch = true;

    // 最大伸缩距离
    public float maxLength;

    // 伸缩速度
    public float pullSpeed;

    // 声明变量获取箱子（方块）
    Transform box;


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

    // 有物体进入触发器
    void OnTriggerEnter(Collider other)
    {
        // 如果空着手伸长手臂时碰到箱子，则获取它
        // 之后我们将创建一个box的脚本病机拿起挂载箱子上
        // 这里根据物体上是否有box脚本来判断该物体是否为箱子
        if (!box && stretching && other.GetComponent<Box>())
        {
            box = other.transform;
        }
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
        if (Physics.Raycast(ray, out hit, 100, layer))
        {
            Debug.DrawLine(Camera.main.transform.position, hit.point, Color.red);
            Vector3 lookTarget = new Vector3(hit.point.x, body.position.y, hit.point.z);
            body.LookAt(lookTarget);
        }
    }

    // 手臂伸缩方法
    public void Pull()
    {
        if (stretching)
        {
            // 激活伸缩技能后，手臂伸长，达到最大长度时缩回
            Vector3 scale = hand.localScale;
            if (stretch)
            {
                scale.z += Time.deltaTime * pullSpeed;
            }
            else
            {
                scale.z -= Time.deltaTime * pullSpeed;
            }
            // 手臂缩回至原有长度，恢复原样，停止伸缩技能
            if(scale.z <= 1)
            {
                scale.z = 1;
                stretching = false;
            }
            // 手臂从初始状态往前伸长，达到最大长度时缩回
            if(scale.z == 1)
            {
                stretch = true;
            }
            else if(scale.z >= maxLength)
            {
                hand.localScale = scale;
            }
        }
    }

    // 拿起箱子
    public void PickUp()
    {
        // 如果获取了箱子，则手臂立即缩回，让箱子上的物体跟随手臂移动
        if (box)
        {
            stretch = false;
            box.parent = body;
            // 让被拿取的箱子来到机器人的身体前方，并和其保持同一方向
            Vector3 pos = body.position + body.forward * 2;
            box.position = Vector3.MoveTowards(box.position, pos, Time.deltaTime * pullSpeed);
            box.rotation = Quaternion.Lerp(box.rotation, body.rotation, Time.deltaTime * 5);
        }
    }

    // 放下箱子
    public void PutDown()
    {
        // 如果机器人手上有箱子，则解除父子关系，让box为空
        if (box)
        {
            box.SetParent(null);
            box = null;
        }
    }

}
