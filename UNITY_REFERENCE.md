# Unity Engine Reference Guide

> 이 문서는 `reference/` 폴더의 두 프로젝트(**M2 - Pet/Wing/Synthesis** 및 **SlimeMaster**)를 분석하여 작성된 종합 레퍼런스입니다.
> 유니티 에이전트로서 질문에 답변할 때 이 문서를 기준으로 활용합니다.

---

## 1. 프로젝트 개요

### 1-1. M2 (Pet, Wing, Synthesis)
- **장르**: 2D MMORPG (멀티플레이어, 서버-클라이언트)
- **핵심 시스템**: 펫(Pet), 날개(Wing), 합성(Synthesis), 코스메틱(Cosmetic) 시스템
- **네트워크**: Protobuf 기반 패킷 통신 + Web API (JWT 인증)
- **렌더링**: Spine 2D 애니메이션
- **경로**: `reference/14)_Pet,_Wing,_Synthesis/M2/Client/`

### 1-2. SlimeMaster
- **장르**: 2D 로그라이크 오토배틀러 (싱글플레이)
- **핵심 시스템**: 스킬 시스템, 장비 가챠, 웨이브 전투, 서포트 스킬
- **데이터**: JSON 기반 로컬 데이터, Newtonsoft.Json
- **렌더링**: 2D Sprite 기반
- **경로**: `reference/SlimeMaster/SlimeMaster/`

---

## 2. 아키텍처 패턴 (공통)

### 2-1. Manager 싱글톤 패턴
두 프로젝트 모두 `Managers` 싱글톤을 통해 모든 시스템에 접근합니다.

```csharp
// 공통 구조
public class Managers : MonoBehaviour
{
    static Managers s_instance;
    public static Managers Instance { get { Init(); return s_instance; } }

    // Core Managers
    static DataManager _data = new DataManager();
    static PoolManager _pool = new PoolManager();
    static ResourceManager _resource = new ResourceManager();
    static SceneManagerEx _scene = new SceneManagerEx();
    static SoundManager _sound = new SoundManager();
    static UIManager _ui = new UIManager();

    // Content Managers
    static GameManager _game = new GameManager();
    static ObjectManager _object = new ObjectManager();
    // ... 프로젝트별 추가 매니저
}
```

**M2 전용 매니저:**
- `CosmeticManager` - 코스메틱(펫/날개) 관리
- `InventoryManager` - 아이템/장비 인벤토리
- `MapManager` - 맵/이동 관리
- `SkillManager` - 스킬 관리
- `QuestManager` - 퀘스트 관리
- `CollectionManager` - 컬렉션 관리
- `NetworkManager` - 네트워크 통신
- `WebManager` - Web API 통신
- `AuthManager` - 인증 관리
- `EventManager` - 이벤트 시스템

**SlimeMaster 전용 매니저:**
- `TimeManager` - 게임 타이밍
- `AdsManager` - 광고
- `AchievementManager` - 업적
- `CoroutineManager` - 코루틴 관리

### 2-2. UI 바인딩 패턴
```csharp
// enum으로 UI 요소를 정의하고 자동 바인딩
private enum Buttons { Button_Close, Button_Equip }
private enum Texts { Text_Name, Text_Value }

protected override void Awake()
{
    base.Awake();
    BindButtons(typeof(Buttons));
    BindTexts(typeof(Texts));

    GetButton((int)Buttons.Button_Close).gameObject.BindEvent(OnClickClose);
}
```

### 2-3. UI 계층 구조
```
UI_Base (바인딩 시스템)
├── UI_Scene (씬 전체 UI)
│   ├── UI_GameScene
│   ├── UI_LobbyScene
│   └── UI_TitleScene
├── UI_Popup (모달 팝업, 스택 관리)
│   ├── UI_CosmeticPopup
│   ├── UI_InventoryPopup
│   └── ...
└── UI_SubItem (재사용 가능 슬롯)
    ├── UI_BaseCosmeticSlot
    ├── UI_InventoryCosmeticSlot
    └── UI_NormalCosmeticSlot
```

### 2-4. 데이터 구조 패턴
```csharp
// ILoader 인터페이스로 JSON -> Dictionary 변환
public interface ILoader<Key, Value>
{
    Dictionary<Key, Value> MakeDict();
}

// DataManager에서 일괄 로드
public class DataManager
{
    public Dictionary<int, CosmeticData> CosmeticDict { get; private set; }
    // ...
    public void Init()
    {
        CosmeticDict = LoadJson<CosmeticDataLoader, int, CosmeticData>("CosmeticData").MakeDict();
    }
}
```

---

## 3. M2 코스메틱 시스템 (Pet / Wing / Synthesis)

### 3-1. 데이터 모델

#### CosmeticData (기획 데이터 - JSON)
```csharp
public class CosmeticData : BaseData
{
    public string SkeletonDataName;       // Spine 애니메이션 에셋명
    public ECosmeticType Type;            // Pet 또는 Wing
    public ECosmeticGrade Grade;          // Common ~ Legendary
    public int MaxStack;
    public int MaxHpBonus;                // HP 보너스
    public int AttackBonus;               // 공격력 보너스
    public int DefenceBonus;              // 방어력 보너스
}
```

#### CosmeticInfo (서버 동기화 데이터 - Protobuf)
```csharp
public class CosmeticInfo
{
    public int TemplateId;
    public int Count;                     // 보유 수량
    public ECosmeticEquipState CosmeticEquipState; // 장착/해제 상태
}
```

#### Cosmetic (런타임 객체)
```csharp
public class Cosmetic
{
    public CosmeticInfo Info { get; private set; }
    public CosmeticData CosmeticData { get; private set; }
    public EOwningState OwningState { get; set; }  // Unowned / Owned
    public ECosmeticType CosmeticType => CosmeticData.Type;
}
```

### 3-2. Enum 정의
```csharp
public enum ECosmeticType { None = 0, Pet = 1, Wing = 2 }
public enum ECosmeticGrade { None, Common, Rare, Unique, Hero, Legendary }
public enum ECosmeticEquipState { Unequipped, Equipped }
public enum EOwningState { Unowned, Owned }
```

### 3-3. CosmeticManager (핵심 매니저)

```
경로: @Scripts/Managers/Contents/CosmeticManager.cs
```

#### 데이터 접근
| 메서드 | 설명 |
|--------|------|
| `AllCosmetics` | `Dictionary<int, Cosmetic>` 전체 코스메틱 |
| `AllWings` | Wing 타입 필터링 리스트 |
| `AllPets` | Pet 타입 필터링 리스트 |
| `GetCosmeticByTemplateId(int)` | TemplateId로 조회 |
| `GetCosmeticsByType(ECosmeticType)` | 타입별 필터 |
| `GetCosmeticsByGrade(type, grade)` | 타입+등급별 필터 |
| `GetCosmeticSynthesisInfoDicByType(type)` | 합성 가능 목록 (Count >= 1) |
| `GetCosmeticSynthesisInfoDicByGrade(type, grade)` | 등급별 합성 가능 목록 |
| `GetEquippedPet()` | 현재 장착된 펫 |
| `GetEquippedWing()` | 현재 장착된 날개 |

#### 서버 요청
| 메서드 | 패킷 | 설명 |
|--------|------|------|
| `ReqEquipCosmetic(int templateId)` | `C_EquipCosmetic` | 장착 요청 |
| `ReqUnEquipCosmetic(int templateId)` | `C_UnEquipCosmetic` | 해제 요청 |

#### 패킷 핸들러
| 핸들러 | 패킷 | 동작 |
|--------|------|------|
| `HandleEnterGame` | `S_EnterGame` | 전체 초기화: 모든 코스메틱 생성 → 서버 데이터 업데이트 → 외형 적용 |
| `HandleChangeCosmeticEquip` | `S_ChangeCosmeticEquip` | 장착 상태 변경 → 외형 갱신 → 이벤트 발행 |
| `HandleAddCosmetic` | `S_AddCosmetic` | 수량 증가 → 소유 상태 변경 → 이벤트 발행 |
| `HandleRemoveCosmetic` | `S_RemoveCosmetic` | 수량 감소 → 이벤트 발행 |
| `HandleSynthesisResultCosmetic` | `S_SynthesisResultCosmetic` | 합성 결과 팝업 표시 |
| `HandleDrawResultCosmetic` | `S_DrawResultCosmetic` | 뽑기 결과 팝업 표시 |

### 3-4. Pet 컨트롤러

```
경로: @Scripts/Controllers/Creature/Pet.cs
상속: BaseObject
```

```csharp
public class Pet : BaseObject
{
    private Hero _owner;
    [SerializeField] private float _dist = 1.5f;  // 주인과의 거리

    public void SetInfo(Hero owner)
    {
        _owner = owner;
        SetSpineAnimation(300, "SkeletonAnimation");
        ObjectState = EObjectState.Move;
        transform.position = Utils.GetRandomPosition(Managers.Map.Cell2World(_owner.CellPos), _dist);
    }

    public void Blink()  // 순간이동 시 재배치
    {
        transform.position = Utils.GetRandomPosition(Managers.Map.Cell2World(_owner.CellPos), _dist);
    }

    protected override void Update()
    {
        Vector3 dir = _owner.transform.position - transform.position;
        LookAtTarget(dir);
        float moveDist = _owner.MoveSpeed * Time.deltaTime;
        if (dir.magnitude < _dist) return;  // 거리 유지
        transform.position += dir.normalized * moveDist;  // 추격
    }
}
```

**동작 요약:**
- 주인(Hero)을 따라다니며 일정 거리(`_dist = 1.5f`) 유지
- Spine 2D 애니메이션 사용
- FSM 기반 AI (Idle/Move/Skill/Dead) - 현재 빈 구현
- 주인 Blink 시 함께 재배치

### 3-5. Wing 컨트롤러

```
경로: @Scripts/Controllers/Creature/Wing.cs
상속: BaseObject
```

```csharp
public class Wing : BaseObject
{
    private Hero _owner;

    public void SetInfo(Hero owner) { _owner = owner; }

    protected override void Update()
    {
        switch (_owner.ObjectState)
        {
            case EObjectState.Idle:
            case EObjectState.Move:
            case EObjectState.Skill:
                gameObject.SetActive(true);   // 활성 상태일 때 표시
                break;
            default:
                gameObject.SetActive(false);  // Dead 등에서는 숨김
                break;
        }
    }
}
```

**동작 요약:**
- 순수 시각적 컴포넌트 (별도 로직 없음)
- 주인의 상태에 따라 표시/숨김 전환
- Hero의 WingTransform에 부착

### 3-6. Hero에서의 코스메틱 통합

```csharp
// Hero.cs 내부
private Pet _pet;
private Wing _wing;

public void UpdateHeroPetObject()
{
    // 기존 펫 제거
    if (_pet != null) Managers.Resource.Destroy(_pet.gameObject);

    Cosmetic equippedPet = Managers.Cosmetic.GetEquippedPet();
    if (equippedPet == null) return;

    // 새 펫 생성 및 초기화
    GameObject go = Managers.Resource.Instantiate(equippedPet.CosmeticData.PrefabName, Managers.Object.PetRoot);
    _pet = go.GetComponent<Pet>();
    _pet.SetInfo(this);
}

public void UpdateHeroWingObject()
{
    if (_wing != null) Managers.Resource.Destroy(_wing.gameObject);

    Cosmetic equippedWing = Managers.Cosmetic.GetEquippedWing();
    if (equippedWing == null) return;

    GameObject go = Managers.Resource.Instantiate(equippedWing.CosmeticData.PrefabName, WingTransfrom);
    _wing = go.GetComponent<Wing>();
    _wing.SetInfo(this);
}
```

### 3-7. 합성(Synthesis) 시스템

#### 합성 규칙
| 규칙 | 값 |
|------|-----|
| 최소 재료 수 | 4개 |
| 최대 재료 수 | 12개 |
| 재료 수 조건 | **4의 배수** |
| 최대 등급 제한 | Legendary는 합성 불가 |
| 같은 등급 필수 | 같은 등급의 코스메틱만 합성 가능 |

#### 합성 플로우
```
1. UI_CosmeticPopup에서 Synthesis 탭 선택
2. 합성 재료 선택 (인벤토리 슬롯 클릭 → 재료 슬롯에 추가)
3. "자동 등록" 버튼 → 4의 배수로 자동 선택
4. CanSynthesis() 검증
5. C_ReqSynthesisCosmetic 패킷 전송 (재료 TemplateId 리스트)
6. 서버에서 S_SynthesisResultCosmetic 응답
7. UI_CosmeticSynthesisResultPopup으로 결과 표시
```

#### UI_CosmeticPopup 구조
```
┌─────────────────────────────────────┐
│  [Inven 탭] [Synthesis 탭]          │
│  [전체][일반][레어][유니크][영웅][전설] │
├─────────────────────────────────────┤
│  인벤토리 모드:                       │
│  ┌──┬──┬──┬──┐  ┌─────────────┐    │
│  │슬│슬│슬│슬│  │  상세 정보   │    │
│  │롯│롯│롯│롯│  │  Spine 미리보기│    │
│  └──┴──┴──┴──┘  │  스탯 정보   │    │
│                  │  [장착][해제] │    │
│                  └─────────────┘    │
├─────────────────────────────────────┤
│  합성 모드:                          │
│  보유 목록:     재료 슬롯 (최대 12):  │
│  ┌──┬──┬──┐   ┌──┬──┬──┬──┐       │
│  │  │  │  │   │  │  │  │  │       │
│  └──┴──┴──┘   │  │  │  │  │       │
│               └──┴──┴──┴──┘       │
│  [자동 등록]     [합성 실행]         │
└─────────────────────────────────────┘
```

### 3-8. 네트워크 패킷 (코스메틱 관련)

#### Client → Server
| 패킷 | 필드 | 용도 |
|------|------|------|
| `C_EquipCosmetic` | `TemplateId` | 코스메틱 장착 요청 |
| `C_UnEquipCosmetic` | `TemplateId` | 코스메틱 해제 요청 |
| `C_ReqSynthesisCosmetic` | `SynthesisMaterialTemplateIds[]` | 합성 요청 |

#### Server → Client
| 패킷 | 필드 | 용도 |
|------|------|------|
| `S_EnterGame` | `Cosmetics[]` (CosmeticInfo) | 게임 진입 시 전체 코스메틱 동기화 |
| `S_ChangeCosmeticEquip` | `TemplateId`, `CosmeticEquipState` | 장착 상태 변경 |
| `S_AddCosmetic` | `TemplateId`, `Count` | 코스메틱 획득 |
| `S_RemoveCosmetic` | `TemplateId`, `Count` | 코스메틱 소모 |
| `S_SynthesisResultCosmetic` | `TemplateIds[]` | 합성 결과 |
| `S_DrawResultCosmetic` | `TemplateIds[]` | 뽑기 결과 |

---

## 4. M2 프로젝트 구조

### 4-1. 컨트롤러 상속 구조
```
BaseObject (MonoBehaviour)
├── Creature
│   ├── Hero
│   │   └── MyHero (플레이어)
│   ├── Monster
│   └── Minion
├── Pet
├── Wing
├── Npc
├── Projectile
└── ...
```

### 4-2. BaseObject 핵심 속성
```csharp
public class BaseObject : MonoBehaviour
{
    // 네트워크
    public long ObjectId;
    public EGameObjectType ObjectType;

    // Spine 애니메이션
    public SkeletonAnimation SkeletonAnim;

    // 소켓 포지션
    public Vector3 CenterPos, FirePos, HeadPos, WingPos;
    public Transform WingTransfrom;

    // 상태
    public virtual EObjectState ObjectState { get; set; }  // Idle, Move, Skill, Dead
    public virtual PositionInfo PosInfo { get; set; }

    // AI FSM
    protected virtual IEnumerator CoUpdateAI();
    protected virtual void UpdateIdle();
    protected virtual void UpdateMove();
    protected virtual void UpdateSkill();
    protected virtual void UpdateDead();
}
```

### 4-3. Creature 핵심 기능
| 기능 | 메서드 | 설명 |
|------|--------|------|
| 초기화 | `SetInfo(int templateId)` | Spine 로드, HUD 생성 |
| 이동 | `FindPathToCellPos()` | A* 경로탐색 |
| 이동 | `MoveToCellPos()` | 셀 기반 이동 |
| 전투 | `IsEnemy(BaseObject)` | 적/아군 판별 |
| 전투 | `HandleSkillPacket(S_Skill)` | 스킬 실행 |
| 전투 | `ApplyEffect(S_ApplyEffect)` | 효과 적용 (버프/디버프) |
| 전투 | `RemoveEffect()` | 효과 제거 |
| UI | `UpdateHpBar()` | HP바 갱신 |
| 사망 | `OnDead()` | 사망 처리 |

### 4-4. MyHero (플레이어) 특화 기능
| 카테고리 | 기능 |
|----------|------|
| 입력 | 마우스 클릭/드래그, 오브젝트 선택, NPC 상호작용 |
| 이동 | 조이스틱, 목적지 이동, 커서 표시 |
| 전투 | 스킬 사용 (ReqUseSkill), 자동 전투 모드 |
| 레벨링 | 경험치 획득/레벨업, 스탯 연동 |
| 통화 | Gold, Dia 관리 |
| 네트워크 | C_Move 패킷 전송 (0.4초 간격) |

### 4-5. 이벤트 시스템
```csharp
public enum EEventType
{
    UpdateAutoMode,
    InventoryChanged,
    CurrencyChanged,
    StatChanged,
    QuestUpdated,
    CollectionUpdated,
    CosmeticChanaged,    // 코스메틱 변경 이벤트
    QuickSlotChanged,
    SkillUpDated,
    Dead
}

// 사용법
Managers.Event.AddEvent(EEventType.CosmeticChanaged, RefreshUI);
Managers.Event.TriggerEvent(EEventType.CosmeticChanaged);
Managers.Event.RemoveEvent(EEventType.CosmeticChanaged, RefreshUI);
```

---

## 5. SlimeMaster 프로젝트 구조

### 5-1. 컨트롤러 상속 구조
```
BaseController (MonoBehaviour)
├── CreatureController
│   ├── PlayerController
│   ├── MonsterController
│   ├── EliteController
│   └── BossController
├── ProjectileController
└── DropItemController
    ├── GemController
    ├── SoulController
    ├── PotionController
    ├── BombController
    └── MagnetController
```

### 5-2. 게임 데이터 구조 (GameManager.GameData)
```csharp
[Serializable]
public class GameData
{
    public int Level, UserLevel;
    public string UserName;
    public int Stamina, Gold, Dia;
    public int TotalGachaCount;
    public int MonsterKillCount;
    public List<Character> Characters;
    public List<Equipment> OwnedEquipments;
    public List<StageClearInfo> StageClearInfos;
    public Dictionary<int, MissionInfo> DicMission;
    // ... 더 많은 필드
}
```

### 5-3. 전투 시스템 (ContinueData)
```csharp
public class ContinueData
{
    public float Hp, MaxHp, Atk, Def, MoveSpeed;
    public float CriRate, CriDamage, DamageReduction;
    public int Level, KillCount, SoulCount;
    public int StageIndex, CurrentWaveIndex;
    public Dictionary<SkillType, int> SavedBattleSkill;  // 스킬 레벨
    public List<SupportSkillData> SupportSkillList;       // 서포트 스킬
}
```

### 5-4. 스킬 시스템
```
SkillBase (추상 클래스)
├── RepeatSkill (반복 발동)
│   ├── ArrowShot, ChainLightning, EgoSword
│   ├── EnergyBolt, FrozenHeart, Meteor
│   ├── PhotonStrike, PoisonField, Shuriken
│   └── StormBlade, WindCutter
└── SequenceSkill (순서 발동)
    ├── BasicAttack, Charging, CircleShot
    ├── ComboShot, Dash, SpinShot
    └── Move, SkillRange
```

#### SkillBook (스킬 관리)
| 기능 | 설명 |
|------|------|
| `AddSkill(SkillType, skillId)` | 프리팹 인스턴스화/컴포넌트 추가 |
| `LevelUpSkill(SkillType)` | 스킬 레벨업 |
| `AddSupportSkill(SupportSkillData)` | 서포트 스킬 (스탯 보너스) 적용 |
| `RecommendSkills()` | 레벨업 시 3개 스킬 추천 |
| `RecommendSupportkills()` | 서포트 스킬 가챠 (확률: Common 40%, Uncommon 40%, Rare 10%, Epic 7%, Legend 3%) |

### 5-5. 웨이브 시스템 (GameScene)
```
Init → LoadStage → StartWave(WaveData)
    ↓
타이머 카운트다운 (Update)
    ↓
30초 남음: 보상 스폰 (포션/자석/폭탄)
    ↓
타이머 종료: WaveEnd → 다음 웨이브 or 보스전
    ↓
보스 처치: OnBossDead → 결과 UI
```

### 5-6. 장비 시스템 (Equipment)
```csharp
public class Equipment
{
    public EquipmentData EquipmentData;
    public int Level;
    public int AttackBonus, MaxHpBonus;
    public bool IsEquipped, IsOwned;
    public bool IsEquipmentSynthesizable;

    public void LevelUp();                  // 레벨업 + 보너스 재계산
    public void ResetEquipLevel();          // 초기화 (골드/재료 반환)
}
```

**등급 체계:**
```
Common → Uncommon → Rare → Epic → Epic+1 → Epic+2
→ Legendary → Legendary+1 → Legendary+2
→ Myth → Myth+1 → Myth+2 → Myth+3
```

### 5-7. 스폰 시스템 (SpawningPools)
```csharp
IEnumerator CoUpdateSpawningPool()
{
    while (true)
    {
        if (ObjectManager.Monsters.Count < _maxMonsterCount)
        {
            // 90%: 첫 번째 몬스터 타입
            // 10%: 랜덤 다른 타입
            ObjectManager.Spawn<MonsterController>(spawnPos, templateId, prefabName);
        }
        yield return new WaitForSeconds(spawnInterval);
    }
}
```

### 5-8. ObjectManager (SlimeMaster)

| 메서드 | 설명 |
|--------|------|
| `Spawn<T>(pos, templateId, prefabName)` | 제네릭 오브젝트 스폰 |
| `Despawn<T>(obj)` | 오브젝트 디스폰 + 풀 반환 |
| `GetNearestMonsters(count, distance)` | 거리순 몬스터 |
| `GetMonsterWithinCamera(count)` | 카메라 내 몬스터 |
| `GetFindMonstersInFanShape(origin, forward, radius, angle)` | 부채꼴 범위 탐색 |
| `ShowDamageFont(pos, damage, heal, parent, isCrit)` | 데미지 폰트 |
| `KillAllMonsters()` | 전체 몬스터 처치 |

---

## 6. Core Manager 상세

### 6-1. ResourceManager
```csharp
// Addressables 기반 (M2 & SlimeMaster 공통)
public T Load<T>(string key);                              // 동기 로드 + 캐싱
public GameObject Instantiate(string key, Transform parent, bool pooling = false);
public void Destroy(GameObject go);                        // 풀링 지원 파괴
public void LoadAsync<T>(string key, Action<T> callback);  // 비동기 로드
public void LoadAllAsync<T>(string label, Action callback); // 라벨 전체 로드
```

### 6-2. PoolManager
```csharp
public GameObject Pop(GameObject prefab);   // 풀에서 꺼내기 (없으면 생성)
public void Push(GameObject go);            // 풀에 반환
public void CreatePool(GameObject original); // 풀 사전 생성
public void Clear();                        // 전체 풀 정리
```

### 6-3. UIManager
```csharp
public T ShowPopupUI<T>();           // 팝업 표시 (스택 관리)
public void ClosePopupUI(UI_Popup);  // 팝업 닫기
public void CloseAllPopupUI();       // 전체 팝업 닫기
public T ShowSceneUI<T>();           // 씬 UI 교체
public T MakeSubItem<T>(Transform);  // 서브아이템 생성
public T MakeWorldSpaceUI<T>();      // 월드 UI 생성
```

### 6-4. SoundManager
```csharp
public enum ESound { Bgm, SubBgm, Effect, Max }
// BGM/효과음 재생, 볼륨 조절
```

---

## 7. 핵심 상수 및 설정값

### M2 상수 (Define.cs)
| 상수 | 값 | 설명 |
|------|-----|------|
| `MAX_QUICKSLOT_COUNT` | 5 | 퀵슬롯 수 |
| `MAX_INVENTORY_COUNT` | 50 | 인벤토리 크기 |
| `WAREHOUSE_SLOT_COUNT` | 50 | 창고 크기 |
| `HERO_DEFAULT_MOVE_DEPTH` | 8 | 이동 깊이 |
| `MAX_LOBBY_HERO_COUNT` | 100 | 로비 캐릭터 수 |

### SlimeMaster 상수 (Define.cs)
| 상수 | 값 | 설명 |
|------|-----|------|
| `MAX_STAMINA` | - | 최대 스태미나 |
| `MAX_SKILL_LEVEL` | 6 | 스킬 최대 레벨 |
| `MAX_SKILL_COUNT` | 6 | 최대 스킬 수 |
| `STAGE_SOULDROP_RATE` | 5% | 소울 드롭 확률 |
| `MAPSIZE_REDUCTION_VALUE` | 0.9 | 맵 축소 비율 |
| `KNOCKBACK_TIME` | - | 넉백 시간 |
| `KNOCKBACK_SPEED` | - | 넉백 속도 |

### 코스메틱 합성 상수
| 상수 | 값 |
|------|-----|
| `MAX_SYNTHESIS_MATERIAL_COUNT` | 12 |
| `MAX_COSMETIC_GRADE` | Legendary |
| 최소 합성 재료 | 4개 (4의 배수) |

---

## 8. 레이어 및 정렬 설정 (M2)

### 레이어
```csharp
public enum ELayer
{
    Default = 0, TransparentFX = 1, IgnoreRaycast = 2,
    Water = 4, UI = 5,
    Hero = 6, Monster = 7, Boss = 8,
    Env = 9, Obstacle = 10, Projectile = 11
}
```

### Sorting Order
| 요소 | Order |
|------|-------|
| Spell Indicator | 200 |
| Hero / NPC / Monster / Boss | 300 |
| Projectile / Drop Item | 310 |
| Skill Effect | 315 |
| Damage Font | 410 |

---

## 9. 파일 경로 맵

### M2 프로젝트
```
Assets/@Scripts/
├── Contents/
│   ├── Collection/Collection.cs
│   ├── Cosmetic/Cosmetic.cs           ★ 코스메틱 데이터 모델
│   ├── Item/{Item, Equipment, Consumable, Collectible, SkillBook}.cs
│   ├── Passive/Passive.cs
│   ├── Quest/{Quest, QuestTask}.cs
│   └── Skill/{Skill, ActiveSkill, NormalSkill, ProjectileSkill, ...}.cs
├── Controllers/
│   ├── BaseObject.cs                   ★ 모든 오브젝트 베이스
│   ├── Creature/{Creature, Hero, MyHero, Monster, Minion, Pet, Wing}.cs
│   ├── Npc/{Npc, CommonInteraction, PortalInteraction, ...}.cs
│   └── {Projectile, CameraController, ...}.cs
├── Data/
│   ├── Data.Contents.cs                ★ 전체 데이터 클래스 정의
│   └── SO/{ConfigData, NpcData, RoomData, ...}.cs
├── Managers/
│   ├── Managers.cs                     ★ 싱글톤 허브
│   ├── Core/{DataManager, PoolManager, ResourceManager, ...}.cs
│   └── Contents/{GameManager, CosmeticManager, InventoryManager, ...}.cs
├── Packet/
│   ├── Generated/{Enum, Struct, Protocol}.cs   ★ Protobuf 자동 생성
│   ├── PacketHandler.cs                ★ 패킷 라우팅
│   └── Web/WebPacket.cs
├── Scenes/{BaseScene, GameScene, TitleScene, LoadingScene}.cs
├── UI/
│   ├── UI_Base.cs                      ★ UI 바인딩 베이스
│   ├── Popup/Cosmetic/{UI_CosmeticPopup, ...}.cs  ★ 코스메틱 UI
│   ├── SubItem/Cosmetic/{UI_BaseCosmeticSlot, ...}.cs
│   └── Scene/{UI_GameScene, UI_Joystick, ...}.cs
└── Utils/{Define, Extension, Utils}.cs
```

### SlimeMaster 프로젝트
```
Assets/@Scripts/
├── Contents/
│   ├── {Character, Equipment, Map, SpawningPools}.cs
│   └── Skill/{SkillBase, SkillBook, Repeat/*, Sequence/*}.cs
├── Controllers/
│   ├── BaseController.cs
│   ├── Creature/{CreatureController, PlayerController, MonsterController, ...}.cs
│   └── DropItem/{GemController, SoulController, ...}.cs
├── Data/Data.Contents.cs
├── Managers/
│   ├── Managers.cs
│   ├── Core/{DataManager, PoolManager, ResourceManager, UIManager, ...}.cs
│   └── Contents/{GameManager, ObjectManager, ...}.cs
├── Scenes/{BaseScene, GameScene, LobbyScene, TitleScene}.cs
├── UI/
│   ├── UI_Base.cs
│   ├── Popup/{UI_Popup, UI_EquipmentPopup, UI_MergePopup, ...}.cs
│   ├── Scene/{UI_GameScene, UI_LobbyScene, ...}.cs
│   └── SubItem/{UI_EquipItem, UI_SkillCardItem, ...}.cs
└── Utils/{Define, Extension, Util}.cs
```

---

## 10. 자주 사용되는 패턴 요약

### 패킷 처리 흐름 (M2)
```
1. 서버 패킷 수신 → PacketHandler.cs에서 라우팅
2. 해당 Manager의 Handle* 메서드 호출
3. 데이터 갱신
4. EventManager로 이벤트 발행
5. UI가 이벤트 수신하여 갱신
```

### 오브젝트 스폰 흐름 (공통)
```
1. ObjectManager.Spawn<T>(info)
2. ResourceManager.Instantiate(prefabName) → PoolManager 활용
3. SetInfo() 호출로 초기화
4. Dictionary에 등록
```

### UI 팝업 흐름 (공통)
```
1. Managers.UI.ShowPopupUI<T>() 호출
2. 프리팹 인스턴스화
3. Canvas sorting order 설정
4. 팝업 스택에 push
5. SetInfo() 호출
6. ClosePopupUI()로 스택에서 pop
```

### 데이터 로드 흐름 (공통)
```
1. DataManager.Init()에서 JSON 로드
2. ILoader<K,V>.MakeDict()로 Dictionary 변환
3. Managers.Data.XXXDict로 전역 접근
```
