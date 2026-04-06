using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using BashUnityFrameWork.Resource;
using BashUnityFrameWork.ScriptableObjects;
using BashUnityFrameWork.Stats;
using BashUnityFrameWork.Events;
using BashUnityFrameWork.Movement;
using System.IO;

public static class CreateSampleCombatScene
{
    [MenuItem("Tools/Scaffold/Create Sample Combat Scene")]
    public static void Create()
    {
        // ensure Scenes folder
        string scenesDir = "Assets/Scenes";
        if (!Directory.Exists(scenesDir)) Directory.CreateDirectory(scenesDir);

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        scene.name = "SampleCombatScene";

        // Create Systems root
        var systems = new GameObject("Systems");
        // ResourceManager
        var rm = systems.AddComponent<ResourceManager>();

        // MainThreadDispatcher
        var dispatcherGO = new GameObject("MainThreadDispatcher");
        var dispatcher = dispatcherGO.AddComponent<BashUnityFrameWork.Utils.MainThreadDispatcher>();

        // StatProcessor
        var statProcGO = new GameObject("StatProcessor");
        statProcGO.AddComponent<BashUnityFrameWork.Systems.StatProcessor>();

        // Create Player
        var player = new GameObject("Player");
        player.transform.position = Vector3.zero;
        var controller = player.AddComponent<BashUnityFrameWork.Controller.PlayerController>();
        var pawn = player.AddComponent<BashUnityFrameWork.Pawn.Pawn>();
        var cc = player.AddComponent<CharacterController>();
        var motor = player.AddComponent<BashUnityFrameWork.Movement.QuakeMotor>();
        pawn.MovementProviderComponent = controller;
        pawn.MotorComponent = motor;

        // Create Enemy
        var enemy = new GameObject("Enemy");
        enemy.transform.position = new Vector3(0,0,3);
        var enemyCC = enemy.AddComponent<CharacterController>();
        var hitbox = enemy.AddComponent<BashUnityFrameWork.Combat.Hitbox>();
        var dmgChannel = ScriptableObject.CreateInstance<DamageEventChannel>();
        AssetDatabase.CreateAsset(dmgChannel, "Assets/ScriptableObjects/DamageEventChannel.asset");
        hitbox.Channel = dmgChannel;

        var health = enemy.AddComponent<BashUnityFrameWork.Health.HealthModule>();
        var hpSO = ScriptableObject.CreateInstance<BashUnityFrameWork.ScriptableObjects.StatAttribute>();
        hpSO.MaxValue = 100f; hpSO.ResetValue();
        AssetDatabase.CreateAsset(hpSO, "Assets/ScriptableObjects/Enemy_HP.asset");
        health.HPAttribute = hpSO;
        health.DamageChannel = dmgChannel;

        var armor = enemy.AddComponent<BashUnityFrameWork.Combat.Armor>();
        var entry = new BashUnityFrameWork.Combat.Armor.Entry { Part = BashUnityFrameWork.Combat.BodyPart.Torso, PenetrationResistance = 1f, DamageMultiplier = 0.9f, DurabilityMax = 50f, CurrentDurability = 50f };
        armor.Entries.Add(entry);

        // Movement settings asset
        var ms = ScriptableObject.CreateInstance<BashUnityFrameWork.ScriptableObjects.MovementSettings>();
        ms.MaxSpeed = 7f; ms.Acceleration = 10f; ms.Friction = 8f; ms.AirAcceleration = 2f; ms.JumpForce = 7f;
        AssetDatabase.CreateAsset(ms, "Assets/ScriptableObjects/MovementSettings.asset");
        motor.Settings = ms;

        // Save scene
        string scenePath = "Assets/Scenes/SampleCombatScene.unity";
        EditorSceneManager.SaveScene(scene, scenePath);
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene(scenePath);

        Debug.Log("SampleCombatScene created at Assets/Scenes/SampleCombatScene.unity");
    }
}
