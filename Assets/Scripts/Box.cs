using UnityEngine;

public class Box : MonoBehaviour
{
    // 颜色判断参数
    [Range(0, 3)]
    public int para;
    // 刚体组件
    Rigidbody rigid;
    // 灯柱管理器
    LightManager lightManager;
    // 索引
    int index;

    // 父物体
    Transform parent;

    // 寻路速度
    public float moveSpeed;
    // 转身速度
    public float rotateSpeed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // 初始化颜色
        GetComponent<MeshRenderer>().material.color = ColorManager.SetColor(para);
        // 对各个字段赋值
        rigid = GetComponent<Rigidbody>();
        lightManager = FindAnyObjectByType<LightManager>();
        // 随机选择一个目标灯柱
        index = Random.Range(0, lightManager.lights.Length);
    }

    // Update is called once per frame
    void Update()
    {
        // 获取父物体，判断其是否被拿起，为空则寻路，不为空则取消物理影响
        parent = transform.parent;
        if (!parent)
        {
            Wayfinding();
            rigid.isKinematic = false;
        }
        else
        {
            rigid.isKinematic = true;
        }
    }

    // 寻路
    public void Wayfinding()
    {
        // 获取随机一个灯的位置和方向，使方块面向该方向前进
        Vector3 pos = lightManager.lights[index].transform.position;
        Quaternion dir = Quaternion.LookRotation(pos - transform.position);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, dir, rotateSpeed * Time.deltaTime);
        transform.Translate(0, 0, moveSpeed * Time.deltaTime);
        // 接近目标索引 + 1， 使方块往下一个灯柱前进，如果索引超出则为0；
        if(Vector3.Distance(transform.position, pos) <= 2)
        {
            index++;
        }
        if(index == lightManager.lights.Length)
        {
            index = 0;
        }
    }
}
