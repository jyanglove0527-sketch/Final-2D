using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

// Editor helper: builds the cat's 4 animation clips from the sprite sheet,
// makes an Animator Controller with parameters + transitions,
// and assigns it to the Player. Run from the menu: Tools > Build Cat Animations
public static class BuildCatAnimations
{
    const string SheetPath = "Assets/Sprites/characters/cat_fighter_updated.png";
    const string Folder = "Assets/Animations/Cat";

    [MenuItem("Tools/Build Cat Animations")]
    public static void Build()
    {
        Dictionary<string, Sprite> sprites = AssetDatabase.LoadAllAssetsAtPath(SheetPath)
            .OfType<Sprite>().ToDictionary(s => s.name);

        AnimationClip idle = MakeClip("Cat_Idle", sprites, true, 6,
            "cat_fighter_updated_0", "cat_fighter_updated_1", "cat_fighter_updated_2");
        AnimationClip walk = MakeClip("Cat_Walk", sprites, true, 10,
            "cat_walk_1", "cat_walk_2", "cat_walk_3");
        AnimationClip jump = MakeClip("Cat_Jump", sprites, true, 10,
            "cat_jumping");
        AnimationClip kick = MakeClip("Cat_Kick", sprites, false, 24,
            "cat_kick_1", "cat_kick_2", "cat_kick_3", "cat_kick_4", "cat_kick_5",
            "cat_kick_6", "cat_kick_7", "cat_kick_8", "cat_kick_9");

        string ctrlPath = Folder + "/AC_Cat.controller";
        AssetDatabase.DeleteAsset(ctrlPath);
        AnimatorController ctrl = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
        ctrl.AddParameter("isWalking", AnimatorControllerParameterType.Bool);
        ctrl.AddParameter("isJumping", AnimatorControllerParameterType.Bool);
        ctrl.AddParameter("kick", AnimatorControllerParameterType.Trigger);

        AnimatorStateMachine sm = ctrl.layers[0].stateMachine;
        AnimatorState sIdle = sm.AddState("Idle", new Vector3(300, 0, 0));
        AnimatorState sWalk = sm.AddState("Walk", new Vector3(300, 120, 0));
        AnimatorState sJump = sm.AddState("Jump", new Vector3(600, 0, 0));
        AnimatorState sKick = sm.AddState("Kick", new Vector3(600, 120, 0));
        sIdle.motion = idle; sWalk.motion = walk; sJump.motion = jump; sKick.motion = kick;
        sm.defaultState = sIdle;

        // Idle <-> Walk
        AnimatorStateTransition t = sIdle.AddTransition(sWalk); Quick(t);
        t.AddCondition(AnimatorConditionMode.If, 0, "isWalking");
        t = sWalk.AddTransition(sIdle); Quick(t);
        t.AddCondition(AnimatorConditionMode.IfNot, 0, "isWalking");

        // Any -> Jump, Jump -> Idle
        t = sm.AddAnyStateTransition(sJump); Quick(t); t.canTransitionToSelf = false;
        t.AddCondition(AnimatorConditionMode.If, 0, "isJumping");
        t = sJump.AddTransition(sIdle); Quick(t);
        t.AddCondition(AnimatorConditionMode.IfNot, 0, "isJumping");

        // Any -> Kick (trigger), Kick -> Idle when the clip finishes
        t = sm.AddAnyStateTransition(sKick); Quick(t); t.canTransitionToSelf = false;
        t.AddCondition(AnimatorConditionMode.If, 0, "kick");
        t = sKick.AddTransition(sIdle);
        t.hasExitTime = true; t.exitTime = 1f; t.duration = 0f;

        GameObject player = GameObject.Find("Player");
        if (player != null)
        {
            player.GetComponent<Animator>().runtimeAnimatorController = ctrl;
            EditorSceneManager.MarkSceneDirty(player.scene);
        }
        AssetDatabase.SaveAssets();
        Debug.Log("Cat animations built!");
    }

    static void Quick(AnimatorStateTransition t)
    {
        t.hasExitTime = false;
        t.duration = 0f;
    }

    static AnimationClip MakeClip(string name, Dictionary<string, Sprite> sprites, bool loop, float fps, params string[] frames)
    {
        AnimationClip clip = new AnimationClip();
        clip.frameRate = fps;
        EditorCurveBinding binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
        ObjectReferenceKeyframe[] keys = new ObjectReferenceKeyframe[frames.Length];
        for (int i = 0; i < frames.Length; i++)
        {
            keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = sprites[frames[i]] };
        }
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);

        string path = Folder + "/" + name + ".anim";
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(clip, path);
        return clip;
    }
}
