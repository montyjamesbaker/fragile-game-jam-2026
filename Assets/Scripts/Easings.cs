using Unity.VisualScripting;
using UnityEngine;

public static class Easings
{
    // All eases in this script (unless otherwise stated) are from https://easings.net, and have been converted from TypeScript to C# by me
    public static float EaseOutSine(float x)
    {
        return Mathf.Sin((x * Mathf.PI) / 2);
    }
    public static float CustomMoveEase(float x) 
    {
        // Created by me specifically for character movement using https://desmos.com to help visualise it
        // Unfortunately, immediately after making it I found a much more simple way to do it... oh well
        if (x < 0)
        {
            Debug.LogWarning("Value given to CustomMoveEase should never be less than 0. Given value: " + x.ToString());
        }
        if (x > 1) // It is reasonable that the given value could exceed 1, however it should never be treated so, as past x=1 on the custom graph I have made, y starts to increase again due to the graph being based on Sin(x)
        {
            return 0;
        }
        return Mathf.Sin((0.5f * Mathf.PI * x + Mathf.PI)) + 1;
    }
    public static float EaseInOutQuad(float x)
    {
        if (x <= 0.5)
        {
            return 2 * Mathf.Pow(x, 2);
        }
        else
        {
            return 1 - Mathf.Pow(-2 * x + 2, 2) / 2;
        }
    }
}