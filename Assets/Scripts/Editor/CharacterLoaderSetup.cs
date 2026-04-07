#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CharacterLoaderSetup : EditorWindow
{
    [MenuItem("Tools/Character Loader/Setup Scene", false, 10)]
    public static void SetupScene()
    {
        if (!EditorUtility.DisplayDialog(
            "Character Loader Setup",
            "This will create the following in your scene:\n\n" +
            "• SpawnPoint (empty transform)\n" +
            "• CharacterManager (with script)\n" +
            "• Canvas + Panel + CharacterUIManager\n" +
            "• EventSystem (if missing)\n\n" +
            "Continue?",
            "Create", "Cancel"))
        {
            return;
        }

        GameObject spawnPoint = new GameObject("SpawnPoint");
        spawnPoint.transform.position = Vector3.zero;
        Undo.RegisterCreatedObjectUndo(spawnPoint, "Create SpawnPoint");

        GameObject managerObj = new GameObject("CharacterManager");
        CharacterManager manager = managerObj.AddComponent<CharacterManager>();
        manager.spawnPoint = spawnPoint.transform;
        Undo.RegisterCreatedObjectUndo(managerObj, "Create CharacterManager");

        GameObject canvasObj = new GameObject("CharacterUI_Canvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();
        Undo.RegisterCreatedObjectUndo(canvasObj, "Create Canvas");

        GameObject panelObj = new GameObject("ButtonPanel");
        panelObj.transform.SetParent(canvasObj.transform, false);

        RectTransform panelRect = panelObj.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0f, 0.5f);
        panelRect.anchorMax = new Vector2(0f, 0.5f);
        panelRect.pivot = new Vector2(0f, 0.5f);
        panelRect.anchoredPosition = new Vector2(20f, 0f);
        panelRect.sizeDelta = new Vector2(220f, 400f);

        Image panelImage = panelObj.AddComponent<Image>();
        panelImage.color = new Color(0f, 0f, 0f, 0.5f);

        VerticalLayoutGroup layout = panelObj.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 10f;
        layout.padding = new RectOffset(10, 10, 10, 10);
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlHeight = false;
        layout.childControlWidth = true;
        layout.childForceExpandHeight = false;
        layout.childForceExpandWidth = true;

        TextAsset json = Resources.Load<TextAsset>("characters");
        if (json != null)
        {
            CharacterDatabase db = JsonUtility.FromJson<CharacterDatabase>(json.text);
            foreach (CharacterData character in db.characters)
            {
                CreateCharacterButton(panelObj.transform, manager, character);
            }
        }
        else
        {
            Debug.LogWarning("[CharacterLoaderSetup] characters.json not found — no buttons created.");
        }

        if (Object.FindObjectOfType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
            Undo.RegisterCreatedObjectUndo(eventSystem, "Create EventSystem");
        }

        Selection.activeGameObject = managerObj;

        Debug.Log("[CharacterLoaderSetup] ✅ Scene setup complete! " +
                  "Assign your RuntimeAnimatorController to the CharacterManager component.");

        EditorUtility.DisplayDialog(
            "Setup Complete!",
            "Scene hierarchy created successfully.\n\n" +
            "NEXT STEP: Select the 'CharacterManager' object and assign " +
            "your shared Animator Controller in the Inspector.",
            "Got it");
    }

    private static void CreateCharacterButton(Transform parent, CharacterManager manager, CharacterData data)
    {
        GameObject btnObj = new GameObject("Btn_" + data.id);
        btnObj.transform.SetParent(parent, false);

        RectTransform btnRect = btnObj.AddComponent<RectTransform>();
        btnRect.sizeDelta = new Vector2(200f, 40f);

        Image btnImage = btnObj.AddComponent<Image>();
        btnImage.color = new Color(0.2f, 0.6f, 1f, 1f);

        Button btn = btnObj.AddComponent<Button>();
        ColorBlock colors = btn.colors;
        colors.highlightedColor = new Color(0.3f, 0.7f, 1f, 1f);
        colors.pressedColor = new Color(0.1f, 0.4f, 0.8f, 1f);
        btn.colors = colors;

        GameObject labelObj = new GameObject("Label");
        labelObj.transform.SetParent(btnObj.transform, false);

        RectTransform labelRect = labelObj.AddComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        Text label = labelObj.AddComponent<Text>();
        label.text = data.name;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Color.white;
        label.fontSize = 16;
        label.font = Resources.GetBuiltinResource<Font>("LegacySRuntime.ttf");
        if (label.font == null)
            label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");

        string charId = data.id;
        UnityEditor.Events.UnityEventTools.AddStringPersistentListener(
            btn.onClick,
            manager.LoadCharacter,
            charId
        );

        Undo.RegisterCreatedObjectUndo(btnObj, "Create Button " + data.id);
    }


    [MenuItem("Tools/Character Loader/Create Placeholder Prefabs", false, 20)]
    public static void CreatePlaceholderPrefabs()
    {
        TextAsset json = Resources.Load<TextAsset>("characters");
        if (json == null)
        {
            EditorUtility.DisplayDialog("Error", "characters.json not found in Resources!", "OK");
            return;
        }

        CharacterDatabase db = JsonUtility.FromJson<CharacterDatabase>(json.text);
        int created = 0;

        foreach (CharacterData character in db.characters)
        {
            string prefabPath = "Assets/Resources/" + character.prefab_path + ".prefab";

            if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath) != null)
            {
                Debug.Log($"[Placeholder] Skipped '{character.id}' — prefab already exists at {prefabPath}");
                continue;
            }

            string dir = System.IO.Path.GetDirectoryName(prefabPath);
            if (!AssetDatabase.IsValidFolder(dir))
            {
                System.IO.Directory.CreateDirectory(dir);
                AssetDatabase.Refresh();
            }

            GameObject placeholder = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            placeholder.name = character.name;

            Renderer rend = placeholder.GetComponent<Renderer>();
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = Random.ColorHSV(0f, 1f, 0.5f, 1f, 0.7f, 1f);

            mat.SetFloat("_Mode", 2); // Fade mode
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;

            rend.material = mat;

            string matPath = "Assets/Resources/Characters/" + character.id + "_mat.mat";
            AssetDatabase.CreateAsset(mat, matPath);

            placeholder.AddComponent<Animator>();

            PrefabUtility.SaveAsPrefabAsset(placeholder, prefabPath);
            Object.DestroyImmediate(placeholder);

            Debug.Log($"[Placeholder] Created placeholder prefab: {prefabPath}");
            created++;
        }

        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog(
            "Placeholder Prefabs",
            $"Created {created} placeholder prefab(s).\n\n" +
            "Replace these with your actual Humanoid FBX prefabs later.",
            "OK");
    }


    [MenuItem("Tools/Character Loader/Validate Setup", false, 30)]
    public static void ValidateSetup()
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        bool allGood = true;

        TextAsset json = Resources.Load<TextAsset>("characters");
        if (json == null)
        {
            sb.AppendLine("❌ characters.json NOT found in Resources.");
            allGood = false;
        }
        else
        {
            sb.AppendLine("✅ characters.json found.");
            CharacterDatabase db = JsonUtility.FromJson<CharacterDatabase>(json.text);
            sb.AppendLine($"   └─ {db.characters.Length} character(s) defined.\n");

            foreach (CharacterData c in db.characters)
            {
                GameObject prefab = Resources.Load<GameObject>(c.prefab_path);
                if (prefab == null)
                {
                    sb.AppendLine($"❌ Prefab MISSING for '{c.id}' at Resources/{c.prefab_path}");
                    allGood = false;
                }
                else
                {
                    Animator anim = prefab.GetComponent<Animator>();
                    string animStatus = anim != null ? "has Animator" : "NO Animator ⚠️";
                    sb.AppendLine($"✅ Prefab found for '{c.id}' ({animStatus})");
                }
            }
        }

        sb.AppendLine();
        CharacterManager mgr = Object.FindObjectOfType<CharacterManager>();
        if (mgr == null)
        {
            sb.AppendLine("❌ No CharacterManager found in scene.");
            allGood = false;
        }
        else
        {
            sb.AppendLine("✅ CharacterManager found in scene.");
            if (mgr.spawnPoint == null)
            {
                sb.AppendLine("   ❌ SpawnPoint not assigned!");
                allGood = false;
            }
            else
            {
                sb.AppendLine("   ✅ SpawnPoint assigned.");
            }

            if (mgr.animatorController == null)
            {
                sb.AppendLine("   ❌ AnimatorController not assigned!");
                allGood = false;
            }
            else
            {
                sb.AppendLine("   ✅ AnimatorController assigned.");
            }
        }

        sb.AppendLine();
        sb.AppendLine(allGood ? "🎉 Everything looks good!" : "⚠️ Some issues need attention.");

        EditorUtility.DisplayDialog("Validation Report", sb.ToString(), "OK");
    }
}
#endif
