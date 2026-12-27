using UnityEngine;

public class ColorManager
{
    // 设置自身颜色
    public static Color SetColor(int para)
    {
        // 根据不同参数设置不同颜色
        switch (para)
        {
            case 0:
                return Color.red;
            case 1:
                return Color.yellow;
            case 2:
                return Color.blue;
            default:
                return Color.green;
        }
    }
}
