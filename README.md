# Rune Breaker

> 매치 퍼즐 결과를 전투와 빌드 시너지로 증폭시키는 로그라이크 전투 게임

## 프로젝트 정보

| 항목 | 내용 |
|------|------|
| 엔진 | Unity (URP 2D) |
| 장르 | Match Puzzle + Turn-Based Combat + Roguelike Build |
| 플랫폼 | Mobile (iOS / Android) |
| 세션 | 전투 1~3분, 풀런 20~35분 |

## 진행 상황

### Chapter 0: 프로젝트 셋업 & 프레임워크 기반 - DONE

레퍼런스 프로젝트(M2, SlimeMaster)에서 검증된 아키텍처를 기반으로 핵심 프레임워크를 구축했습니다.

#### 생성된 파일 구조
```
Assets/@Scripts/
├── Managers/
│   ├── Managers.cs                 # 싱글톤 허브 - 모든 매니저 접근점
│   ├── Core/
│   │   ├── DataManager.cs          # JSON 데이터 로드 (ILoader 패턴)
��   │   ├── ResourceManager.cs      # 리소스 로드/캐싱 + 풀링 연동
│   │   ├── PoolManager.cs          # ObjectPool<T> 기반 오브젝트 풀링
│   │   ├── SoundManager.cs         # BGM/SFX 재생 관리
│   │   ├── SceneManagerEx.cs       # 씬 전환 (동기/비동기)
│   │   └── UIManager.cs            # UI 팝업 스택 + 캔버스 관리
│   └── Contents/
│       └─��� EventManager.cs         # 글로벌 이벤트 버스
├── Scenes/
│   └── BaseScene.cs                # 씬 베이스 클래스
├── UI/
│   ├── UI_Base.cs                  # enum 기반 자동 UI 바인딩 시스템
│   ├── UI_EventHandler.cs          # 클릭/드래그 이벤트 핸들러
│   ├── Popup/UI_Popup.cs           # 모달 팝업 베이스
│   ├── Scene/UI_Scene.cs           # 씬 UI 베이스
│   └── SubItem/UI_SubItem.cs       # 재사용 슬롯 베이스
└── Utils/
    ├── Define.cs                   # 전체 Enum/상수 (40+ enums)
    ├── Extension.cs                # 확장 메서드 (Shuffle, GetRandom 등)
    └── Utils.cs                    # 유틸리티 (FindChild, HexToColor 등)
```

#### 패키지 의존성
- `com.unity.nuget.newtonsoft-json` 3.2.1 - JSON 직렬화
- `com.unity.textmeshpro` 3.0.6 - UI 텍스트
- `com.unity.ugui` 1.0.0 - UI 시스템

### 남은 챕터 요약

| 챕터 | 내용 | 비중 | 상태 |
|------|------|------|------|
| Ch.0 | 프레임워크 기반 | 8% | DONE |
| Ch.1 | 데이터 레이어 | 7% | TODO |
| Ch.2 | 보드 & 퍼즐 엔진 | 20% | TODO |
| Ch.3 | 전투 시스템 | 15% | TODO |
| Ch.4 | 유물 & 스킬 | 13% | TODO |
| Ch.5 | 맵 & 런 | 10% | TODO |
| Ch.6 | 상점 & 이벤트 | 5% | TODO |
| Ch.7 | UI 전체 | 15% | TODO |
| Ch.8 | 세이브/로드 | 4% | TODO |
| Ch.9 | 사운드 & 비주얼 | 5% | TODO |
| Ch.10 | 밸런스 & QA | - | TODO |

## 아키텍처

### Manager 싱글톤 패턴
```csharp
// 어디서든 접근 가능
Managers.Data    // JSON 데이터
Managers.Resource // 리소스 로드
Managers.Pool    // 오브젝트 풀링
Managers.Sound   // 사운드
Managers.Scene   // 씬 전환
Managers.UI      // UI 팝업 관리
Managers.Event   // 이벤트 버스
```

### UI enum 바인딩 패턴
```csharp
// enum으로 선언하면 자동으로 찾아서 바인딩
private enum Buttons { Button_Close, Button_Start }
private enum Texts { Text_Title, Text_Score }

protected override void Awake()
{
    BindButtons(typeof(Buttons));
    BindTexts(typeof(Texts));
    GetButton((int)Buttons.Button_Close).gameObject.BindEvent(OnClickClose);
}
```

### 이벤트 버스 패턴
```csharp
// 등록
Managers.Event.AddEvent(EEventType.OnMatch, RefreshUI);
// 발행
Managers.Event.TriggerEvent(EEventType.OnMatch);
// 해제
Managers.Event.RemoveEvent(EEventType.OnMatch, RefreshUI);
```

## 참조 문서

- [RuneBreaker.json](../RuneBreaker.json) - 게임 기획서 (machine-readable)
- [RuneBreaker_TODO.md](../RuneBreaker_TODO.md) - 챕터별 상세 TODO
- [UNITY_REFERENCE.md](../UNITY_REFERENCE.md) - 레퍼런스 프로젝트 분석 문서
