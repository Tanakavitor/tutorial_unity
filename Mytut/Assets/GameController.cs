using UnityEngine;

public static class GameController
{
    private static int collectableCount;
    private static bool isDead;

    public static bool gameOver
    {
        get { return collectableCount <= 0 || isDead; }
    }

    public static void Init()
    {
        collectableCount = 3;
        isDead = false;
    }

    public static void Collect()
    {
        collectableCount--;
    }

    public static void Die()
    {
        isDead = true;
    }
}