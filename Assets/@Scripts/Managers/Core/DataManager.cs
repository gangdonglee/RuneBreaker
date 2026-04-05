using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

public interface ILoader<Key, Value>
{
    Dictionary<Key, Value> MakeDict();
}

public class DataManager
{
    // Chapter 1에서 채워질 데이터 딕셔너리들
    // public Dictionary<string, TileData> TileDict { get; private set; }
    // public Dictionary<string, SpecialTileData> SpecialTileDict { get; private set; }
    // public Dictionary<string, StatusEffectData> StatusEffectDict { get; private set; }
    // public Dictionary<string, SkillData> SkillDict { get; private set; }
    // public Dictionary<string, RelicData> RelicDict { get; private set; }
    // public Dictionary<string, EnemyData> EnemyDict { get; private set; }
    // public Dictionary<string, BossData> BossDict { get; private set; }
    // public Dictionary<string, EventData> EventDict { get; private set; }
    // public Dictionary<string, RegionData> RegionDict { get; private set; }
    // public Dictionary<string, CharacterData> CharacterDict { get; private set; }
    // public Dictionary<string, StartingBonusData> StartingBonusDict { get; private set; }

    public void Init()
    {
        // Chapter 1에서 JSON 로드 구현
    }

    private Dictionary<Key, Value> LoadJson<Loader, Key, Value>(string path) where Loader : ILoader<Key, Value>
    {
        TextAsset textAsset = Resources.Load<TextAsset>($"Data/JsonData/{path}");
        if (textAsset == null)
        {
            Debug.LogError($"[DataManager] Failed to load JSON: {path}");
            return new Dictionary<Key, Value>();
        }

        Loader loader = JsonConvert.DeserializeObject<Loader>(textAsset.text);
        return loader.MakeDict();
    }

    public void Clear()
    {
    }
}
