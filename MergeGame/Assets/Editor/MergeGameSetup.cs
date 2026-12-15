using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// 스프라이트·물리 재질·프리팹·게임 씬을 Unity API로 만들어 연결한다.
/// 메뉴: MergeGame > Setup Scene &amp; Prefabs. 여러 번 실행해도 결과가 같다.
/// </summary>
public static class MergeGameSetup
{
    const string ArtDir = "Assets/Art";
    const string PrefabDir = "Assets/Prefabs";
    const string SceneDir = "Assets/Scenes";
    const string DataDir = "Assets/Data";

    const string CirclePath = ArtDir + "/Circle.png";
    const string GlowPath = ArtDir + "/Glow.png";
    const string SquarePath = ArtDir + "/Square.png";
    const string BlockPath = ArtDir + "/Block.png";
    const string MaterialTablePath = DataDir + "/MaterialTable.asset";
    const string MaterialPath = ArtDir + "/Piece.physicsMaterial2D";
    const string PiecePrefabPath = PrefabDir + "/Piece.prefab";
    const string ContainerPrefabPath = PrefabDir + "/Container.prefab";
    const string ScenePath = SceneDir + "/MergeGame.unity";
    const string TemplateScenePath = SceneDir + "/SampleScene.unity";

    [MenuItem("MergeGame/Setup Scene & Prefabs")]
    public static void Setup()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogError("MergeGame setup: Play 모드에서는 실행할 수 없습니다.");
            return;
        }
        // 씬을 Single 모드로 다시 열기 전에 저장하지 않은 변경을 확인한다.
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        EnsureFolder(ArtDir);
        EnsureFolder(PrefabDir);
        EnsureFolder(DataDir);

        var circle = CreateSprite(CirclePath, 128, 128, FilterMode.Bilinear, CirclePixels);
        var glow = CreateSprite(GlowPath, 128, 128, FilterMode.Bilinear, GlowPixels);
        var square = CreateSprite(SquarePath, 4, 4, FilterMode.Point, (x, y, s) => new Color32(255, 255, 255, 255));
        var block = CreateSprite(BlockPath, 64, 64, FilterMode.Bilinear, BlockPixels);
        var material = CreatePhysicsMaterial();

        CreateMaterialTable();
        CreatePiecePrefab(block, glow, material);
        CreateContainerPrefab(square, material);
        AssetDatabase.SaveAssets();

        CreateScene();

        AssetDatabase.SaveAssets();
        Debug.Log("MergeGame setup complete: " + ScenePath);
    }

    // ---------- 에셋 ----------

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        AssetDatabase.CreateFolder(Path.GetDirectoryName(path).Replace('\\', '/'), Path.GetFileName(path));
    }

    delegate Color32 PixelFn(int x, int y, int size);

    static Sprite CreateSprite(string path, int size, float pixelsPerUnit, FilterMode filter, PixelFn pixel)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
            pixels[y * size + x] = pixel(x, y, size);
        tex.SetPixels32(pixels);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);

        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = pixelsPerUnit;
        importer.filterMode = filter;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();

        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    /// <summary>지름 1유닛 원. 가장자리 1px 안티앨리어싱, 안쪽 테두리는 살짝 어둡게.</summary>
    static Color32 CirclePixels(int x, int y, int size)
    {
        float r = size * 0.5f;
        float dx = x + 0.5f - r, dy = y + 0.5f - r;
        float d = Mathf.Sqrt(dx * dx + dy * dy);
        float alpha = Mathf.Clamp01(r - d);
        byte shade = d > r - 4f ? (byte)225 : (byte)255;
        return new Color32(shade, shade, shade, (byte)(alpha * 255));
    }

    /// <summary>중심에서 바깥으로 부드럽게 사라지는 흰 빛. 색은 SpriteRenderer.color로 입힌다.</summary>
    static Color32 GlowPixels(int x, int y, int size)
    {
        float r = size * 0.5f;
        float dx = x + 0.5f - r, dy = y + 0.5f - r;
        float t = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy) / r);
        // 0.6 안쪽은 불투명, 바깥 가장자리까지 smoothstep으로 사라진다.
        float u = Mathf.InverseLerp(0.6f, 1f, t);
        float alpha = 1f - u * u * (3f - 2f * u);
        return new Color32(255, 255, 255, (byte)(alpha * 255));
    }

    /// <summary>1유닛 정사각형 블록. 가장자리 테두리를 살짝 어둡게 해 쌓인 블록이 구분되게 한다.</summary>
    static Color32 BlockPixels(int x, int y, int size)
    {
        int edge = Mathf.Min(Mathf.Min(x, y), Mathf.Min(size - 1 - x, size - 1 - y));
        byte shade = edge < 3 ? (byte)170 : edge < 5 ? (byte)215 : (byte)255;
        return new Color32(shade, shade, shade, 255);
    }

    // ---------- 자재 데이터 (docs/game-design.md 3장) ----------

    static readonly (string file, string name, float weight, float limit, bool unlimited, string hex)[] Materials =
    {
        ("Wood",    "나무",      1f,  10f, false, "#C69C6D"),
        ("Stone",   "돌",        2f,  20f, false, "#9EA3A8"),
        ("Cement",  "시멘트",    4f,  40f, false, "#D8D2C2"),
        ("Iron",    "철",        8f,  80f, false, "#5F6B78"),
        ("Alloy",   "특수 합금", 16f,  0f, true,  "#6FD3E0"),
    };

    static void CreateMaterialTable()
    {
        var list = new MaterialData[Materials.Length];
        for (int i = 0; i < Materials.Length; i++)
        {
            var m = Materials[i];
            string path = $"{DataDir}/{m.file}.asset";
            var data = AssetDatabase.LoadAssetAtPath<MaterialData>(path);
            if (data == null)
            {
                data = ScriptableObject.CreateInstance<MaterialData>();
                AssetDatabase.CreateAsset(data, path);
            }
            data.materialName = m.name;
            data.grade = i + 1;
            data.weight = m.weight;
            data.loadLimit = m.limit;
            data.isUnlimited = m.unlimited;
            ColorUtility.TryParseHtmlString(m.hex, out data.color);
            list[i] = data;
        }
        for (int i = 0; i < list.Length; i++)
        {
            list[i].mergeResult = i + 1 < list.Length ? list[i + 1] : null;
            EditorUtility.SetDirty(list[i]);
        }

        var table = AssetDatabase.LoadAssetAtPath<MaterialTable>(MaterialTablePath);
        if (table == null)
        {
            table = ScriptableObject.CreateInstance<MaterialTable>();
            AssetDatabase.CreateAsset(table, MaterialTablePath);
        }
        table.materials = list;
        EditorUtility.SetDirty(table);
    }

    static PhysicsMaterial2D CreatePhysicsMaterial()
    {
        var mat = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>(MaterialPath);
        if (mat == null)
        {
            mat = new PhysicsMaterial2D("Piece");
            AssetDatabase.CreateAsset(mat, MaterialPath);
        }
        mat.friction = 0.2f;
        mat.bounciness = 0.05f;
        EditorUtility.SetDirty(mat);
        return mat;
    }

    // ---------- 프리팹 ----------

    static void CreatePiecePrefab(Sprite block, Sprite glow, PhysicsMaterial2D material)
    {
        var root = new GameObject("Piece");
        var sr = root.AddComponent<SpriteRenderer>();
        sr.sprite = block;

        var col = root.AddComponent<BoxCollider2D>();
        col.size = Vector2.one; // 스프라이트 1유닛 기준, 스케일로 크기 결정
        col.sharedMaterial = material;

        var body = root.AddComponent<Rigidbody2D>();
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;

        var glowGo = new GameObject("WarningGlow");
        glowGo.transform.SetParent(root.transform, false);
        var glowSr = glowGo.AddComponent<SpriteRenderer>();
        glowSr.sprite = glow;
        glowSr.color = GameConfig.WarningColor;
        glowGo.transform.localScale = Vector3.one * GameConfig.WarningGlowScale;
        glowGo.SetActive(false);

        var piece = root.AddComponent<Piece>();
        var so = new SerializedObject(piece);
        so.FindProperty("warningGlow").objectReferenceValue = glowSr;
        so.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.SaveAsPrefabAsset(root, PiecePrefabPath);
        Object.DestroyImmediate(root);
    }

    static void CreateContainerPrefab(Sprite square, PhysicsMaterial2D material)
    {
        var root = new GameObject("Container");
        float hw = GameConfig.ContainerHalfWidth;
        float t = GameConfig.WallThickness;
        float height = GameConfig.WallTopY - GameConfig.FloorY;
        float midY = GameConfig.FloorY + height * 0.5f;

        CreateBlock(root.transform, square, material, "Floor", new Vector2(0f, GameConfig.FloorY - t * 0.5f), new Vector2(hw * 2f + t * 2f, t), GameConfig.WallColor, true);
        CreateBlock(root.transform, square, material, "WallLeft", new Vector2(-hw - t * 0.5f, midY), new Vector2(t, height), GameConfig.WallColor, true);
        CreateBlock(root.transform, square, material, "WallRight", new Vector2(hw + t * 0.5f, midY), new Vector2(t, height), GameConfig.WallColor, true);
        CreateBlock(root.transform, square, material, "Background", new Vector2(0f, midY), new Vector2(hw * 2f, height), GameConfig.ContainerColor, false, -10);
        CreateBlock(root.transform, square, material, "LimitLine", new Vector2(0f, GameConfig.LimitLineY), new Vector2(hw * 2f, 0.04f), GameConfig.LimitLineColor, false, 50);

        PrefabUtility.SaveAsPrefabAsset(root, ContainerPrefabPath);
        Object.DestroyImmediate(root);
    }

    static void CreateBlock(Transform parent, Sprite square, PhysicsMaterial2D material, string name, Vector2 pos, Vector2 size, Color color, bool solid, int order = 0)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = new Vector3(size.x, size.y, 1f);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = square;
        sr.color = color;
        sr.sortingOrder = order;
        if (solid) go.AddComponent<BoxCollider2D>().sharedMaterial = material;
    }

    // ---------- 씬 ----------

    static void CreateScene()
    {
        // 카메라(URP 설정)와 Global Light 2D는 기존 템플릿 씬에서 가져온다.
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) == null)
        {
            if (!AssetDatabase.CopyAsset(TemplateScenePath, ScenePath))
            {
                Debug.LogError("MergeGame setup: 템플릿 씬 복사 실패 " + TemplateScenePath);
                return;
            }
        }

        var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        // OpenScene(Single)이 사용하지 않는 에셋을 언로드하므로, 참조할 에셋은 씬을 연 뒤에 읽는다.
        var piecePrefab = AssetDatabase.LoadAssetAtPath<Piece>(PiecePrefabPath);
        var containerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(ContainerPrefabPath);
        var block = AssetDatabase.LoadAssetAtPath<Sprite>(BlockPath);
        var materialTable = AssetDatabase.LoadAssetAtPath<MaterialTable>(MaterialTablePath);

        var cam = Object.FindFirstObjectByType<Camera>();
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = GameConfig.BackgroundColor;
        }

        var game = Object.FindFirstObjectByType<GameManager>();
        if (game == null) game = new GameObject("Game").AddComponent<GameManager>();
        var so = new SerializedObject(game);
        so.FindProperty("piecePrefab").objectReferenceValue = piecePrefab;
        so.FindProperty("blockSprite").objectReferenceValue = block;
        so.FindProperty("materialTable").objectReferenceValue = materialTable;
        so.ApplyModifiedPropertiesWithoutUndo();

        foreach (var root in scene.GetRootGameObjects())
            if (root.name == "Container") Object.DestroyImmediate(root);
        PrefabUtility.InstantiatePrefab(containerPrefab, scene);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        // 빌드 0번 = 게임 씬. 템플릿 씬은 더 쓰지 않으므로 지운다.
        var buildScenes = new System.Collections.Generic.List<EditorBuildSettingsScene> { new EditorBuildSettingsScene(ScenePath, true) };
        foreach (var s in EditorBuildSettings.scenes)
            if (s.path != ScenePath && s.path != TemplateScenePath) buildScenes.Add(s);
        EditorBuildSettings.scenes = buildScenes.ToArray();
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(TemplateScenePath) != null)
            AssetDatabase.DeleteAsset(TemplateScenePath);
    }
}
