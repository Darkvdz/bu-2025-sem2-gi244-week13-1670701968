using UnityEngine;

public class GameSetting
{
    public static bool enableShadow;
    public static float globalGravity;
    public static int difficulty;

    private static string apiKey = "12345"; 

    public static string GetApiKey()
    {
        return apiKey;
    }
}
