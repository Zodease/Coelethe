#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Coelethe.EditorTools
{

    [InitializeOnLoad]
    public static class UmariaAnimatorWiring
    {
        private const string ControllerPath = "Assets/_Project/Animations/Umaria_Idle.controller";
        private const string IdleClipPath = "Assets/_Project/Animations/Umaria_Idle/Umaria Idle Animation.anim";
        private const string WalkClipPath = "Assets/_Project/Animations/Umaria_Walking/Umaria_Walking_Animation.anim";

        private const string RunPngPath = "Assets/_Project/Animations/Umaria_Run/Umaria_Run.png";
        private const string JumpRisePngPath = "Assets/_Project/Animations/Umaria_Jump/Umaria_JumpRise.png";
        private const string JumpFallPngPath = "Assets/_Project/Animations/Umaria_Jump/Umaria_JumpFall.png";
        private const string NatureOrbPngPath = "Assets/_Project/Art/VFX/Umaria_NatureOrb.png";

        private const string Attack1PngPath = "Assets/_Project/Animations/Umaria_Attack/Umaria_Attack.png";
        private const string Attack1VfxPngPath = "Assets/_Project/Animations/Umaria_Attack/Umaria_Attack_VFX.png";
        private const string Attack2PngPath = "Assets/_Project/Animations/Umaria_Attack/Umaria_Attack2.png";
        private const string Attack2VfxPngPath = "Assets/_Project/Animations/Umaria_Attack/Umaria_Attack2_VFX.png";
        private const string Attack3PngPath = "Assets/_Project/Animations/Umaria_Attack/Umaria_Attack3.png";
        private const string Attack3VfxPngPath = "Assets/_Project/Animations/Umaria_Attack/Umaria_Attack3_VFX.png";

        private const string RunClipPath = "Assets/_Project/Animations/Umaria_Run/Umaria_Run_Animation.anim";
        private const string JumpRiseClipPath = "Assets/_Project/Animations/Umaria_Jump/Umaria_JumpRise_Animation.anim";
        private const string JumpFallClipPath = "Assets/_Project/Animations/Umaria_Jump/Umaria_JumpFall_Animation.anim";
        private const string Attack1ClipPath = "Assets/_Project/Animations/Umaria_Attack/Umaria_Attack_Animation.anim";
        private const string Attack2ClipPath = "Assets/_Project/Animations/Umaria_Attack/Umaria_Attack2_Animation.anim";
        private const string Attack3ClipPath = "Assets/_Project/Animations/Umaria_Attack/Umaria_Attack3_Animation.anim";

        static UmariaAnimatorWiring()
        {
            EditorApplication.delayCall += AutoWireIfNeeded;
        }

        private static void AutoWireIfNeeded()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (controller == null)
                return;

            bool hasSplitJump = controller.layers.Length > 0
                && controller.layers[0].stateMachine.states.Any(s => s.state.name == "Umaria_JumpRise");

            bool has12FrameRun = LoadOrderedSprites(RunPngPath).Length == 12;

            if (!hasSplitJump || !has12FrameRun)
                WireUmariaAnimations();
        }

        [MenuItem("Coelethe/Wire Umaria Animations & VFX")]
        public static void WireUmariaAnimations()
        {

            SliceStrip64x96(RunPngPath, 12);
            SliceStrip64x96(JumpRisePngPath, 4);
            SliceStrip64x96(JumpFallPngPath, 4);
            SliceStrip64x96(Attack1PngPath, 6);
            SliceStrip64x96(Attack1VfxPngPath, 6);
            SliceStrip64x96(Attack2PngPath, 6);
            SliceStrip64x96(Attack2VfxPngPath, 6);
            SliceStrip64x96(Attack3PngPath, 6);
            SliceStrip64x96(Attack3VfxPngPath, 6);

            ConfigureSinglePixelSprite(NatureOrbPngPath, 32f);

            AnimationClip runClip = CreateOrUpdateSpriteClip(RunPngPath, RunClipPath, 16f, true, false);
            AnimationClip jumpRiseClip = CreateOrUpdateSpriteClip(JumpRisePngPath, JumpRiseClipPath, 12f, false, false);
            AnimationClip jumpFallClip = CreateOrUpdateSpriteClip(JumpFallPngPath, JumpFallClipPath, 12f, false, false);
            AnimationClip atk1Clip = CreateOrUpdateSpriteClip(Attack1PngPath, Attack1ClipPath, 14f, false, true);
            AnimationClip atk2Clip = CreateOrUpdateSpriteClip(Attack2PngPath, Attack2ClipPath, 14f, false, true);
            AnimationClip atk3Clip = CreateOrUpdateSpriteClip(Attack3PngPath, Attack3ClipPath, 13f, false, true);

            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
            if (controller != null)
            {
                EnsureParameter(controller, "IsMoving", AnimatorControllerParameterType.Bool);
                EnsureParameter(controller, "IsWalking", AnimatorControllerParameterType.Bool);
                EnsureParameter(controller, "IsRunning", AnimatorControllerParameterType.Bool);
                EnsureParameter(controller, "Grounded", AnimatorControllerParameterType.Bool);
                EnsureParameter(controller, "AirSpeed", AnimatorControllerParameterType.Float);
                EnsureParameter(controller, "Attack", AnimatorControllerParameterType.Trigger);
                EnsureParameter(controller, "ComboStep", AnimatorControllerParameterType.Int);

                AnimatorStateMachine sm = controller.layers[0].stateMachine;

                foreach (ChildAnimatorState cs in sm.states.ToArray())
                {
                    if (cs.state.name == "Attack" || cs.state.name == "Umaria_Jump_Animation")
                        sm.RemoveState(cs.state);
                }

                AnimationClip idleClip = AssetDatabase.LoadAssetAtPath<AnimationClip>(IdleClipPath);
                AnimationClip walkClip = AssetDatabase.LoadAssetAtPath<AnimationClip>(WalkClipPath);

                AnimatorState idleState = GetOrCreateState(sm, "Umaria Idle Animation", idleClip, new Vector3(320, 220, 0));
                AnimatorState walkState = GetOrCreateState(sm, "Umaria_Walking_Animation", walkClip, new Vector3(620, 300, 0));
                AnimatorState runState = GetOrCreateState(sm, "Umaria_Run_Animation", runClip, new Vector3(620, 140, 0));
                AnimatorState jumpRiseState = GetOrCreateState(sm, "Umaria_JumpRise", jumpRiseClip, new Vector3(200, 380, 0));
                AnimatorState jumpFallState = GetOrCreateState(sm, "Umaria_JumpFall", jumpFallClip, new Vector3(460, 380, 0));

                AnimatorState atk1State = GetOrCreateState(sm, "Attack1", atk1Clip, new Vector3(60, 40, 0));
                AnimatorState atk2State = GetOrCreateState(sm, "Attack2", atk2Clip, new Vector3(320, 40, 0));
                AnimatorState atk3State = GetOrCreateState(sm, "Attack3", atk3Clip, new Vector3(580, 40, 0));

                sm.defaultState = idleState;

                idleState.transitions = new AnimatorStateTransition[0];
                walkState.transitions = new AnimatorStateTransition[0];
                runState.transitions = new AnimatorStateTransition[0];
                jumpRiseState.transitions = new AnimatorStateTransition[0];
                jumpFallState.transitions = new AnimatorStateTransition[0];
                atk1State.transitions = new AnimatorStateTransition[0];
                atk2State.transitions = new AnimatorStateTransition[0];
                atk3State.transitions = new AnimatorStateTransition[0];
                sm.anyStateTransitions = new AnimatorStateTransition[0];

                var idleToRun = AddInstantTransition(idleState, runState);
                idleToRun.AddCondition(AnimatorConditionMode.If, 0, "IsMoving");
                idleToRun.AddCondition(AnimatorConditionMode.IfNot, 0, "IsWalking");

                var runToIdle = AddInstantTransition(runState, idleState);
                runToIdle.AddCondition(AnimatorConditionMode.IfNot, 0, "IsMoving");

                var idleToWalk = AddInstantTransition(idleState, walkState);
                idleToWalk.AddCondition(AnimatorConditionMode.If, 0, "IsMoving");
                idleToWalk.AddCondition(AnimatorConditionMode.If, 0, "IsWalking");

                var walkToIdle = AddInstantTransition(walkState, idleState);
                walkToIdle.AddCondition(AnimatorConditionMode.IfNot, 0, "IsMoving");

                var runToWalk = AddInstantTransition(runState, walkState);
                runToWalk.AddCondition(AnimatorConditionMode.If, 0, "IsWalking");

                var walkToRun = AddInstantTransition(walkState, runState);
                walkToRun.AddCondition(AnimatorConditionMode.IfNot, 0, "IsWalking");

                WireGroundToAirTransitions(idleState, jumpRiseState, jumpFallState);
                WireGroundToAirTransitions(runState, jumpRiseState, jumpFallState);
                WireGroundToAirTransitions(walkState, jumpRiseState, jumpFallState);

                var riseToFall = AddInstantTransition(jumpRiseState, jumpFallState);
                riseToFall.AddCondition(AnimatorConditionMode.Less, 0.5f, "AirSpeed");

                AddInstantTransition(jumpRiseState, idleState).AddCondition(AnimatorConditionMode.If, 0, "Grounded");
                AddInstantTransition(jumpFallState, idleState).AddCondition(AnimatorConditionMode.If, 0, "Grounded");

                WireComboAttackState(sm, atk1State, idleState, 1);
                WireComboAttackState(sm, atk2State, idleState, 2);
                WireComboAttackState(sm, atk3State, idleState, 3);

                EditorUtility.SetDirty(controller);
            }

            BindSceneCombatSetup();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Coelethe] Wired 12f smooth Run, Walking, Split JumpRise/JumpFall, 3-Hit Combo VFX, Nature Orb skill, and smooth Player collisions!");
        }

        private static void WireGroundToAirTransitions(AnimatorState groundState, AnimatorState riseState, AnimatorState fallState)
        {
            var toRise = AddInstantTransition(groundState, riseState);
            toRise.AddCondition(AnimatorConditionMode.IfNot, 0, "Grounded");
            toRise.AddCondition(AnimatorConditionMode.Greater, 0.5f, "AirSpeed");

            var toFall = AddInstantTransition(groundState, fallState);
            toFall.AddCondition(AnimatorConditionMode.IfNot, 0, "Grounded");
            toFall.AddCondition(AnimatorConditionMode.Less, 0.5f, "AirSpeed");
        }

        private static void WireComboAttackState(AnimatorStateMachine sm, AnimatorState atkState, AnimatorState idleState, int comboStep)
        {
            var anyToAtk = sm.AddAnyStateTransition(atkState);
            anyToAtk.hasExitTime = false;
            anyToAtk.duration = 0f;
            anyToAtk.canTransitionToSelf = true;
            anyToAtk.AddCondition(AnimatorConditionMode.If, 0, "Attack");
            anyToAtk.AddCondition(AnimatorConditionMode.Equals, comboStep, "ComboStep");

            var atkToIdle = atkState.AddTransition(idleState);
            atkToIdle.hasExitTime = true;
            atkToIdle.exitTime = 0.98f;
            atkToIdle.duration = 0f;
        }

        private static void BindSceneCombatSetup()
        {
            bool sceneDirty = false;

            PlayerAttack playerAttack = Object.FindAnyObjectByType<PlayerAttack>();
            if (playerAttack != null)
            {
                SerializedObject so = new SerializedObject(playerAttack);
                AssignSpriteArray(so, "attackVfxFrames", LoadOrderedSprites(Attack1VfxPngPath));
                AssignSpriteArray(so, "attack2VfxFrames", LoadOrderedSprites(Attack2VfxPngPath));
                AssignSpriteArray(so, "attack3VfxFrames", LoadOrderedSprites(Attack3VfxPngPath));
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(playerAttack);
                sceneDirty = true;

                UmariaSkillController skill = playerAttack.GetComponent<UmariaSkillController>();
                if (skill == null)
                    skill = Undo.AddComponent<UmariaSkillController>(playerAttack.gameObject);

                Sprite orbSprite = AssetDatabase.LoadAssetAtPath<Sprite>(NatureOrbPngPath);
                if (skill != null && orbSprite != null)
                {
                    SerializedObject skillSo = new SerializedObject(skill);
                    SerializedProperty orbProp = skillSo.FindProperty("orbSprite");
                    if (orbProp != null)
                    {
                        orbProp.objectReferenceValue = orbSprite;
                        skillSo.ApplyModifiedPropertiesWithoutUndo();
                        EditorUtility.SetDirty(skill);
                    }
                }

                CapsuleCollider2D capsule = playerAttack.GetComponent<CapsuleCollider2D>();
                if (capsule != null && capsule.size.x < 0.40f)
                {
                    capsule.direction = CapsuleDirection2D.Vertical;
                    capsule.size = new Vector2(0.48f, 1.42f);
                    capsule.offset = new Vector2(0f, 0.71f);
                    EditorUtility.SetDirty(capsule);
                }

                Rigidbody2D rb = playerAttack.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    rb.interpolation = RigidbodyInterpolation2D.Interpolate;
                    rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
                    EditorUtility.SetDirty(rb);
                }
            }

            SwordHitbox hitbox = Object.FindAnyObjectByType<SwordHitbox>();
            if (hitbox != null)
            {
                BoxCollider2D box = hitbox.GetComponent<BoxCollider2D>();
                if (box != null && (hitbox.transform.localPosition.y > 0.25f || box.offset.y > 0.25f))
                {
                    hitbox.transform.localPosition = new Vector3(0.36f, -0.04f, 0f);
                    box.offset = Vector2.zero;
                    box.size = new Vector2(0.75f, 0.72f);
                    box.isTrigger = true;
                    EditorUtility.SetDirty(hitbox.transform);
                    EditorUtility.SetDirty(box);
                    sceneDirty = true;
                }
            }

            if (sceneDirty)
                EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        }

        private static void AssignSpriteArray(SerializedObject so, string propName, Sprite[] sprites)
        {
            if (sprites == null || sprites.Length == 0)
                return;

            SerializedProperty prop = so.FindProperty(propName);
            if (prop == null)
                return;

            prop.arraySize = sprites.Length;
            for (int i = 0; i < sprites.Length; i++)
                prop.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i];
        }

        private static void ConfigureSinglePixelSprite(string assetPath, float ppu)
        {
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
                return;

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.spritePixelsPerUnit = ppu;
            importer.SaveAndReimport();
        }

        private static void SliceStrip64x96(string assetPath, int frameCount)
        {
            TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null)
                return;

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.spritePixelsPerUnit = 100f;

            SpriteDataProviderFactories factory = new SpriteDataProviderFactories();
            factory.Init();
            ISpriteEditorDataProvider dataProvider = factory.GetSpriteEditorDataProviderFromObject(importer);
            if (dataProvider != null)
            {
                dataProvider.InitSpriteEditorDataProvider();
                SpriteRect[] existing = dataProvider.GetSpriteRects();
                if (existing == null || existing.Length != frameCount)
                {
                    string baseName = System.IO.Path.GetFileNameWithoutExtension(assetPath);
                    SpriteRect[] rects = new SpriteRect[frameCount];
                    for (int i = 0; i < frameCount; i++)
                    {
                        rects[i] = new SpriteRect
                        {
                            name = $"{baseName}_{i}",
                            spriteID = GUID.Generate(),
                            rect = new Rect(i * 64, 0, 64, 96),
                            alignment = SpriteAlignment.Center,
                            pivot = new Vector2(0.5f, 0.5f)
                        };
                    }
                    dataProvider.SetSpriteRects(rects);
                    dataProvider.Apply();
                }
            }

            importer.SaveAndReimport();
        }

        private static Sprite[] LoadOrderedSprites(string assetPath)
        {
            return AssetDatabase.LoadAllAssetsAtPath(assetPath)
                .OfType<Sprite>()
                .OrderBy(s =>
                {
                    int idx = s.name.LastIndexOf('_');
                    return (idx >= 0 && int.TryParse(s.name.Substring(idx + 1), out int n)) ? n : 0;
                })
                .ToArray();
        }

        private static AnimationClip CreateOrUpdateSpriteClip(string pngPath, string clipPath, float fps, bool loop, bool addAttackEvents)
        {
            Sprite[] sprites = LoadOrderedSprites(pngPath);
            if (sprites.Length == 0)
                return null;

            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
            bool isNew = clip == null;
            if (isNew)
                clip = new AnimationClip();

            clip.frameRate = fps;

            EditorCurveBinding binding = new EditorCurveBinding
            {
                type = typeof(SpriteRenderer),
                path = "",
                propertyName = "m_Sprite"
            };

            ObjectReferenceKeyframe[] keys = new ObjectReferenceKeyframe[sprites.Length];
            for (int i = 0; i < sprites.Length; i++)
            {
                keys[i] = new ObjectReferenceKeyframe
                {
                    time = i / fps,
                    value = sprites[i]
                };
            }

            AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);

            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            settings.stopTime = sprites.Length / fps;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            if (addAttackEvents)
            {
                AnimationEvent[] events = new AnimationEvent[]
                {
                    new AnimationEvent { time = 2f / fps, functionName = "AnimationHitboxStart" },
                    new AnimationEvent { time = 4f / fps, functionName = "AnimationHitboxEnd" }
                };
                AnimationUtility.SetAnimationEvents(clip, events);
            }

            if (isNew)
                AssetDatabase.CreateAsset(clip, clipPath);
            else
                EditorUtility.SetDirty(clip);

            return clip;
        }

        private static void EnsureParameter(AnimatorController controller, string name, AnimatorControllerParameterType type)
        {
            if (controller.parameters.Any(p => p.name == name))
                return;
            controller.AddParameter(name, type);
        }

        private static AnimatorState GetOrCreateState(AnimatorStateMachine sm, string name, AnimationClip clip, Vector3 pos)
        {
            foreach (ChildAnimatorState cs in sm.states)
            {
                if (cs.state.name == name)
                {
                    if (clip != null) cs.state.motion = clip;
                    return cs.state;
                }
            }

            AnimatorState state = sm.AddState(name, pos);
            if (clip != null)
                state.motion = clip;
            return state;
        }

        private static AnimatorStateTransition AddInstantTransition(AnimatorState from, AnimatorState to)
        {
            AnimatorStateTransition t = from.AddTransition(to);
            t.hasExitTime = false;
            t.duration = 0f;
            return t;
        }
    }
}
#endif
