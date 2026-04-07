using System;

[System.Serializable]
public class CharacterData
{
    public string id;
    public string name;
    public string prefab_path;
    public bool humanoid;
}

[System.Serializable]
public class CharacterDatabase
{
    public string task;
    public string description;
    public CharacterData[] characters;
}
