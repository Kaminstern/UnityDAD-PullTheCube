using UnityEngine;

public class Lampstandard : MonoBehaviour
{
    // 颜色判断参数，范围限定在0-3
    [Range(0, 3)]
    public int para;
    // 灯柱的颜色
    Color color;
    // 声明子物体材质组件
    Material material;
    // 判断灯柱是否亮起
    public bool isBright;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // 获取初始化颜色并将灯柱的颜色设置为该颜色
        // 持有灯泡的材质（灯柱的子物体）
        color = ColorManager.SetColor(para);
        GetComponent<MeshRenderer>().material.color = color;
        material = transform.GetChild(0).GetComponent<MeshRenderer>().material;
    }

    void OnTriggerEnter(Collider other)
    {
        // 如果进入的方块颜色和灯柱自身拥有的颜色相同，则亮灯
        if (other.GetComponent<MeshRenderer>().material.color == color)
        {
            isBright = false;
            material.color = color;
        }
    }

    void OnTriggerExit(Collider other)
    {
        // 如果离开的方块颜色和灯柱自身拥有的颜色相同，则关灯
        if (other.GetComponent<MeshRenderer>().material.color == color)
        {
            isBright = false;
            material.color = Color.white;
        }
    }
}
