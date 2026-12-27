using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // 声明角色设置脚本对象
    PlayerCharacter character;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // 获取角色设置脚本
        character = GetComponent<PlayerCharacter>();
    }

    // Update is called once per frame
    void Update()
    {
        // 获取水平和垂直轴输入来进行移动，并调用位置限制和机器人上身控制的方法
        character.Move(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        character.PosLimit();
        character.BodyCharacter();
        // 单机鼠标左键激活伸缩技能
        if (Input.GetMouseButtonDown(0))
        {
            character.stretching = true;
        }
        // 拉伸
        character.Pull();
        // 拿起
        character.PickUp();
        // 单机鼠标右键放下箱子
        if (Input.GetMouseButtonDown(1))
        {
            character.PutDown();
        }
    }
}
