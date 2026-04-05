using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public interface ILoader<Key, Value>
{
    Dictionary<Key, Value> MakeDict();
}

public class DataManager
{
    private int _totalLoadCount = 0;
    private int _loadedCount = 0;
    private Action _onLoadComplete;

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

    public bool IsLoaded => _totalLoadCount > 0 && _loadedCount >= _totalLoadCount;

    public void Init()
    {
        // 동기 방식 (소규모 데이터용, Addressables 미사용 시 fallback)
    }

    public void InitAsync(Action onComplete = null)
    {
        _onLoadComplete = onComplete;
        _loadedCount = 0;
        _totalLoadCount = 0;

        // Chapter 1에서 여기에 LoadJsonAsync 호출 추가
        // 예:
        // _totalLoadCount = 11;
        // LoadJsonAsync<TileDataLoader, string, TileData>("TileData", (dict) => TileDict = dict);
        // LoadJsonAsync<SkillDataLoader, string, SkillData>("SkillData", (dict) => SkillDict = dict);
        // ...

        // 현재 로드할 데이터가 없으므로 즉시 완료
        if (_totalLoadCount == 0)
            onComplete?.Invoke();
    }

    private void LoadJsonAsync<Loader, Key, Value>(string key, Action<Dictionary<Key, Value>> onLoaded)
        where Loader : ILoader<Key, Value>
    {
        var handle = Addressables.LoadAssetAsync<TextAsset>(key);
        handle.Completed += (op) =>
        {
            if (op.Status == AsyncOperationStatus.Succeeded && op.Result != null)
            {
                Loader loader = JsonConvert.DeserializeObject<Loader>(op.Result.text);
                Dictionary<Key, Value> dict = loader.MakeDict();
                onLoaded?.Invoke(dict);
            }
            else
            {
                Debug.LogError($"[DataManager] Failed to load JSON: {key}");
                onLoaded?.Invoke(new Dictionary<Key, Value>());
            }

            _loadedCount++;
            if (_loadedCount >= _totalLoadCount)
                _onLoadComplete?.Invoke();
        };
    }

    // 동기 로드 (fallback / 에디터 테스트용)
    public Dictionary<Key, Value> LoadJsonSync<Loader, Key, Value>(TextAsset textAsset)
        where Loader : ILoader<Key, Value>
    {
        if (textAsset == null)
            return new Dictionary<Key, Value>();

        Loader loader = JsonConvert.DeserializeObject<Loader>(textAsset.text);
        return loader.MakeDict();
    }

    public void Clear()
    {
        _loadedCount = 0;
        _totalLoadCount = 0;
        _onLoadComplete = null;
    }
}
