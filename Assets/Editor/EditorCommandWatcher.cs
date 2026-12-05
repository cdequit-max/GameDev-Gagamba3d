using UnityEditor;
using UnityEngine;
using System;
using System.IO;

[InitializeOnLoad]
public static class EditorCommandWatcher
{
    static FileSystemWatcher watcher;
    static string filePath = Path.Combine(Application.dataPath, "StreamingAssets/commands.json");
    static bool pending = false;

    static EditorCommandWatcher()
    {
        string dir = Path.GetDirectoryName(filePath);
        Directory.CreateDirectory(dir);

        watcher = new FileSystemWatcher(dir, "commands.json");
        watcher.Changed += (s, e) => pending = true;
        watcher.EnableRaisingEvents = true;

        EditorApplication.update += Update;
    }

    static void Update()
    {
        if (!pending) return;
        pending = false;
        try { ProcessFile(); }
        catch (Exception e) { Debug.LogError("Command error: " + e.Message); }
    }

    [Serializable] class ActionCmd { public string action, type; public float x, y, z, sx, sy, sz; }
    [Serializable] class ActionList { public ActionCmd[] actions; }

    static void ProcessFile()
    {
        string json = File.ReadAllText(filePath);
        var list = JsonUtility.FromJson<ActionList>(json);
        if (list?.actions == null) return;

        foreach (var cmd in list.actions)
        {
            if (cmd.action == "spawn")
            {
                var prim = cmd.type switch
                {
                    "sphere" => PrimitiveType.Sphere,
                    "capsule" => PrimitiveType.Capsule,
                    "cylinder" => PrimitiveType.Cylinder,
                    "plane" => PrimitiveType.Plane,
                    _ => PrimitiveType.Cube
                };
                var go = GameObject.CreatePrimitive(prim);
                go.transform.position = new Vector3(cmd.x, cmd.y, cmd.z);
                go.transform.localScale = new Vector3(
                    cmd.sx == 0 ? 1 : cmd.sx,
                    cmd.sy == 0 ? 1 : cmd.sy,
                    cmd.sz == 0 ? 1 : cmd.sz);
                Debug.Log("Spawned " + cmd.type);
            }
        }
    }
}