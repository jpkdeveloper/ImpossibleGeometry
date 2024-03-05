using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class GameStartOptions
{
    [RuntimeInitializeOnLoadMethod]
    static void OnRuntimeInitialized()
    {
        Shader.WarmupAllShaders();
    }
}