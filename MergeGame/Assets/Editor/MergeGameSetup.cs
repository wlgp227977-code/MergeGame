using System.Collections.Generic;
using System.IO;
using UnityEditor.U2D.Sprites;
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
    const string OldGlowPath = ArtDir + "/Glow.png"; // 경계선 경고 빛 (#20에서 제거)
    const string SquarePath = ArtDir + "/Square.png";
    const string BlockPath = ArtDir + "/Block.png";
    const string PlatformArtPath = ArtDir + "/Platform.png"; // 토대 이미지 (#42)
    const string UIBoardArtPath = ArtDir + "/UIBoard.png"; // 점수판 뒤 나무 판 (#66)
    const float UIBoardBorder = 40f; // 나무 판 모서리(모따기+외곽선) 픽셀: 늘려도 이 테두리는 그대로
    const string ParchmentArtPath = ArtDir + "/Parchment.png"; // BEST 표시선 라벨 뒤 양피지 (#66)
    static readonly Vector4 ParchmentBorder = new Vector4(80f, 60f, 80f, 60f); // 왼·아래·오른·위 픽셀: 말린 양 끝과 가장자리 얼룩은 늘리지 않는다
    const string TitleBackgroundArtPath = ArtDir + "/TitleBackground.png"; // 시작화면 배경 하늘·구름·언덕
    const string TitleLogoArtPath = ArtDir + "/TitleLogo.png";             // 시작화면 제목 간판
    const string TitleButtonArtPath = ArtDir + "/TitleButton.png";         // 시작화면 나무 버튼 (글자 없음)
    const float TitleButtonBorder = 26f; // 버튼 나무 틀과 못이 들어 있는 테두리 픽셀: 늘려도 그대로
    const string MaterialTablePath = DataDir + "/MaterialTable.asset";
    const string MaterialPath = ArtDir + "/Piece.physicsMaterial2D";
    const string PiecePrefabPath = PrefabDir + "/Piece.prefab";
    const string FoundationPrefabPath = PrefabDir + "/Foundation.prefab";
    const string OldContainerPrefabPath = PrefabDir + "/Container.prefab";
    const string ScenePath = SceneDir + "/MergeGame.unity";
    const string TitleScenePath = SceneDir + "/Title.unity"; // 시작화면 (#76)
    const string TemplateScenePath = SceneDir + "/SampleScene.unity";
    const string TitleBgmPath = "Assets/Audio/BGM/City 04.ogg";                     // 시작화면 배경음악 (#87)
    const string GameBgmPath = "Assets/Audio/BGM/CHIPTUNE_Loop_Minstrel_Dance.wav"; // 게임화면 배경음악 (#87)
    const string SfxDir = "Assets/Audio/SFX"; // 효과음 (#89)
    static readonly (string field, string path)[] SfxClips =
    {
        ("hover", SfxDir + "/hover.wav"),
        ("click", SfxDir + "/click.wav"),
        ("drop", SfxDir + "/drop_01.wav"),
        ("gameOver", SfxDir + "/gameover.wav"),
        ("merge", SfxDir + "/bop.wav"), // 머지 (#91)
    };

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
        var square = CreateSprite(SquarePath, 4, 4, FilterMode.Point, (x, y, s) => new Color32(255, 255, 255, 255));
        var block = CreateSprite(BlockPath, 64, 64, FilterMode.Bilinear, BlockPixels);
        var cracks = new Sprite[3];
        for (int stage = 1; stage <= 3; stage++)
        {
            int s = stage;
            cracks[stage - 1] = CreateSprite($"{ArtDir}/Crack{stage}.png", 64, 64, FilterMode.Bilinear, (x, y, size) => CrackPixels(x, y, size, s));
        }
        var material = CreatePhysicsMaterial();

        CreateMaterialTable();
        CreatePiecePrefab(block, cracks, material);
        var platform = ImportArt(PlatformArtPath, 1024, new Vector2(0.5f, 1f - GameConfig.PlatformSurface));
        CreateFoundationPrefab(square, platform, material);
        ImportArt(UIBoardArtPath, 1024, new Vector2(0.5f, 0.5f), Vector4.one * UIBoardBorder);
        ImportArt(ParchmentArtPath, 1024, new Vector2(0.5f, 0.5f), ParchmentBorder);
        ImportTitleArt();
        ImportBgm();
        AssetDatabase.SaveAssets();

        CreateScene();
        CreateTitleScene();

        // 벽이 있던 이전 컨테이너 프리팹은 씬에서 토대로 바꾼 뒤에 지운다.
        if (AssetDatabase.LoadAssetAtPath<GameObject>(OldContainerPrefabPath) != null)
            AssetDatabase.DeleteAsset(OldContainerPrefabPath);

        // 경계선 경고 빛 스프라이트는 프리팹에서 빠진 뒤에 지운다.
        if (AssetDatabase.LoadAssetAtPath<Sprite>(OldGlowPath) != null)
            AssetDatabase.DeleteAsset(OldGlowPath);

        AssetDatabase.SaveAssets();
        Debug.Log("MergeGame setup complete: " + ScenePath);
    }

    /// <summary>시작화면 씬만 다시 만든다 (#76). 전체 셋업 없이 쓸 수 있다.</summary>
    [MenuItem("MergeGame/Setup Title Scene")]
    public static void SetupTitleScene()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogError("MergeGame setup: Play 모드에서는 실행할 수 없습니다.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        ImportTitleArt();
        ImportBgm();
        AssetDatabase.SaveAssets();
        CreateTitleScene();
        AssetDatabase.SaveAssets();
        Debug.Log("MergeGame title scene setup complete: " + TitleScenePath);
    }

    /// <summary>
    /// 배경음악 (#87)만 임포트 설정을 맞추고 시작화면·게임 씬에 연결한다.
    /// 전체 셋업처럼 프리팹·자재 데이터를 새로 만들지 않는다.
    /// </summary>
    [MenuItem("MergeGame/Setup BGM")]
    public static void SetupBgm()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogError("MergeGame setup: Play 모드에서는 실행할 수 없습니다.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        ImportBgm();
        AssetDatabase.SaveAssets();

        foreach (var (scenePath, clipPath) in new[] { (TitleScenePath, TitleBgmPath), (ScenePath, GameBgmPath) })
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) == null) continue;
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            AttachBgm(clipPath);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
        AssetDatabase.SaveAssets();
        Debug.Log("MergeGame BGM setup complete");
    }

    /// <summary>효과음 (#89)만 시작화면·게임 씬에 연결한다. 전체 셋업처럼 프리팹·자재 데이터를 새로 만들지 않는다.</summary>
    [MenuItem("MergeGame/Setup SFX")]
    public static void SetupSfx()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogError("MergeGame setup: Play 모드에서는 실행할 수 없습니다.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        foreach (var scenePath in new[] { TitleScenePath, ScenePath })
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) == null) continue;
            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            AttachSfx();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
        AssetDatabase.SaveAssets();
        Debug.Log("MergeGame SFX setup complete");
    }

    /// <summary>
    /// 메뉴 그림(시작화면 세 장)만 다시 임포트하고 시작화면·게임 씬의 ESC 메뉴에 연결한다.
    /// 전체 셋업처럼 프리팹·자재 데이터를 새로 만들지 않는다.
    /// </summary>
    [MenuItem("MergeGame/Setup Menu Art")]
    public static void SetupMenuArt()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogError("MergeGame setup: Play 모드에서는 실행할 수 없습니다.");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        ImportTitleArt();
        AssetDatabase.SaveAssets();
        CreateTitleScene();

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null)
        {
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var game = Object.FindFirstObjectByType<GameManager>();
            if (game != null)
            {
                var so = new SerializedObject(game);
                so.FindProperty("menuButtonSprite").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>(TitleButtonArtPath);
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }
        }
        AssetDatabase.SaveAssets();
        Debug.Log("MergeGame menu art setup complete");
    }

    /// <summary>시작화면 그림 세 장을 임포트한다. 배경은 화면 꽉 차게, 버튼은 Sliced로 늘려 쓴다.</summary>
    static void ImportTitleArt()
    {
        ImportArt(TitleBackgroundArtPath, 2048, new Vector2(0.5f, 0.5f));
        ImportArt(TitleLogoArtPath, 2048, new Vector2(0.5f, 0.5f));
        ImportArt(TitleButtonArtPath, 1024, new Vector2(0.5f, 0.5f), Vector4.one * TitleButtonBorder);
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

    /// <summary>1유닛 정사각형 블록. 가장자리 테두리를 살짝 어둡게 해 쌓인 블록이 구분되게 한다.</summary>
    static Color32 BlockPixels(int x, int y, int size)
    {
        int edge = Mathf.Min(Mathf.Min(x, y), Mathf.Min(size - 1 - x, size - 1 - y));
        byte shade = edge < 3 ? (byte)170 : edge < 5 ? (byte)215 : (byte)255;
        return new Color32(shade, shade, shade, 255);
    }

    // 균열 선분 (0~1 좌표). 단계가 오를수록 선이 더해진다: 1단계 0~1번, 2단계 0~3번, 3단계 전부.
    static readonly (Vector2 a, Vector2 b)[] CrackSegments =
    {
        (new Vector2(0.50f, 1.00f), new Vector2(0.42f, 0.70f)),
        (new Vector2(0.42f, 0.70f), new Vector2(0.55f, 0.48f)),
        (new Vector2(0.55f, 0.48f), new Vector2(0.38f, 0.22f)),
        (new Vector2(0.42f, 0.70f), new Vector2(0.15f, 0.62f)),
        (new Vector2(0.38f, 0.22f), new Vector2(0.45f, 0.00f)),
        (new Vector2(0.55f, 0.48f), new Vector2(0.88f, 0.40f)),
        (new Vector2(0.88f, 0.40f), new Vector2(1.00f, 0.15f)),
        (new Vector2(0.15f, 0.62f), new Vector2(0.00f, 0.80f)),
        (new Vector2(0.38f, 0.22f), new Vector2(0.10f, 0.12f)),
    };

    static Color32 CrackPixels(int x, int y, int size, int stage)
    {
        int count = stage == 1 ? 2 : stage == 2 ? 5 : CrackSegments.Length;
        float width = 0.012f + 0.008f * stage; // 단계가 오를수록 굵어진다
        var p = new Vector2((x + 0.5f) / size, (y + 0.5f) / size);
        float d = float.MaxValue;
        for (int i = 0; i < count; i++) d = Mathf.Min(d, DistanceToSegment(p, CrackSegments[i].a, CrackSegments[i].b));
        float alpha = Mathf.Clamp01((width - d) * size + 0.5f);
        var c = (Color32)GameConfig.CrackColor;
        c.a = (byte)(alpha * c.a);
        return c;
    }

    static float DistanceToSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
        return Vector2.Distance(p, a + ab * t);
    }

    // ---------- 그려 둔 이미지 (#42) ----------

    /// <summary>
    /// 그려 둔 PNG를 스프라이트로 임포트한다. 원본 파일은 건드리지 않는다.
    /// 투명한 여백을 빼고 불투명한 부분(알파 200 이상)만 스프라이트로 잘라 쓰고, 큰 원본은 maxSize로 줄여 압축한다.
    /// pivot은 잘라 낸 영역 기준 비율 (0..1). 파일이 없으면 null.
    /// </summary>
    static Sprite ImportArt(string path, int maxSize, Vector2 pivot, Vector4? border = null)
    {
        if (!File.Exists(path))
        {
            Debug.LogWarning("MergeGame setup: 이미지 없음 " + path);
            return null;
        }

        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple; // 잘라 낸 영역 하나
        importer.filterMode = FilterMode.Bilinear;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.maxTextureSize = maxSize;
        importer.textureCompression = TextureImporterCompression.Compressed;
        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteMeshType = SpriteMeshType.FullRect; // Sliced로 늘려 그리기 위해
        importer.SetTextureSettings(settings);

        Rect rect = OpaqueBounds(path);
        importer.spritePixelsPerUnit = rect.width; // 잘라 낸 폭 = 1유닛 (그릴 때 크기를 다시 지정한다)

        var factory = new SpriteDataProviderFactories();
        factory.Init();
        var provider = factory.GetSpriteEditorDataProviderFromObject(importer);
        provider.InitSpriteEditorDataProvider();
        var old = provider.GetSpriteRects();
        var spriteRect = new SpriteRect
        {
            name = Path.GetFileNameWithoutExtension(path),
            rect = rect,
            alignment = SpriteAlignment.Custom,
            pivot = pivot,
            border = border ?? Vector4.one, // Sliced로 늘려 그린다 (기본은 가장자리 1px만 고정)
            spriteID = old.Length > 0 ? old[0].spriteID : GUID.Generate(), // 다시 실행해도 같은 스프라이트 ID
        };
        provider.SetSpriteRects(new[] { spriteRect });
        var names = provider.GetDataProvider<ISpriteNameFileIdDataProvider>();
        names?.SetNameFileIdPairs(new List<SpriteNameFileIdPair> { new SpriteNameFileIdPair(spriteRect.name, spriteRect.spriteID) });
        provider.Apply();
        importer.SaveAndReimport();

        foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(path))
            if (asset is Sprite sprite) return sprite;
        return null;
    }

    /// <summary>원본 PNG에서 알파 200 이상인 픽셀을 감싸는 사각형 (픽셀, 왼쪽 아래 원점).</summary>
    static Rect OpaqueBounds(string path)
    {
        var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        tex.LoadImage(File.ReadAllBytes(path));
        int w = tex.width, h = tex.height;
        var px = tex.GetPixels32();
        Object.DestroyImmediate(tex);

        int x0 = w, x1 = -1, y0 = h, y1 = -1;
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            if (px[y * w + x].a < 200) continue;
            if (x < x0) x0 = x;
            if (x > x1) x1 = x;
            if (y < y0) y0 = y;
            if (y > y1) y1 = y;
        }
        return x1 < 0 ? new Rect(0, 0, w, h) : new Rect(x0, y0, x1 - x0 + 1, y1 - y0 + 1);
    }

    // ---------- 자재 데이터 (docs/game-design.md 3장) ----------

    // art: 블록 이미지 파일 (Assets/Art). 색(hex)은 이미지가 없을 때 블록 색, 파괴 파편 색으로 쓴다.
    static readonly (string file, string name, float weight, float limit, bool unlimited, string hex, string art)[] Materials =
    {
        ("Wood",    "나무",      1f,  10f, false, "#C69C6D", "wooden block.png"),
        ("Stone",   "돌",        2f,  20f, false, "#9EA3A8", "stone block.png"),
        ("Brick",   "벽돌",      4f,  40f, false, "#C8582E", "brick block.png"), // 돌과 시멘트 사이 (#153)
        ("Cement",  "시멘트",    8f,  80f, false, "#D8D2C2", "cement block.png"),
        ("Iron",    "철",       16f, 160f, false, "#5F6B78", "iron block.png"),
        ("Alloy",   "특수 합금", 32f,  0f, true,  "#6FD3E0", "Special metal block.png"),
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
            data.sprite = ImportArt($"{ArtDir}/{m.art}", 512, new Vector2(0.5f, 0.5f));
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

    static void CreatePiecePrefab(Sprite block, Sprite[] cracks, PhysicsMaterial2D material)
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

        var crackGo = new GameObject("Crack");
        crackGo.transform.SetParent(root.transform, false);
        var crackSr = crackGo.AddComponent<SpriteRenderer>();
        crackSr.sprite = cracks[0];
        crackGo.SetActive(false);

        var piece = root.AddComponent<Piece>();
        var so = new SerializedObject(piece);
        so.FindProperty("crackOverlay").objectReferenceValue = crackSr;
        var stages = so.FindProperty("crackStages");
        stages.arraySize = cracks.Length;
        for (int i = 0; i < cracks.Length; i++) stages.GetArrayElementAtIndex(i).objectReferenceValue = cracks[i];
        so.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.SaveAsPrefabAsset(root, PiecePrefabPath);
        Object.DestroyImmediate(root);
    }

    /// <summary>
    /// 넓은 토대 하나 (벽 없음). 토대 밖으로 밀려난 블록은 아래로 떨어진다.
    /// 토대 이미지가 있으면(#42) 충돌은 Slab 그대로 두고, 이미지를 토대 폭에 맞춰 원래 비율로 블록 뒤에 그린다.
    /// 이미지의 윗면 선(PlatformSurface)이 토대 윗면에 오고, 풀은 그 위로 블록 뒤에 보인다.
    /// </summary>
    static void CreateFoundationPrefab(Sprite square, Sprite platform, PhysicsMaterial2D material)
    {
        var root = new GameObject("Foundation");
        float hw = GameConfig.FoundationHalfWidth;
        float t = GameConfig.FoundationThickness;

        CreateBlock(root.transform, square, material, "Slab", new Vector2(0f, GameConfig.FoundationTopY - t * 0.5f), new Vector2(hw * 2f, t), GameConfig.FoundationColor, true);

        if (platform != null)
        {
            root.transform.Find("Slab").GetComponent<SpriteRenderer>().enabled = false; // 충돌만 남긴다

            var look = new GameObject("Platform");
            look.transform.SetParent(root.transform, false);
            look.transform.localPosition = new Vector2(0f, GameConfig.FoundationTopY);
            var sr = look.AddComponent<SpriteRenderer>();
            sr.sprite = platform;
            sr.drawMode = SpriteDrawMode.Sliced;
            float width = hw * 2f;
            sr.size = new Vector2(width, width * platform.rect.height / platform.rect.width);
            sr.sortingOrder = -1; // 블록 뒤
        }

        PrefabUtility.SaveAsPrefabAsset(root, FoundationPrefabPath);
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
        var foundationPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(FoundationPrefabPath);
        var block = AssetDatabase.LoadAssetAtPath<Sprite>(BlockPath);
        var materialTable = AssetDatabase.LoadAssetAtPath<MaterialTable>(MaterialTablePath);
        var uiBoard = AssetDatabase.LoadAssetAtPath<Sprite>(UIBoardArtPath);
        var parchment = AssetDatabase.LoadAssetAtPath<Sprite>(ParchmentArtPath);

        var cam = Object.FindFirstObjectByType<Camera>();
        if (cam != null)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = GameConfig.SkyTopColor; // 실행 중에는 SkyBackground가 하늘 그라데이션을 깐다
        }

        var game = Object.FindFirstObjectByType<GameManager>();
        if (game == null) game = new GameObject("Game").AddComponent<GameManager>();
        var so = new SerializedObject(game);
        so.FindProperty("piecePrefab").objectReferenceValue = piecePrefab;
        so.FindProperty("blockSprite").objectReferenceValue = block;
        so.FindProperty("materialTable").objectReferenceValue = materialTable;
        so.FindProperty("uiBoardSprite").objectReferenceValue = uiBoard;
        so.FindProperty("parchmentSprite").objectReferenceValue = parchment;
        so.FindProperty("menuButtonSprite").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>(TitleButtonArtPath);
        so.ApplyModifiedPropertiesWithoutUndo();

        foreach (var root in scene.GetRootGameObjects())
            if (root.name == "Container" || root.name == "Foundation") Object.DestroyImmediate(root);
        PrefabUtility.InstantiatePrefab(foundationPrefab, scene);
        AttachBgm(GameBgmPath);
        AttachSfx();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        UpdateBuildScenes();
        // 템플릿 씬은 더 쓰지 않으므로 지운다.
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(TemplateScenePath) != null)
            AssetDatabase.DeleteAsset(TemplateScenePath);
    }

    /// <summary>시작화면 씬 (#76): 카메라와 TitleScreen만 둔다. 화면은 TitleScreen이 실행 중에 만든다.</summary>
    static void CreateTitleScene()
    {
        var scene = AssetDatabase.LoadAssetAtPath<SceneAsset>(TitleScenePath) != null
            ? EditorSceneManager.OpenScene(TitleScenePath, OpenSceneMode.Single)
            : EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var cam = Object.FindFirstObjectByType<Camera>();
        if (cam == null)
        {
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(0f, 0f, -10f);
            cam = camGo.AddComponent<Camera>();
        }
        cam.orthographic = true;
        cam.clearFlags = CameraClearFlags.SolidColor;

        var title = Object.FindFirstObjectByType<TitleScreen>();
        if (title == null) title = new GameObject("TitleScreen").AddComponent<TitleScreen>();

        // OpenScene(Single)이 사용하지 않는 에셋을 언로드하므로, 참조할 에셋은 씬을 연 뒤에 읽는다.
        var so = new SerializedObject(title);
        so.FindProperty("backgroundSprite").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>(TitleBackgroundArtPath);
        so.FindProperty("logoSprite").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>(TitleLogoArtPath);
        so.FindProperty("buttonSprite").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>(TitleButtonArtPath);
        so.ApplyModifiedPropertiesWithoutUndo();
        AttachBgm(TitleBgmPath);
        AttachSfx();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, TitleScenePath);
        UpdateBuildScenes();
    }

    // ---------- 배경음악 (#87) ----------

    /// <summary>
    /// 배경음악 임포트 설정: 긴 곡을 통째로 풀어 메모리에 올리지 않도록 스트리밍으로 읽는다.
    /// </summary>
    static void ImportBgm()
    {
        foreach (var path in new[] { TitleBgmPath, GameBgmPath })
        {
            if (!(AssetImporter.GetAtPath(path) is AudioImporter importer))
            {
                Debug.LogWarning("MergeGame setup: 배경음악이 없습니다 " + path);
                continue;
            }
            var settings = importer.defaultSampleSettings;
            if (settings.loadType == AudioClipLoadType.Streaming && settings.compressionFormat == AudioCompressionFormat.Vorbis) continue;
            settings.loadType = AudioClipLoadType.Streaming;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.quality = 0.7f;
            importer.defaultSampleSettings = settings;
            importer.SaveAndReimport();
        }
    }

    /// <summary>
    /// 열려 있는 씬에 "BGM" 오브젝트(BgmPlayer)를 두고 곡을 연결한다. 씬을 연 뒤에 불러야 한다.
    /// 소리를 들으려면 씬에 AudioListener가 하나 있어야 하므로 카메라에 붙여 둔다 (#93).
    /// </summary>
    static void AttachBgm(string clipPath)
    {
        EnsureAudioListener();
        var player = Object.FindFirstObjectByType<BgmPlayer>();
        if (player == null) player = new GameObject("BGM").AddComponent<BgmPlayer>();
        var so = new SerializedObject(player);
        so.FindProperty("clip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>(clipPath);
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    /// <summary>열려 있는 씬에 AudioListener가 없으면 카메라에 하나 붙인다 (#93). 여러 개면 카메라 것 하나만 남긴다.</summary>
    static void EnsureAudioListener()
    {
        var cam = Object.FindFirstObjectByType<Camera>();
        if (cam == null)
        {
            Debug.LogWarning("MergeGame setup: 카메라가 없어 AudioListener를 붙이지 못했습니다.");
            return;
        }
        if (cam.GetComponent<AudioListener>() == null) cam.gameObject.AddComponent<AudioListener>();
        foreach (var listener in Object.FindObjectsByType<AudioListener>(FindObjectsSortMode.None))
            if (listener.gameObject != cam.gameObject) Object.DestroyImmediate(listener);
    }

    /// <summary>열려 있는 씬에 "SFX" 오브젝트(Sfx)를 두고 효과음을 연결한다. 씬을 연 뒤에 불러야 한다.</summary>
    static void AttachSfx()
    {
        var sfx = Object.FindFirstObjectByType<Sfx>();
        if (sfx == null) sfx = new GameObject("SFX").AddComponent<Sfx>();
        var so = new SerializedObject(sfx);
        foreach (var (field, path) in SfxClips)
        {
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            if (clip == null) Debug.LogWarning("MergeGame setup: 효과음이 없습니다 " + path);
            so.FindProperty(field).objectReferenceValue = clip;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    /// <summary>빌드 순서: 0번 시작화면, 1번 게임 씬. 있는 씬만 넣고 다른 씬은 그 뒤에 둔다.</summary>
    static void UpdateBuildScenes()
    {
        var buildScenes = new List<EditorBuildSettingsScene>();
        foreach (var path in new[] { TitleScenePath, ScenePath })
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) != null) buildScenes.Add(new EditorBuildSettingsScene(path, true));
        foreach (var s in EditorBuildSettings.scenes)
            if (s.path != TitleScenePath && s.path != ScenePath && s.path != TemplateScenePath) buildScenes.Add(s);
        EditorBuildSettings.scenes = buildScenes.ToArray();
    }
}
