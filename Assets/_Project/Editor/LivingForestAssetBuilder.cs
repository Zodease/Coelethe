#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

namespace Coelethe.EditorTools
{

    [InitializeOnLoad]
    public static class LivingForestAssetBuilder
    {
        private const float UnifiedHdPpu = 80f;
        private const string BuildStampAssetPath = "Assets/_Project/Art/Tilesets/LivingForest/Tiles/LivingForest_EarthRuleTile.asset";
        private const string AutoBuildVersionPrefKey = "Coelethe_LivingForest_PPU80_Tilemap_V3";

        private const string UmariaHdDir = "Assets/_Project/Art/Characters/Umaria_HD";
        private const string TilesetDir = "Assets/_Project/Art/Tilesets/LivingForest";
        private const string TileAssetsDir = TilesetDir + "/Tiles";
        private const string PaletteDir = TilesetDir + "/Palette";
        private const string ParallaxDir = "Assets/_Project/Art/Environment/LivingForest/Parallax";
        private const string NatureOrbPath = "Assets/_Project/Art/VFX/Umaria_NatureOrb.png";
        private const string SlimePrefabPath = "Assets/_Project/Prefabs/Enemy_Basic.prefab";

        private const string HdControllerPath = UmariaHdDir + "/Umaria_HD.controller";
        private const string SampleScenePath = "Assets/_Project/Scenes/LivingForest_Sample.unity";

        static LivingForestAssetBuilder()
        {
            EditorApplication.delayCall += AutoBuildIfNeeded;
        }

        private static void AutoBuildIfNeeded()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            bool hasHdArt = File.Exists(Path.GetFullPath(UmariaHdDir + "/Umaria_HD_Idle.png"))
                && File.Exists(Path.GetFullPath(TilesetDir + "/LivingForest_GroundTiles.png"));

            if (!hasHdArt)
                return;

            bool needsRebuild = AssetDatabase.LoadAssetAtPath<RuleTile>(BuildStampAssetPath) == null
                || !SessionState.GetBool(AutoBuildVersionPrefKey, false) && !EditorPrefs.GetBool(AutoBuildVersionPrefKey, false);

            if (needsRebuild)
                BuildApprovedArtAndSampleScene();
        }

        [MenuItem("Coelethe/Build Living Forest Sample Scene & Wire Approved HD Umaria")]
        public static void BuildApprovedArtAndSampleScene()
        {
            AssetDatabase.Refresh();

            Vector2 hdFootPivot = new Vector2(0.5f, 14f / 224f);
            ConfigureSingleSprite(UmariaHdDir + "/Umaria_Approved_FullRes_Cutout.png", 480f);

            SliceHorizontalStrip(UmariaHdDir + "/Umaria_HD_Idle.png", 160, 224, 6, hdFootPivot, UnifiedHdPpu);
            SliceHorizontalStrip(UmariaHdDir + "/Umaria_HD_Walk.png", 160, 224, 8, hdFootPivot, UnifiedHdPpu);
            SliceHorizontalStrip(UmariaHdDir + "/Umaria_HD_Run.png", 160, 224, 8, hdFootPivot, UnifiedHdPpu);
            SliceHorizontalStrip(UmariaHdDir + "/Umaria_HD_JumpRise.png", 160, 224, 3, hdFootPivot, UnifiedHdPpu);
            SliceHorizontalStrip(UmariaHdDir + "/Umaria_HD_JumpFall.png", 160, 224, 3, hdFootPivot, UnifiedHdPpu);

            SliceHorizontalStrip(UmariaHdDir + "/Umaria_HD_Cast.png", 256, 224, 5, hdFootPivot, UnifiedHdPpu);
            SliceHorizontalStrip(UmariaHdDir + "/Umaria_HD_Attack1.png", 256, 224, 6, hdFootPivot, UnifiedHdPpu);
            SliceHorizontalStrip(UmariaHdDir + "/Umaria_HD_Attack1_VFX.png", 256, 224, 6, hdFootPivot, UnifiedHdPpu);
            SliceHorizontalStrip(UmariaHdDir + "/Umaria_HD_Attack2.png", 256, 224, 6, hdFootPivot, UnifiedHdPpu);
            SliceHorizontalStrip(UmariaHdDir + "/Umaria_HD_Attack2_VFX.png", 256, 224, 6, hdFootPivot, UnifiedHdPpu);
            SliceHorizontalStrip(UmariaHdDir + "/Umaria_HD_Attack3.png", 256, 224, 6, hdFootPivot, UnifiedHdPpu);
            SliceHorizontalStrip(UmariaHdDir + "/Umaria_HD_Attack3_VFX.png", 256, 224, 6, hdFootPivot, UnifiedHdPpu);

            SliceGridTileset(TilesetDir + "/LivingForest_GroundTiles.png", 80, 80, 8, 8, UnifiedHdPpu);
            SliceHorizontalStrip(TilesetDir + "/LivingForest_Waterfall_Anim.png", 80, 240, 3, new Vector2(0.5f, 0.5f), UnifiedHdPpu);

            ConfigureSingleSprite(ParallaxDir + "/Parallax_0_TwilightSkyMoon.png", UnifiedHdPpu);
            ConfigureSingleSprite(ParallaxDir + "/Parallax_1_FarRuinsValley.png", UnifiedHdPpu);
            ConfigureSingleSprite(ParallaxDir + "/Parallax_2_GiantTreeHomes.png", UnifiedHdPpu);
            ConfigureSingleSprite(ParallaxDir + "/Parallax_3_MidCanopyTrunks.png", UnifiedHdPpu);
            ConfigureSingleSprite(ParallaxDir + "/Parallax_5_ForegroundSilhouettes.png", UnifiedHdPpu);
            ConfigureSingleSprite(NatureOrbPath, 40f);

            CreateOrUpdateTileAssetsAndPalette();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            AnimatorController hdController = BuildHdUmariaController();
            AssetDatabase.SaveAssets();

            BuildLivingForestSampleScene(hdController);

            EnsureSceneInBuildSettings(SampleScenePath);
            SessionState.SetBool(AutoBuildVersionPrefKey, true);
            EditorPrefs.SetBool(AutoBuildVersionPrefKey, true);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Coelethe] Built Unified PPU=80 HD Living Forest Tilemap Scene V2 (Populated Tilemaps + Synchronous CompositeCollider2D + Drop-Through Ledges + Patrol Slimes + Checkpoints + Chasm Respawn)!");
        }

        [MenuItem("Coelethe/Upgrade Active Scene Player to Approved HD Umaria")]
        public static void UpgradeActiveScenePlayerToHd()
        {
            AnimatorController hdController = AssetDatabase.LoadAssetAtPath<AnimatorController>(HdControllerPath);
            if (hdController == null)
                hdController = BuildHdUmariaController();

            PlayerMovement pm = Object.FindAnyObjectByType<PlayerMovement>();
            if (pm == null)
            {
                Debug.LogWarning("[Coelethe] No PlayerMovement found in the active scene.");
                return;
            }

            Transform visual = pm.transform.Find("Visual");
            if (visual != null)
            {
                visual.localScale = Vector3.one;
                visual.localPosition = Vector3.zero;

                SpriteRenderer sr = visual.GetComponent<SpriteRenderer>();
                Sprite[] idleSprites = LoadOrderedSprites(UmariaHdDir + "/Umaria_HD_Idle.png");
                if (sr != null && idleSprites.Length > 0)
                    sr.sprite = idleSprites[0];

                Animator anim = visual.GetComponent<Animator>();
                if (anim != null)
                    anim.runtimeAnimatorController = hdController;
            }

            PlayerAttack atk = pm.GetComponent<PlayerAttack>();
            if (atk != null)
            {
                SerializedObject atkSo = new SerializedObject(atk);
                AssignSpriteArray(atkSo, "attackVfxFrames", LoadOrderedSprites(UmariaHdDir + "/Umaria_HD_Attack1_VFX.png"));
                AssignSpriteArray(atkSo, "attack2VfxFrames", LoadOrderedSprites(UmariaHdDir + "/Umaria_HD_Attack2_VFX.png"));
                AssignSpriteArray(atkSo, "attack3VfxFrames", LoadOrderedSprites(UmariaHdDir + "/Umaria_HD_Attack3_VFX.png"));
                atkSo.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(atk);
            }

            CapsuleCollider2D col = pm.GetComponent<CapsuleCollider2D>();
            if (col != null)
            {
                col.direction = CapsuleDirection2D.Vertical;
                col.size = new Vector2(0.54f, 1.92f);
                col.offset = new Vector2(0f, 0.96f);
                EditorUtility.SetDirty(col);
            }

            SwordHitbox hb = pm.GetComponentInChildren<SwordHitbox>();
            if (hb != null)
            {
                hb.transform.localPosition = new Vector3(0.95f, 0.90f, 0f);
                BoxCollider2D box = hb.GetComponent<BoxCollider2D>();
                if (box != null)
                {
                    box.offset = Vector2.zero;
                    box.size = new Vector2(1.45f, 1.60f);
                    box.isTrigger = true;
                    EditorUtility.SetDirty(box);
                }
                SerializedObject hbSo = new SerializedObject(hb);
                hbSo.FindProperty("autoFixLegacyBanditOffset").boolValue = false;
                hbSo.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(hb);
            }

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("[Coelethe] Upgraded active scene Player to Approved High-Density Umaria!");
        }

        private static void CreateOrUpdateTileAssetsAndPalette()
        {
            Directory.CreateDirectory(Path.GetFullPath(TileAssetsDir));
            Directory.CreateDirectory(Path.GetFullPath(PaletteDir));

            Dictionary<string, Sprite> sprites = AssetDatabase.LoadAllAssetsAtPath(TilesetDir + "/LivingForest_GroundTiles.png")
                .OfType<Sprite>()
                .ToDictionary(s => s.name, s => s);

            Dictionary<string, Tile> tiles = new Dictionary<string, Tile>();

            foreach (KeyValuePair<string, Sprite> kv in sprites)
            {
                string tilePath = $"{TileAssetsDir}/{kv.Key}.asset";
                Tile tile = AssetDatabase.LoadAssetAtPath<Tile>(tilePath);
                bool isNew = tile == null;
                if (isNew)
                    tile = ScriptableObject.CreateInstance<Tile>();

                tile.sprite = kv.Value;
                tile.color = Color.white;
                tile.colliderType = Tile.ColliderType.Grid;

                if (isNew)
                    AssetDatabase.CreateAsset(tile, tilePath);
                else
                    EditorUtility.SetDirty(tile);

                tiles[kv.Key] = tile;
            }

            RuleTile earthRuleTile = AssetDatabase.LoadAssetAtPath<RuleTile>(BuildStampAssetPath);
            bool newRule = earthRuleTile == null;
            if (newRule)
                earthRuleTile = ScriptableObject.CreateInstance<RuleTile>();

            if (sprites.TryGetValue("Tile_1_1", out Sprite centerEarth))
                earthRuleTile.m_DefaultSprite = centerEarth;
            earthRuleTile.m_DefaultColliderType = Tile.ColliderType.Grid;
            earthRuleTile.m_TilingRules = Build3x3EarthRules(sprites);

            if (newRule)
                AssetDatabase.CreateAsset(earthRuleTile, BuildStampAssetPath);
            else
                EditorUtility.SetDirty(earthRuleTile);

            AssetDatabase.SaveAssets();

            string palettePrefabPath = PaletteDir + "/LivingForest_Palette.prefab";
            GameObject palRoot = new GameObject("LivingForest_Palette");
            Grid palGrid = palRoot.AddComponent<Grid>();
            palGrid.cellSize = Vector3.one;

            GameObject layerObj = new GameObject("Layer1");
            layerObj.transform.SetParent(palRoot.transform, false);
            Tilemap palMap = layerObj.AddComponent<Tilemap>();
            layerObj.AddComponent<TilemapRenderer>();

            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    Tile persistedTile = AssetDatabase.LoadAssetAtPath<Tile>($"{TileAssetsDir}/Tile_{c}_{r}.asset");
                    if (persistedTile != null)
                        palMap.SetTile(new Vector3Int(c, 7 - r, 0), persistedTile);
                }
            }

            GameObject savedPrefab = PrefabUtility.SaveAsPrefabAsset(palRoot, palettePrefabPath);
            Object.DestroyImmediate(palRoot);

            if (savedPrefab != null)
            {
                GridPalette gp = AssetDatabase.LoadAllAssetsAtPath(palettePrefabPath).OfType<GridPalette>().FirstOrDefault();
                if (gp == null)
                {
                    gp = ScriptableObject.CreateInstance<GridPalette>();
                    gp.name = "Palette Settings";
                    gp.cellSizing = GridPalette.CellSizing.Automatic;
                    AssetDatabase.AddObjectToAsset(gp, savedPrefab);
                    AssetDatabase.SaveAssets();
                }
            }
        }

        private static Dictionary<string, Tile> LoadPersistedTilesFromDisk(out RuleTile earthRuleTile)
        {
            Dictionary<string, Tile> tiles = new Dictionary<string, Tile>();
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    string key = $"Tile_{c}_{r}";
                    Tile loaded = AssetDatabase.LoadAssetAtPath<Tile>($"{TileAssetsDir}/{key}.asset");
                    if (loaded != null)
                        tiles[key] = loaded;
                }
            }

            earthRuleTile = AssetDatabase.LoadAssetAtPath<RuleTile>(BuildStampAssetPath);
            return tiles;
        }

        private static List<RuleTile.TilingRule> Build3x3EarthRules(Dictionary<string, Sprite> sp)
        {
            const int This = RuleTile.TilingRuleOutput.Neighbor.This;
            const int NotThis = RuleTile.TilingRuleOutput.Neighbor.NotThis;

            var rules = new List<RuleTile.TilingRule>();
            void AddRule(string key, int top, int bottom, int left, int right)
            {
                if (!sp.TryGetValue(key, out Sprite s)) return;
                var rule = new RuleTile.TilingRule
                {
                    m_Sprites = new[] { s },
                    m_ColliderType = Tile.ColliderType.Grid
                };
                var pos = new List<Vector3Int>();
                var nbr = new List<int>();
                if (top != 0) { pos.Add(new Vector3Int(0, 1, 0)); nbr.Add(top); }
                if (bottom != 0) { pos.Add(new Vector3Int(0, -1, 0)); nbr.Add(bottom); }
                if (left != 0) { pos.Add(new Vector3Int(-1, 0, 0)); nbr.Add(left); }
                if (right != 0) { pos.Add(new Vector3Int(1, 0, 0)); nbr.Add(right); }
                rule.ApplyNeighbors(pos.Zip(nbr, (p, n) => new KeyValuePair<Vector3Int, int>(p, n)).ToDictionary(x => x.Key, x => x.Value));
                rules.Add(rule);
            }

            AddRule("Tile_0_0", NotThis, This, NotThis, This);
            AddRule("Tile_2_0", NotThis, This, This, NotThis);
            AddRule("Tile_1_0", NotThis, This, This, This);
            AddRule("Tile_0_2", This, NotThis, NotThis, This);
            AddRule("Tile_2_2", This, NotThis, This, NotThis);
            AddRule("Tile_1_2", This, NotThis, This, This);
            AddRule("Tile_0_1", This, This, NotThis, This);
            AddRule("Tile_2_1", This, This, This, NotThis);
            AddRule("Tile_1_1", This, This, This, This);
            return rules;
        }

        private static AnimatorController BuildHdUmariaController()
        {
            AnimationClip idleClip = CreateOrUpdateClip(UmariaHdDir + "/Umaria_HD_Idle.png", UmariaHdDir + "/Umaria_HD_Idle.anim", 8f, true, false);
            AnimationClip walkClip = CreateOrUpdateClip(UmariaHdDir + "/Umaria_HD_Walk.png", UmariaHdDir + "/Umaria_HD_Walk.anim", 12f, true, false);
            AnimationClip runClip = CreateOrUpdateClip(UmariaHdDir + "/Umaria_HD_Run.png", UmariaHdDir + "/Umaria_HD_Run.anim", 14f, true, false);
            AnimationClip jumpRiseClip = CreateOrUpdateClip(UmariaHdDir + "/Umaria_HD_JumpRise.png", UmariaHdDir + "/Umaria_HD_JumpRise.anim", 10f, false, false);
            AnimationClip jumpFallClip = CreateOrUpdateClip(UmariaHdDir + "/Umaria_HD_JumpFall.png", UmariaHdDir + "/Umaria_HD_JumpFall.anim", 10f, false, false);
            AnimationClip castClip = CreateOrUpdateClip(UmariaHdDir + "/Umaria_HD_Cast.png", UmariaHdDir + "/Umaria_HD_Cast.anim", 14f, false, false);

            AnimationClip atk1Clip = CreateOrUpdateClip(UmariaHdDir + "/Umaria_HD_Attack1.png", UmariaHdDir + "/Umaria_HD_Attack1.anim", 14f, false, true);
            AnimationClip atk2Clip = CreateOrUpdateClip(UmariaHdDir + "/Umaria_HD_Attack2.png", UmariaHdDir + "/Umaria_HD_Attack2.anim", 14f, false, true);
            AnimationClip atk3Clip = CreateOrUpdateClip(UmariaHdDir + "/Umaria_HD_Attack3.png", UmariaHdDir + "/Umaria_HD_Attack3.anim", 13f, false, true);

            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(HdControllerPath);
            if (controller == null)
                controller = AnimatorController.CreateAnimatorControllerAtPath(HdControllerPath);

            EnsureParam(controller, "IsMoving", AnimatorControllerParameterType.Bool);
            EnsureParam(controller, "IsWalking", AnimatorControllerParameterType.Bool);
            EnsureParam(controller, "IsRunning", AnimatorControllerParameterType.Bool);
            EnsureParam(controller, "Grounded", AnimatorControllerParameterType.Bool);
            EnsureParam(controller, "AirSpeed", AnimatorControllerParameterType.Float);
            EnsureParam(controller, "Attack", AnimatorControllerParameterType.Trigger);
            EnsureParam(controller, "ComboStep", AnimatorControllerParameterType.Int);
            EnsureParam(controller, "Cast", AnimatorControllerParameterType.Trigger);

            AnimatorStateMachine sm = controller.layers[0].stateMachine;
            foreach (ChildAnimatorState cs in sm.states.ToArray())
                sm.RemoveState(cs.state);
            sm.anyStateTransitions = new AnimatorStateTransition[0];

            AnimatorState idle = AddState(sm, "Idle", idleClip, new Vector3(320, 220, 0));
            AnimatorState run = AddState(sm, "Run", runClip, new Vector3(600, 140, 0));
            AnimatorState walk = AddState(sm, "Walk", walkClip, new Vector3(600, 300, 0));
            AnimatorState jumpRise = AddState(sm, "JumpRise", jumpRiseClip, new Vector3(200, 380, 0));
            AnimatorState jumpFall = AddState(sm, "JumpFall", jumpFallClip, new Vector3(440, 380, 0));

            AnimatorState atk1 = AddState(sm, "Attack1", atk1Clip, new Vector3(60, 40, 0));
            AnimatorState atk2 = AddState(sm, "Attack2", atk2Clip, new Vector3(300, 40, 0));
            AnimatorState atk3 = AddState(sm, "Attack3", atk3Clip, new Vector3(540, 40, 0));
            AnimatorState cast = AddState(sm, "Cast", castClip, new Vector3(60, 220, 0));

            sm.defaultState = idle;

            var i2r = Instant(idle, run); i2r.AddCondition(AnimatorConditionMode.If, 0, "IsMoving"); i2r.AddCondition(AnimatorConditionMode.IfNot, 0, "IsWalking");
            Instant(run, idle).AddCondition(AnimatorConditionMode.IfNot, 0, "IsMoving");
            var i2w = Instant(idle, walk); i2w.AddCondition(AnimatorConditionMode.If, 0, "IsMoving"); i2w.AddCondition(AnimatorConditionMode.If, 0, "IsWalking");
            Instant(walk, idle).AddCondition(AnimatorConditionMode.IfNot, 0, "IsMoving");
            Instant(run, walk).AddCondition(AnimatorConditionMode.If, 0, "IsWalking");
            Instant(walk, run).AddCondition(AnimatorConditionMode.IfNot, 0, "IsWalking");

            foreach (AnimatorState gs in new[] { idle, run, walk })
            {
                var toR = Instant(gs, jumpRise); toR.AddCondition(AnimatorConditionMode.IfNot, 0, "Grounded"); toR.AddCondition(AnimatorConditionMode.Greater, 0.5f, "AirSpeed");
                var toF = Instant(gs, jumpFall); toF.AddCondition(AnimatorConditionMode.IfNot, 0, "Grounded"); toF.AddCondition(AnimatorConditionMode.Less, 0.5f, "AirSpeed");
            }
            Instant(jumpRise, jumpFall).AddCondition(AnimatorConditionMode.Less, 0.5f, "AirSpeed");
            Instant(jumpRise, idle).AddCondition(AnimatorConditionMode.If, 0, "Grounded");
            Instant(jumpFall, idle).AddCondition(AnimatorConditionMode.If, 0, "Grounded");

            WireCombo(sm, atk1, idle, 1);
            WireCombo(sm, atk2, idle, 2);
            WireCombo(sm, atk3, idle, 3);

            var anyToCast = sm.AddAnyStateTransition(cast);
            anyToCast.hasExitTime = false;
            anyToCast.duration = 0f;
            anyToCast.canTransitionToSelf = true;
            anyToCast.AddCondition(AnimatorConditionMode.If, 0, "Cast");
            var castToIdle = cast.AddTransition(idle);
            castToIdle.hasExitTime = true;
            castToIdle.exitTime = 0.96f;
            castToIdle.duration = 0f;

            EditorUtility.SetDirty(controller);
            return controller;
        }

        private static void BuildLivingForestSampleScene(AnimatorController ignoredPreUnloadController)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            Dictionary<string, Tile> tiles = LoadPersistedTilesFromDisk(out RuleTile earthRuleTile);
            AnimatorController hdController = AssetDatabase.LoadAssetAtPath<AnimatorController>(HdControllerPath);
            Material unlitMat = AssetDatabase.GetBuiltinExtraResource<Material>("Sprites-Default.mat");
            Sprite[] waterfallFrames = LoadOrderedSprites(TilesetDir + "/LivingForest_Waterfall_Anim.png");

            int groundLayer = LayerMask.NameToLayer("Ground");
            if (groundLayer < 0) groundLayer = 0;

            GameObject camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            camObj.transform.position = new Vector3(-9f, 2.0f, -10f);
            Camera cam = camObj.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5.5f;
            cam.backgroundColor = new Color(0.08f, 0.09f, 0.14f, 1f);
            camObj.AddComponent<AudioListener>();
            CameraFollow camFollow = camObj.AddComponent<CameraFollow>();

            GameObject parallaxRoot = new GameObject("Parallax_Backdrop");
            CreateParallaxLayer(parallaxRoot.transform, "Parallax_0_TwilightSkyMoon", ParallaxDir + "/Parallax_0_TwilightSkyMoon.png", -50, 0.94f, 0.90f, 1.50f, new Vector3(-4f, 2.1f, 0f), unlitMat);
            CreateParallaxLayer(parallaxRoot.transform, "Parallax_1_FarRuinsValley", ParallaxDir + "/Parallax_1_FarRuinsValley.png", -40, 0.80f, 0.74f, 1.48f, new Vector3(-4f, 2.0f, 0f), unlitMat);
            CreateParallaxLayer(parallaxRoot.transform, "Parallax_2_GiantTreeHomes", ParallaxDir + "/Parallax_2_GiantTreeHomes.png", -30, 0.66f, 0.58f, 1.42f, new Vector3(-4f, 2.0f, 0f), unlitMat);
            CreateParallaxLayer(parallaxRoot.transform, "Parallax_3_MidCanopyTrunks", ParallaxDir + "/Parallax_3_MidCanopyTrunks.png", -18, 0.34f, 0.28f, 1.38f, new Vector3(-4f, 2.3f, 0f), unlitMat);
            CreateParallaxLayer(parallaxRoot.transform, "Parallax_5_ForegroundSilhouettes", ParallaxDir + "/Parallax_5_ForegroundSilhouettes.png", 25, -0.14f, 0.05f, 1.38f, new Vector3(-4f, 1.4f, 0f), unlitMat);

            GameObject gridObj = new GameObject("LivingForest_Grid");
            Grid grid = gridObj.AddComponent<Grid>();
            grid.cellSize = Vector3.one;

            GameObject groundMapObj = new GameObject("Ground_Tilemap");
            groundMapObj.transform.SetParent(gridObj.transform, false);
            groundMapObj.layer = groundLayer;
            Tilemap groundMap = groundMapObj.AddComponent<Tilemap>();
            TilemapRenderer groundRenderer = groundMapObj.AddComponent<TilemapRenderer>();
            groundRenderer.sharedMaterial = unlitMat;
            groundRenderer.sortingOrder = 2;

            Rigidbody2D mapRb = groundMapObj.AddComponent<Rigidbody2D>();
            mapRb.bodyType = RigidbodyType2D.Static;
            TilemapCollider2D tileCol = groundMapObj.AddComponent<TilemapCollider2D>();
            tileCol.compositeOperation = Collider2D.CompositeOperation.Merge;
            CompositeCollider2D compCol = groundMapObj.AddComponent<CompositeCollider2D>();
            compCol.geometryType = CompositeCollider2D.GeometryType.Polygons;
            compCol.generationType = CompositeCollider2D.GenerationType.Synchronous;

            GameObject archMapObj = new GameObject("Architecture_Tilemap");
            archMapObj.transform.SetParent(gridObj.transform, false);
            Tilemap archMap = archMapObj.AddComponent<Tilemap>();
            TilemapRenderer archRenderer = archMapObj.AddComponent<TilemapRenderer>();
            archRenderer.sharedMaterial = unlitMat;
            archRenderer.sortingOrder = -3;

            PaintRuleEarthBlock(groundMap, earthRuleTile, -18, -7, -5, -1);
            PaintHumanScaleTreeHomeSanctuary(archMap, tiles, -16, 0, unlitMat, gridObj.transform);

            PaintBridgeSpan(groundMap, archMap, tiles, -6, 4, -1);

            PaintBridgeSpan(groundMap, archMap, tiles, 7, 16, -1);

            PaintRuleEarthBlock(groundMap, earthRuleTile, 17, 19, -5, 0);
            PaintRuleEarthBlock(groundMap, earthRuleTile, 20, 31, -5, 1);
            PaintHumanScaleTreeHomeSanctuary(archMap, tiles, 24, 2, unlitMat, gridObj.transform);

            SetArchTile(archMap, tiles, "Tile_5_5", -9, 0);
            SetArchTile(archMap, tiles, "Tile_0_7", -10, 0);
            SetArchTile(archMap, tiles, "Tile_5_7", -6, 0);
            SetArchTile(archMap, tiles, "Tile_6_7", 15, 0);
            SetArchTile(archMap, tiles, "Tile_5_7", 17, 1);
            SetArchTile(archMap, tiles, "Tile_0_7", 21, 2);
            SetArchTile(archMap, tiles, "Tile_5_5", 22, 2);
            SetArchTile(archMap, tiles, "Tile_3_7", -5, -2);
            SetArchTile(archMap, tiles, "Tile_3_7", 10, -2);

            groundMap.CompressBounds();
            groundMap.RefreshAllTiles();
            archMap.CompressBounds();
            archMap.RefreshAllTiles();
            tileCol.ProcessTilemapChanges();
            compCol.GenerateGeometry();
            Physics2D.SyncTransforms();

            if (compCol.pathCount == 0)
            {
                CreateBackupFloorBox(groundMapObj.transform, "Floor_WestVillageAndBridge", new Vector2(-6.5f, -0.5f), new Vector2(23f, 1f), groundLayer);
                CreateBackupFloorBox(groundMapObj.transform, "Floor_EastBridge", new Vector2(12.0f, -0.5f), new Vector2(10f, 1f), groundLayer);
                CreateBackupFloorBox(groundMapObj.transform, "Floor_SanctuaryStep", new Vector2(18.5f, 0.5f), new Vector2(3f, 1f), groundLayer);
                CreateBackupFloorBox(groundMapObj.transform, "Floor_UpperSanctuary", new Vector2(26f, 1.5f), new Vector2(12f, 1f), groundLayer);
            }

            EditorUtility.SetDirty(groundMap);
            EditorUtility.SetDirty(archMap);
            EditorUtility.SetDirty(compCol);

            GameObject propsRoot = new GameObject("Interactive_World_Elements");
            SpawnWaterfall(propsRoot.transform, "Waterfall_ChasmMain", waterfallFrames, new Vector3(5.5f, -2.4f, 0f), new Vector3(2.3f, 2.5f, 1f), -10, unlitMat);
            SpawnWaterfall(propsRoot.transform, "Waterfall_WestArch", waterfallFrames, new Vector3(-1.5f, -2.8f, 0f), new Vector3(1.4f, 2.2f, 1f), -12, unlitMat);
            SpawnWaterfall(propsRoot.transform, "Waterfall_EastArch", waterfallFrames, new Vector3(11.5f, -2.8f, 0f), new Vector3(1.4f, 2.2f, 1f), -12, unlitMat);

            BuildOneWayLedge(propsRoot.transform, tiles, -15, -12, 2.2f, groundLayer, unlitMat);
            BuildOneWayLedge(propsRoot.transform, tiles, -4, 0, 2.2f, groundLayer, unlitMat);
            BuildOneWayLedge(propsRoot.transform, tiles, 9, 13, 2.2f, groundLayer, unlitMat);

            BuildOneWayLedge(propsRoot.transform, tiles, 2, 7, 4.2f, groundLayer, unlitMat);

            BuildOneWayLedge(propsRoot.transform, tiles, 22, 25, 4.2f, groundLayer, unlitMat);

            SpawnEmeraldCheckpointShrine(propsRoot.transform, tiles, "Shrine_VillageBridge", "VILLAGE BRIDGE SHRINE", new Vector3(-7.6f, 0f, 0f), unlitMat);
            SpawnEmeraldCheckpointShrine(propsRoot.transform, tiles, "Shrine_UpperSanctuary", "UPPER SANCTUARY SHRINE", new Vector3(20.6f, 2.0f, 0f), unlitMat);

            GameObject chasmObj = new GameObject("Chasm_DeathZone");
            chasmObj.transform.SetParent(propsRoot.transform, false);
            chasmObj.transform.position = new Vector3(6f, -6.8f, 0f);
            BoxCollider2D chasmBox = chasmObj.AddComponent<BoxCollider2D>();
            chasmBox.isTrigger = true;
            chasmBox.size = new Vector2(64f, 3.0f);
            chasmObj.AddComponent<ChasmDeathZone>();

            CreateCameraZone(propsRoot.transform, "CameraZone_BridgeWaterfallVista", new Vector3(5.5f, 2.5f, 0f), new Vector2(18f, 10f), 6.8f, new Vector3(0f, 2.0f, -10f));

            CreateCameraZone(propsRoot.transform, "CameraZone_SanctuaryCourtyard", new Vector3(25.5f, 4.5f, 0f), new Vector2(12f, 8f), 5.5f, new Vector3(0f, 1.5f, -10f));

            GameObject atmoObj = new GameObject("LivingForest_Atmosphere");
            atmoObj.transform.position = new Vector3(6f, 3.0f, 0f);
            LivingForestAtmosphere atmo = atmoObj.AddComponent<LivingForestAtmosphere>();
            SerializedObject atmoSo = new SerializedObject(atmo);
            atmoSo.FindProperty("sporeFieldSize").vector2Value = new Vector2(54f, 14f);
            atmoSo.ApplyModifiedPropertiesWithoutUndo();

            GameObject player = BuildHdUmariaPlayer(hdController, unlitMat, new Vector3(-11.0f, 0.12f, 0f));

            SerializedObject camSo = new SerializedObject(camFollow);
            camSo.FindProperty("target").objectReferenceValue = player.transform;
            camSo.FindProperty("offset").vector3Value = new Vector3(0f, 1.55f, -10f);
            camSo.ApplyModifiedPropertiesWithoutUndo();

            GameObject slimePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(SlimePrefabPath);
            if (slimePrefab != null)
            {

                SpawnProportionalSlime(slimePrefab, "Slime_EastBridgePatrol", new Vector3(11.5f, 0.35f, 0f), unlitMat);

                SpawnProportionalSlime(slimePrefab, "Slime_HighCanopyPatrol", new Vector3(4.5f, 4.55f, 0f), unlitMat);

                SpawnProportionalSlime(slimePrefab, "Slime_SanctuaryGuard", new Vector3(25.5f, 2.35f, 0f), unlitMat);
            }

            GameObject esObj = new GameObject("EventSystem");
            esObj.AddComponent<EventSystem>();
            esObj.AddComponent<InputSystemUIInputModule>();

            GameObject gmObj = new GameObject("GameManager");
            gmObj.AddComponent<GameManager>();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, SampleScenePath);
            Debug.Log($"[Coelethe] Saved upgraded PPU=80 Tilemap scene at {SampleScenePath} (Ground tiles: {groundMap.GetUsedTilesCount()}, Arch tiles: {archMap.GetUsedTilesCount()}, Composite paths: {compCol.pathCount})!");
        }

        private static void CreateBackupFloorBox(Transform parent, string name, Vector2 center, Vector2 size, int layer)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            obj.layer = layer;
            obj.transform.position = center;
            BoxCollider2D box = obj.AddComponent<BoxCollider2D>();
            box.size = size;
        }

        private static void PaintRuleEarthBlock(Tilemap groundMap, RuleTile ruleTile, int xMin, int xMax, int yMin, int yMax)
        {
            for (int y = yMin; y <= yMax; y++)
                for (int x = xMin; x <= xMax; x++)
                    groundMap.SetTile(new Vector3Int(x, y, 0), ruleTile);
        }

        private static void PaintBridgeSpan(Tilemap groundMap, Tilemap archMap, Dictionary<string, Tile> tiles, int xMin, int xMax, int deckCellY)
        {
            for (int x = xMin; x <= xMax; x++)
            {
                bool timber = ((x - xMin) % 4 == 2);
                bool pier = (x == xMin || x == xMax || ((x - xMin) % 5 == 0));

                if (tiles.TryGetValue(timber ? "Tile_4_0" : "Tile_3_0", out Tile deckTile))
                    groundMap.SetTile(new Vector3Int(x, deckCellY, 0), deckTile);

                SetArchTile(archMap, tiles, pier ? "Tile_6_0" : "Tile_7_0", x, deckCellY + 1);

                if (pier)
                {
                    SetArchTile(archMap, tiles, "Tile_5_1", x, deckCellY - 1);
                    SetArchTile(archMap, tiles, "Tile_5_2", x, deckCellY - 2);
                    SetArchTile(archMap, tiles, "Tile_5_2", x, deckCellY - 3);
                    SetArchTile(archMap, tiles, "Tile_5_2", x, deckCellY - 4);
                }
                else
                {
                    string archKey = (x == xMin + 1 || ((x - xMin) % 5 == 1)) ? "Tile_3_1"
                        : ((x == xMax - 1 || ((x - xMin) % 5 == 4)) ? "Tile_6_1" : "Tile_4_1");
                    SetArchTile(archMap, tiles, archKey, x, deckCellY - 1);
                }
            }
        }

        private static void PaintHumanScaleTreeHomeSanctuary(Tilemap archMap, Dictionary<string, Tile> tiles, int baseX, int groundTopY, Material mat, Transform parent)
        {

            for (int ty = 0; ty < 6; ty++)
            {
                string leftTrunk = ty == 0 ? "Tile_1_7" : (ty == 5 ? "Tile_2_7" : "Tile_6_4");
                string rightTrunk = ty == 0 ? "Tile_6_5" : (ty == 5 ? "Tile_2_7" : "Tile_6_4");
                SetArchTile(archMap, tiles, leftTrunk, baseX - 1, groundTopY + ty);
                SetArchTile(archMap, tiles, rightTrunk, baseX + 5, groundTopY + ty);
            }

            int[] crownOffsets = { -2, 0, 2, 4, 5 };
            foreach (int co in crownOffsets)
            {
                int cx = baseX + co;
                int cy = groundTopY + 5 + ((co == 0 || co == 4) ? 1 : 0);
                SetArchTile(archMap, tiles, "Tile_7_4", cx,     cy + 1);
                SetArchTile(archMap, tiles, "Tile_7_5", cx + 1, cy + 1);
                SetArchTile(archMap, tiles, "Tile_6_6", cx,     cy);
                SetArchTile(archMap, tiles, "Tile_7_6", cx + 1, cy);
            }
            SetArchTile(archMap, tiles, "Tile_3_7", baseX - 2, groundTopY + 4);
            SetArchTile(archMap, tiles, "Tile_3_7", baseX + 6, groundTopY + 4);

            for (int wy = 0; wy < 3; wy++)
                for (int wx = 0; wx < 5; wx++)
                    SetArchTile(archMap, tiles, "Tile_2_6", baseX + wx, groundTopY + wy);

            SetArchTile(archMap, tiles, "Tile_3_6", baseX - 1, groundTopY + 3);
            for (int rx = 0; rx < 5; rx++)
                SetArchTile(archMap, tiles, "Tile_4_6", baseX + rx, groundTopY + 3);
            SetArchTile(archMap, tiles, "Tile_5_6", baseX + 5, groundTopY + 3);

            SetArchTile(archMap, tiles, "Tile_3_6", baseX, groundTopY + 4);
            for (int rx = 1; rx < 4; rx++)
                SetArchTile(archMap, tiles, "Tile_4_6", baseX + rx, groundTopY + 4);
            SetArchTile(archMap, tiles, "Tile_5_6", baseX + 4, groundTopY + 4);

            GameObject facadeObj = new GameObject($"TreeHome_Facade_{baseX}");
            facadeObj.transform.SetParent(parent, false);
            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 2; c++)
                {
                    if (tiles.TryGetValue($"Tile_{c}_{4 + r}", out Tile dt) && dt.sprite != null)
                        CreateSpriteQuad(facadeObj.transform, $"Door_{c}_{r}", dt.sprite, new Vector3(baseX + c + 0.5f, groundTopY + (2 - r) + 0.5f, 0f), -2, mat);
                }
            }

            for (int r = 0; r < 2; r++)
            {
                for (int c = 0; c < 2; c++)
                {
                    if (tiles.TryGetValue($"Tile_{2 + c}_{4 + r}", out Tile wt) && wt.sprite != null)
                        CreateSpriteQuad(facadeObj.transform, $"Window_{c}_{r}", wt.sprite, new Vector3(baseX + 2.5f + c + 0.5f, groundTopY + 1 + (1 - r) + 0.5f, 0f), -2, mat);
                }
            }
        }

        private static void SpawnEmeraldCheckpointShrine(Transform parent, Dictionary<string, Tile> tiles, string name, string title, Vector3 basePos, Material mat)
        {
            GameObject shrineObj = new GameObject(name);
            shrineObj.transform.SetParent(parent, false);
            shrineObj.transform.position = basePos;

            if (tiles.TryGetValue("Tile_4_5", out Tile bot) && bot.sprite != null)
                CreateSpriteQuad(shrineObj.transform, "Pedestal", bot.sprite, basePos + new Vector3(0f, 0.5f, 0f), 1, mat);
            if (tiles.TryGetValue("Tile_4_4", out Tile top) && top.sprite != null)
                CreateSpriteQuad(shrineObj.transform, "EmeraldCrystal", top.sprite, basePos + new Vector3(0f, 1.5f, 0f), 1, mat);

            BoxCollider2D trig = shrineObj.AddComponent<BoxCollider2D>();
            trig.isTrigger = true;
            trig.offset = new Vector2(0f, 1.1f);
            trig.size = new Vector2(1.4f, 2.2f);

            CheckpointShrine cp = shrineObj.AddComponent<CheckpointShrine>();
            SerializedObject so = new SerializedObject(cp);
            so.FindProperty("shrineTitle").stringValue = title;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void CreateCameraZone(Transform parent, string name, Vector3 pos, Vector2 size, float orthoSize, Vector3 camOffset)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            obj.transform.position = pos;
            BoxCollider2D box = obj.AddComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = size;

            CameraZoneTrigger trig = obj.AddComponent<CameraZoneTrigger>();
            SerializedObject so = new SerializedObject(trig);
            so.FindProperty("zoneOrthographicSize").floatValue = orthoSize;
            so.FindProperty("zoneCameraOffset").vector3Value = camOffset;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SpawnProportionalSlime(GameObject slimePrefab, string name, Vector3 pos, Material unlitMat)
        {
            GameObject s = (GameObject)PrefabUtility.InstantiatePrefab(slimePrefab);
            s.name = name;
            s.transform.position = pos;

            s.transform.localScale = new Vector3(2.4f, 2.5f, 1f);
            ApplyUnlitToRenderers(s, unlitMat, 9);
        }

        private static void SetArchTile(Tilemap map, Dictionary<string, Tile> tiles, string key, int x, int y)
        {
            if (tiles.TryGetValue(key, out Tile t))
                map.SetTile(new Vector3Int(x, y, 0), t);
        }

        private static void CreateSpriteQuad(Transform parent, string name, Sprite sp, Vector3 worldPos, int sortOrder, Material mat)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            obj.transform.position = worldPos;
            SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
            sr.sprite = sp;
            sr.sharedMaterial = mat;
            sr.sortingOrder = sortOrder;
        }

        private static void BuildOneWayLedge(Transform parent, Dictionary<string, Tile> tiles, int xMin, int xMax, float yTop, int groundLayer, Material mat)
        {
            GameObject ledgeRoot = new GameObject($"OneWayLedge_{xMin}_{xMax}");
            ledgeRoot.transform.SetParent(parent, false);

            for (int x = xMin; x <= xMax; x++)
            {
                string key = (x == xMin) ? "Tile_0_3" : (x == xMax ? "Tile_2_3" : "Tile_1_3");
                if (tiles.TryGetValue(key, out Tile t) && t.sprite != null)
                    CreateSpriteQuad(ledgeRoot.transform, key, t.sprite, new Vector3(x + 0.5f, yTop - 0.5f, 0f), 2, mat);
            }
            if (tiles.TryGetValue("Tile_3_3", out Tile brk) && brk.sprite != null)
                CreateSpriteQuad(ledgeRoot.transform, "RootBracket", brk.sprite, new Vector3(xMin + 0.45f, yTop - 0.85f, 0f), 1, mat);
            if (tiles.TryGetValue("Tile_5_4", out Tile lantern) && lantern.sprite != null)
                CreateSpriteQuad(ledgeRoot.transform, "HangingLantern", lantern.sprite, new Vector3(xMax + 0.25f, yTop - 0.90f, 0f), 1, mat);

            GameObject colObj = new GameObject("OneWayCollider");
            colObj.transform.SetParent(ledgeRoot.transform, false);
            colObj.layer = groundLayer;
            float width = (xMax - xMin + 1);
            colObj.transform.position = new Vector3(xMin + width * 0.5f, yTop - 0.06f, 0f);
            BoxCollider2D box = colObj.AddComponent<BoxCollider2D>();
            box.size = new Vector2(width - 0.06f, 0.12f);
            box.usedByEffector = true;
            PlatformEffector2D eff = colObj.AddComponent<PlatformEffector2D>();
            eff.useOneWay = true;
            eff.surfaceArc = 165f;
        }

        private static GameObject BuildHdUmariaPlayer(AnimatorController controller, Material unlitMat, Vector3 spawnPos)
        {
            GameObject player = new GameObject("Player");
            player.tag = "Player";
            player.transform.position = spawnPos;

            Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
            rb.gravityScale = 3f;
            rb.freezeRotation = true;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            CapsuleCollider2D col = player.AddComponent<CapsuleCollider2D>();
            col.direction = CapsuleDirection2D.Vertical;
            col.size = new Vector2(0.54f, 1.92f);
            col.offset = new Vector2(0f, 0.96f);

            player.AddComponent<PlayerMovement>();
            PlayerAttack attack = player.AddComponent<PlayerAttack>();
            UmariaSkillController skill = player.AddComponent<UmariaSkillController>();
            player.AddComponent<PlayerHealth>();

            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(player.transform, false);
            visual.transform.localPosition = Vector3.zero;

            SpriteRenderer sr = visual.AddComponent<SpriteRenderer>();
            Sprite[] idleSprites = LoadOrderedSprites(UmariaHdDir + "/Umaria_HD_Idle.png");
            if (idleSprites.Length > 0) sr.sprite = idleSprites[0];
            sr.sharedMaterial = unlitMat;
            sr.sortingOrder = 10;

            Animator anim = visual.AddComponent<Animator>();
            anim.runtimeAnimatorController = controller;
            visual.AddComponent<PlayerAnimationEvents>();

            GameObject vfxObj = new GameObject("AttackVFX");
            vfxObj.transform.SetParent(visual.transform, false);
            vfxObj.transform.localPosition = Vector3.zero;
            SpriteRenderer vfxSr = vfxObj.AddComponent<SpriteRenderer>();
            vfxSr.sharedMaterial = unlitMat;
            vfxSr.sortingOrder = 12;
            vfxSr.enabled = false;

            GameObject hitboxObj = new GameObject("SwordHitBox");
            hitboxObj.transform.SetParent(visual.transform, false);
            hitboxObj.transform.localPosition = new Vector3(0.95f, 0.90f, 0f);
            BoxCollider2D hbox = hitboxObj.AddComponent<BoxCollider2D>();
            hbox.isTrigger = true;
            hbox.size = new Vector2(1.45f, 1.60f);
            SwordHitbox swordHitbox = hitboxObj.AddComponent<SwordHitbox>();
            SerializedObject hbSo = new SerializedObject(swordHitbox);
            hbSo.FindProperty("autoFixLegacyBanditOffset").boolValue = false;
            hbSo.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject atkSo = new SerializedObject(attack);
            atkSo.FindProperty("swordHitbox").objectReferenceValue = swordHitbox;
            AssignSpriteArray(atkSo, "attackVfxFrames", LoadOrderedSprites(UmariaHdDir + "/Umaria_HD_Attack1_VFX.png"));
            AssignSpriteArray(atkSo, "attack2VfxFrames", LoadOrderedSprites(UmariaHdDir + "/Umaria_HD_Attack2_VFX.png"));
            AssignSpriteArray(atkSo, "attack3VfxFrames", LoadOrderedSprites(UmariaHdDir + "/Umaria_HD_Attack3_VFX.png"));
            atkSo.ApplyModifiedPropertiesWithoutUndo();

            Sprite orbSprite = AssetDatabase.LoadAssetAtPath<Sprite>(NatureOrbPath);
            if (orbSprite != null)
            {
                SerializedObject skillSo = new SerializedObject(skill);
                skillSo.FindProperty("orbSprite").objectReferenceValue = orbSprite;
                skillSo.FindProperty("spawnOffset").vector2Value = new Vector2(0.88f, 1.38f);
                skillSo.ApplyModifiedPropertiesWithoutUndo();
            }

            return player;
        }

        private static void SpawnWaterfall(Transform parent, string name, Sprite[] frames, Vector3 pos, Vector3 scale, int sortOrder, Material mat)
        {
            if (frames == null || frames.Length == 0) return;
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            obj.transform.position = pos;
            obj.transform.localScale = scale;
            SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
            sr.sprite = frames[0];
            sr.sharedMaterial = mat;
            sr.sortingOrder = sortOrder;
            AnimatedSpriteCycler cyc = obj.AddComponent<AnimatedSpriteCycler>();
            cyc.Configure(frames, 8f);
        }

        private static void CreateParallaxLayer(Transform parent, string name, string assetPath, int sortOrder, float px, float py, float scale, Vector3 pos, Material mat)
        {
            Sprite sp = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
            if (sp == null) return;
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            obj.transform.position = pos;
            obj.transform.localScale = new Vector3(scale, scale, 1f);
            SpriteRenderer sr = obj.AddComponent<SpriteRenderer>();
            sr.sprite = sp;
            sr.sharedMaterial = mat;
            sr.sortingOrder = sortOrder;

            ParallaxLayer pl = obj.AddComponent<ParallaxLayer>();
            SerializedObject so = new SerializedObject(pl);
            so.FindProperty("parallaxX").floatValue = px;
            so.FindProperty("parallaxY").floatValue = py;
            so.FindProperty("infiniteHorizontal").boolValue = true;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void ApplyUnlitToRenderers(GameObject root, Material unlitMat, int sortOrder)
        {
            foreach (SpriteRenderer sr in root.GetComponentsInChildren<SpriteRenderer>())
            {
                sr.sharedMaterial = unlitMat;
                sr.sortingOrder = sortOrder;
            }
        }

        private static void EnsureSceneInBuildSettings(string scenePath)
        {
            List<EditorBuildSettingsScene> list = EditorBuildSettings.scenes.ToList();
            if (!list.Any(s => s.path == scenePath))
            {
                list.Add(new EditorBuildSettingsScene(scenePath, true));
                EditorBuildSettings.scenes = list.ToArray();
            }
        }

        private static void ConfigureSingleSprite(string assetPath, float ppu)
        {
            TextureImporter imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (imp == null) return;
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.filterMode = FilterMode.Point;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.mipmapEnabled = false;
            imp.spritePixelsPerUnit = ppu;
            imp.SaveAndReimport();
        }

        private static void SliceHorizontalStrip(string assetPath, int cellW, int cellH, int count, Vector2 pivot, float ppu)
        {
            TextureImporter imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (imp == null) return;
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Multiple;
            imp.filterMode = FilterMode.Point;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.mipmapEnabled = false;
            imp.spritePixelsPerUnit = ppu;

            SpriteDataProviderFactories factory = new SpriteDataProviderFactories();
            factory.Init();
            ISpriteEditorDataProvider provider = factory.GetSpriteEditorDataProviderFromObject(imp);
            if (provider != null)
            {
                provider.InitSpriteEditorDataProvider();
                string baseName = Path.GetFileNameWithoutExtension(assetPath);
                SpriteRect[] rects = new SpriteRect[count];
                for (int i = 0; i < count; i++)
                {
                    rects[i] = new SpriteRect
                    {
                        name = $"{baseName}_{i}",
                        spriteID = GUID.Generate(),
                        rect = new Rect(i * cellW, 0, cellW, cellH),
                        alignment = SpriteAlignment.Custom,
                        pivot = pivot
                    };
                }
                provider.SetSpriteRects(rects);
                provider.Apply();
            }
            imp.SaveAndReimport();
        }

        private static void SliceGridTileset(string assetPath, int cellW, int cellH, int cols, int rows, float ppu)
        {
            TextureImporter imp = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (imp == null) return;
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Multiple;
            imp.filterMode = FilterMode.Point;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.mipmapEnabled = false;
            imp.spritePixelsPerUnit = ppu;

            SpriteDataProviderFactories factory = new SpriteDataProviderFactories();
            factory.Init();
            ISpriteEditorDataProvider provider = factory.GetSpriteEditorDataProviderFromObject(imp);
            if (provider != null)
            {
                provider.InitSpriteEditorDataProvider();
                List<SpriteRect> rects = new List<SpriteRect>(cols * rows);
                int imgH = rows * cellH;
                for (int r = 0; r < rows; r++)
                {
                    for (int c = 0; c < cols; c++)
                    {
                        rects.Add(new SpriteRect
                        {
                            name = $"Tile_{c}_{r}",
                            spriteID = GUID.Generate(),
                            rect = new Rect(c * cellW, imgH - (r + 1) * cellH, cellW, cellH),
                            alignment = SpriteAlignment.Center,
                            pivot = new Vector2(0.5f, 0.5f)
                        });
                    }
                }
                provider.SetSpriteRects(rects.ToArray());
                provider.Apply();
            }
            imp.SaveAndReimport();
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

        private static AnimationClip CreateOrUpdateClip(string pngPath, string clipPath, float fps, bool loop, bool addAttackEvents)
        {
            Sprite[] sprites = LoadOrderedSprites(pngPath);
            if (sprites.Length == 0) return null;

            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
            bool isNew = clip == null;
            if (isNew) clip = new AnimationClip();

            clip.frameRate = fps;
            EditorCurveBinding binding = new EditorCurveBinding { type = typeof(SpriteRenderer), path = "", propertyName = "m_Sprite" };
            ObjectReferenceKeyframe[] keys = new ObjectReferenceKeyframe[sprites.Length];
            for (int i = 0; i < sprites.Length; i++)
                keys[i] = new ObjectReferenceKeyframe { time = i / fps, value = sprites[i] };

            AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
            AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            settings.stopTime = sprites.Length / fps;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            if (addAttackEvents)
            {
                AnimationUtility.SetAnimationEvents(clip, new[]
                {
                    new AnimationEvent { time = 2f / fps, functionName = "AnimationHitboxStart" },
                    new AnimationEvent { time = 4f / fps, functionName = "AnimationHitboxEnd" }
                });
            }

            if (isNew) AssetDatabase.CreateAsset(clip, clipPath);
            else EditorUtility.SetDirty(clip);
            return clip;
        }

        private static void AssignSpriteArray(SerializedObject so, string propName, Sprite[] sprites)
        {
            if (sprites == null || sprites.Length == 0) return;
            SerializedProperty prop = so.FindProperty(propName);
            if (prop == null) return;
            prop.arraySize = sprites.Length;
            for (int i = 0; i < sprites.Length; i++)
                prop.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i];
        }

        private static void EnsureParam(AnimatorController c, string name, AnimatorControllerParameterType type)
        {
            if (!c.parameters.Any(p => p.name == name)) c.AddParameter(name, type);
        }

        private static AnimatorState AddState(AnimatorStateMachine sm, string name, AnimationClip clip, Vector3 pos)
        {
            AnimatorState st = sm.AddState(name, pos);
            st.motion = clip;
            return st;
        }

        private static AnimatorStateTransition Instant(AnimatorState from, AnimatorState to)
        {
            AnimatorStateTransition t = from.AddTransition(to);
            t.hasExitTime = false;
            t.duration = 0f;
            return t;
        }

        private static void WireCombo(AnimatorStateMachine sm, AnimatorState atk, AnimatorState idle, int step)
        {
            var anyToAtk = sm.AddAnyStateTransition(atk);
            anyToAtk.hasExitTime = false;
            anyToAtk.duration = 0f;
            anyToAtk.canTransitionToSelf = true;
            anyToAtk.AddCondition(AnimatorConditionMode.If, 0, "Attack");
            anyToAtk.AddCondition(AnimatorConditionMode.Equals, step, "ComboStep");

            var back = atk.AddTransition(idle);
            back.hasExitTime = true;
            back.exitTime = 0.98f;
            back.duration = 0f;
        }
    }
}
#endif
