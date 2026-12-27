using UnityEngine;

public class LightManager : MonoBehaviour
{
    // 声明所有灯柱
    public Lampstandard[] lights;
    // 声明再来一次按钮
    public GameObject againButton;


    void Awake()
    {
        // 获取所有的灯柱
        lights = transform.GetComponentsInChildren<Lampstandard>();
        // 初始化游戏事件为正常值
        Time.timeScale = 1;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // 所有灯柱都亮了，调用游戏通过方法，并暂停游戏
        if (AllLightIsBright())
        {
            againButton.SetActive(true);
            Time.timeScale = 0;
        }
    }

    private bool AllLightIsBright()
    {
        // 发现一个灯柱没亮，返回false，如果所有灯柱都亮了，返回true
        foreach (var light in lights) 
        {
            if (!light.isBright)
            {
                return false;
            }
        }
        return true;
    }
}
