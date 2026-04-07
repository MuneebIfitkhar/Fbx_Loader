using UnityEngine;
using System.Collections;
using UnityEngine.UI;


public class CharacterManager : MonoBehaviour
{
    [Header("Spawn Settings")]
    public Transform spawnPoint;

    public GameObject initialCharacter;

    [Header("Animation")]
    public RuntimeAnimatorController animatorController;

    [Header("Transition")]
    public float fadeDuration = 0.3f;

    private GameObject currentCharacter;
    private Animator currentAnimator;
    private CharacterDatabase database;

    public Button remyLoader;
    public Button mariaLoader;
    public Button pinkyLoader;


    void Start()
    {
        TextAsset json = Resources.Load<TextAsset>("characters");
        if (json == null)
        {
            Debug.LogError("[CharacterManager] characters.json not found in Resources folder!");
            return;
        }

        database = JsonUtility.FromJson<CharacterDatabase>(json.text);
        Debug.Log($"[CharacterManager] Loaded {database.characters.Length} character(s) from database.");

        if (initialCharacter != null)
        {
            currentCharacter = initialCharacter;
            currentAnimator = currentCharacter.GetComponent<Animator>();
            Debug.Log("[CharacterManager] Initial character registered: " + initialCharacter.name);
        }
    if(remyLoader != null)
    {
        remyLoader.onClick.AddListener(()=>{
            LoadCharacter("Remy");   
        });
    }

    if(mariaLoader != null){
        mariaLoader.onClick.AddListener(()=>{
            LoadCharacter("Maria");   
        });
    }
    if(pinkyLoader != null)
    {
        pinkyLoader.onClick.AddListener(()=>{
            LoadCharacter("Pinky");   
        });
    }         

    }

 
    public void LoadCharacter(string id)
    {
        if (database == null)
        {
            Debug.LogError("[CharacterManager] Database not loaded yet.");
            return;
        }

        CharacterData data = System.Array.Find(database.characters, c => c.id == id);
        if (data == null)
        {
            Debug.LogError("[CharacterManager] Character ID not found: " + id);
            return;
        }

        GameObject prefab = Resources.Load<GameObject>(data.prefab_path);
        if (prefab == null)
        {
            Debug.LogError("[CharacterManager] Prefab not found at path: " + data.prefab_path);
            return;
        }

        StartCoroutine(SwapCharacter(prefab));
    }

   

    private IEnumerator SwapCharacter(GameObject prefab)
    {
        
        AnimatorStateInfo state = new AnimatorStateInfo();
        float normalizedTime = 0f;

        if (currentAnimator != null)
        {
            state = currentAnimator.GetCurrentAnimatorStateInfo(0);
            normalizedTime = state.normalizedTime;
        }

        if (currentCharacter != null)
        {
            SkinnedMeshRenderer[] renderers = currentCharacter.GetComponentsInChildren<SkinnedMeshRenderer>();
            float t = 0f;
            while (t < fadeDuration)
            {
                t += Time.deltaTime;
                float alpha = Mathf.Lerp(1f, 0f, t / fadeDuration);
                SetAlpha(renderers, alpha);
                yield return null;
            }

            Destroy(currentCharacter);
        }

        currentCharacter = Instantiate(prefab, spawnPoint.position, spawnPoint.rotation);

        currentAnimator = currentCharacter.GetComponent<Animator>();
        if (currentAnimator == null)
            currentAnimator = currentCharacter.AddComponent<Animator>();

        currentAnimator.runtimeAnimatorController = animatorController;

        if (state.fullPathHash != 0)
            currentAnimator.Play(state.fullPathHash, 0, normalizedTime % 1f);

        SkinnedMeshRenderer[] newRenderers = currentCharacter.GetComponentsInChildren<SkinnedMeshRenderer>();
        SetAlpha(newRenderers, 0f);

        float t2 = 0f;
        while (t2 < fadeDuration)
        {
            t2 += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, t2 / fadeDuration);
            SetAlpha(newRenderers, alpha);
            yield return null;
        }
    }

    private void SetAlpha(SkinnedMeshRenderer[] renderers, float alpha)
    {
        foreach (var r in renderers)
        {
            foreach (var mat in r.materials)
            {
                if (mat.HasProperty("_Color"))
                {
                    Color c = mat.color;
                    c.a = alpha;
                    mat.color = c;
                }
            }
        }
    }
}
