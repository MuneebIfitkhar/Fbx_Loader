using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class CharacterUIManager : MonoBehaviour
{
    [Header("References")]
    public CharacterManager characterManager;

    public Transform buttonContainer;

    [Header("Button Prefab")]
    public GameObject buttonPrefab;

    void Start()
    {
        TextAsset json = Resources.Load<TextAsset>("characters");
        if (json == null)
        {
            Debug.LogError("[CharacterUIManager] characters.json not found in Resources!");
            return;
        }

        CharacterDatabase db = JsonUtility.FromJson<CharacterDatabase>(json.text);

        foreach (CharacterData character in db.characters)
        {
            CreateButton(character);
        }
    }

    private void CreateButton(CharacterData data)
    {
        if (buttonPrefab == null)
        {
            Debug.LogError("[CharacterUIManager] Button prefab is not assigned!");
            return;
        }

        GameObject btnObj = Instantiate(buttonPrefab, buttonContainer);

        TextMeshProUGUI tmpLabel = btnObj.GetComponentInChildren<TextMeshProUGUI>();
        if (tmpLabel != null)
        {
            tmpLabel.text = data.name;
        }
        else
        {
            Text legacyLabel = btnObj.GetComponentInChildren<Text>();
            if (legacyLabel != null)
                legacyLabel.text = data.name;
        }

        Button btn = btnObj.GetComponent<Button>();
        if (btn != null)
        {
            string charId = data.id; 
            btn.onClick.AddListener(() =>
            {
                characterManager.LoadCharacter(charId);
            });
        }
    }
}
