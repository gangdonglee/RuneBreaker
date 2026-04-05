# Rune Breaker - Implementation Plan

> 챕터별 구현 순서. 각 챕터는 이전 챕터에 의존합니다.
> 난이도: ★ 쉬움 ~ ★★★★★ 매우 어려움

---

## Chapter 0: 프로젝트 셋업 & 프레임워크 기반
> 레퍼런스 코드에서 검증된 매니저 싱글톤 + UI 프레임워크를 이식합니다.

- [ ] 0-1. Unity 2D 프로젝트 생성 및 폴더 구조 세팅 (`@Scripts/`, `@Resources/` 등) ★
- [ ] 0-2. Managers.cs 싱글톤 허브 구현 ★
- [ ] 0-3. Core Managers 이식 (ResourceManager, PoolManager, DataManager, SoundManager, SceneManagerEx) ★★
- [ ] 0-4. UIManager + UI_Base 바인딩 시스템 이식 ★★
- [ ] 0-5. UI_Popup / UI_Scene / UI_SubItem 베이스 클래스 이식 ★
- [ ] 0-6. Define.cs (Enum, 상수 정의) ★
- [ ] 0-7. Extension.cs / Utils.cs 유틸리티 이식 ★
- [ ] 0-8. EventManager (이벤트 버스) 구현 ★

**완료 기준:** 빈 씬에서 Managers.Instance 접근 가능, UI 팝업 열고 닫기 동작 확인

---

## Chapter 1: 데이터 레이어
> RuneBreaker.json의 모든 데이터를 C# 클래스로 정의하고 로드합니다.

- [ ] 1-1. 기본 데이터 클래스 정의 ★★
  - TileData (5종 룬 + 매치 효과)
  - SpecialTileData (line_clear, bomb, color_clear)
  - StatusEffectData (burn, poison, weak, vulnerable, shock, regen, barrier)
- [ ] 1-2. 전투 관련 데이터 클래스 ★★
  - CharacterData (base_stats, starting_skills)
  - SkillData (cost, targeting, effect_script)
  - EnemyData (stats, intent_pattern, resistances, traits)
  - BossData (phases, hp_threshold)
- [ ] 1-3. 빌드/진행 데이터 클래스 ★★
  - RelicData (rarity, tags, effect_script)
  - StartingBonusData
  - EventData (choices, cost, reward)
  - ShopData (price_rules, categories)
  - RegionData (enemy_pool, elite_pool, boss_id)
- [ ] 1-4. 보상/경제 데이터 클래스 ★
  - RewardTableData
  - MetaProgressionData (unlock_categories, costs)
  - MapGenerationData (node_distribution, rules)
- [ ] 1-5. ILoader 패턴으로 DataManager에 JSON 로드 구현 ★★
- [ ] 1-6. JSON 데이터 파일 생성 (RuneBreaker.json 기반 분리) ★

**완료 기준:** `Managers.Data.TileDict`, `Managers.Data.RelicDict` 등 모든 딕셔너리 접근 가능

---

## Chapter 2: 보드 & 퍼즐 엔진 (핵심)
> 8x8 매치3 보드의 모든 로직을 구현합니다. 게임의 심장부입니다.

- [ ] 2-1. Board 데이터 모델 구현 ★★
  - `Tile` 클래스 (id, type, specialType, position, state)
  - `Board` 클래스 (8x8 2D 배열, 타일 접근 메서드)
- [ ] 2-2. BoardManager 구현 ★★★
  - 보드 초기화 (weighted_random 타일 생성)
  - 초기 보드에서 기존 매치 제거 로직
  - 타일 스왑 (adjacent_only 검증)
- [ ] 2-3. MatchResolver 구현 ★★★★
  - 3매치 이상 탐지 (가로/세로 스캔)
  - 4매치 판정 (line_4 → line_clear 생성)
  - 5매치 판정 (line_5 → color_clear 생성)
  - T/L 형태 판정 (shape_t_or_l → bomb 생성)
  - 동시 다중 매치 처리
- [ ] 2-4. 중력 & 리필 시스템 ★★★
  - 매치 제거 후 중력 낙하 (gravity: down)
  - 빈 칸 새 타일 생성 (weighted_random)
  - 낙하 애니메이션 큐
- [ ] 2-5. 캐스케이드(연쇄) 시스템 ★★★
  - 낙하 후 재매치 판정 → 반복
  - 캐스케이드 카운터 (유물 트리거용)
  - 캐스케이드 종료 판정
- [ ] 2-6. SpecialTileResolver 구현 ★★★
  - line_clear: 행 또는 열 전체 제거
  - bomb: 반경 1칸 범위 제거
  - color_clear: 지정 색상 전체 제거
  - 특수룬 + 특수룬 조합 효과 (선택사항)
- [ ] 2-7. 보드 시각화 (TileView) ★★★
  - 타일 프리팹 & 스프라이트 매핑
  - 스왑 애니메이션 (DOTween 또는 코루틴)
  - 매치 제거 이펙트
  - 낙하 애니메이션
  - 특수룬 발동 이펙트
- [ ] 2-8. Hazard 타일 시스템 ★★
  - ember_seed (턴 종료 시 4데미지)
  - jammed_tile (봉인 - 매치/특수효과로 해제)

**완료 기준:** 독립 테스트 씬에서 타일 스왑 → 매치 판정 → 특수룬 생성 → 캐스케이드 → 보드 안정화까지 전체 플로우 동작

---

## Chapter 3: 전투 시스템
> 퍼즐 결과를 전투 데미지/효과로 변환하는 핵심 브릿지입니다.

- [ ] 3-1. BattleManager 기본 구조 ★★
  - 전투 상태 머신 (Init → PlayerTurn → ResolveMatch → EnemyTurn → CheckEnd)
  - 턴 카운터
  - 승리/패배 판정
- [ ] 3-2. TileEffectResolver 구현 ★★★
  - 매치 결과 → 속성별 효과 적용 (deal_damage, gain_mana, gain_barrier, chain_damage, apply_status)
  - 매치 3/4/5 보너스 분기 처리
  - 효과 적용 순서 관리
- [ ] 3-3. 데미지 파이프라인 구현 ★★★
  - base_tile_effect → skill_modifiers → relic_modifiers → enemy_resistance → enemy_shield → final_damage_apply
  - 각 단계별 modifier 적용
- [ ] 3-4. StatusSystem 구현 ★★★
  - 상태이상 7종 (burn, poison, weak, vulnerable, shock, regen, barrier)
  - 스택/지속턴 관리
  - tick_timing 처리 (start_of_turn / end_of_turn)
  - stacking_rule별 동작 (duration_refresh, value_stack 등)
- [ ] 3-5. 플레이어 전투 모델 ★★
  - HP, Mana, Barrier 관리
  - 크리티컬 히트 계산
  - 사망 판정
- [ ] 3-6. 적 전투 모델 ★★
  - HP, Defense, Shield 관리
  - 속성 저항(resistances) 적용
  - 사망 판정 & 다중 적 관리
- [ ] 3-7. EnemyAIResolver 구현 ★★
  - intent_pattern 기반 행동 결정
  - ai_loop: repeat_pattern 구현
  - 인텐트 미리보기 데이터 생성
- [ ] 3-8. 보스 페이즈 시스템 ★★★
  - HP 임계값 기반 페이즈 전환
  - 페이즈별 행동 패턴 변경
  - spawn_hazard 연동
- [ ] 3-9. extra_turn (추가 턴) 시스템 ★★
  - 특정 조건에서 추가 턴 부여

**완료 기준:** 테스트 씬에서 퍼즐 매치 → 적에게 데미지 → 적 턴 행동 → 상태이상 틱 → 전투 종료까지 전체 루프 동작

---

## Chapter 4: 유물 & 스킬 시스템
> 빌드 재미의 핵심. 데이터 드리븐 이펙트 엔진을 구현합니다.

- [ ] 4-1. EffectScript 엔진 구현 ★★★★
  - 15종 primitive 파서/실행기:
    `deal_damage`, `chain_damage`, `gain_mana`, `gain_barrier`, `heal`,
    `apply_status`, `remove_status`, `spawn_special`, `modify_tile_effect`,
    `modify_targeting_rule`, `conditional_bonus`, `trigger_on_gain_barrier`,
    `counter_trigger`, `chance_to_repeat_special_effect`, `consume_status_for_damage`,
    `apply_temp_modifier`
- [ ] 4-2. RelicSystem 구현 ★★★★
  - 유물 인벤토리 (unlimited_passive_pool)
  - 유물 획득/제거
  - 유물 효과 등록 (이벤트 트리거 기반)
  - 조건부 트리거 (on_match, on_gain_barrier, on_enemy_death 등)
  - 카운터 트리거 (n회 매치 후 발동)
- [ ] 4-3. SkillSystem 구현 ★★★
  - 스킬 슬롯 관리 (2슬롯)
  - 마나 코스트 검증 & 소모
  - 타겟팅 규칙 (single_enemy, all_enemies, self, multi_enemy)
  - 스킬 effect_script 실행
  - 스킬 쿨다운 (해당 시)
- [ ] 4-4. 시작 보너스 시스템 ★★
  - 런 시작 시 3개 중 1개 선택
  - modify_tile_effect 적용
- [ ] 4-5. 임시 모디파이어 시스템 ★★★
  - next_skill_cost_minus_1, next_skill_free, lightning_chain_plus_2
  - duration_turns 기반 자동 만료

**완료 기준:** 유물 장착 상태에서 매치 시 유물 효과 자동 트리거, 스킬 사용으로 마나 소모 & 효과 적용 확인

---

## Chapter 5: 맵 & 런 시스템
> 로그라이크 런 루프와 노드 맵을 구현합니다.

- [ ] 5-1. RunManager 구현 ★★★
  - 런 상태 머신 (StartRun → NodeSelect → Resolve → Reward → Advance → Boss → EndRun)
  - 런 데이터 (현재 리전, 노드, 보유 유물/스킬/골드)
  - 런 시작/종료 처리
- [ ] 5-2. MapGenerator 구현 ★★★★
  - 분기 노드 맵 생성 (min_branch: 2, max_branch: 3)
  - 노드 타입 가중치 배분 (battle 50%, event 15%, shop 10%, rest 10%, elite 10%, boss 5%)
  - 생성 규칙 적용:
    - 보스는 리전 마지막
    - 보스 전 최소 1개 상점
    - 첫 노드 엘리트 불가
    - 휴식 노드 연속 2회 초과 불가
- [ ] 5-3. 노드 해결 라우터 ★★
  - battle_normal → BattleManager 진입
  - battle_elite → BattleManager (엘리트 설정)
  - shop → ShopSystem
  - event → EventSystem
  - rest → 체력 회복 UI
  - boss → BattleManager (보스 설정)
- [ ] 5-4. RewardSystem 구현 ★★★
  - 전투 후 보상 생성 (gold, relic_offer, skill_offer)
  - 난이도별 보상 테이블 (normal/elite/boss)
  - 유물 등급 보장 (elite: rare+, boss: epic+)
  - 3개 중 1개 선택 UI 연동
- [ ] 5-5. MetaProgressionSystem 구현 ★★
  - soul_shard 획득 (런 종료 시 계산)
  - 언락 구매 (starting_bonus_pool 확장, relic_pool 확장, 캐릭터 해금)
  - 영구 저장

**완료 기준:** 맵 생성 → 노드 선택 → 전투 → 보상 → 다음 노드 → 보스 → 런 종료 → 메타 보상 전체 흐름 동작

---

## Chapter 6: 상점 & 이벤트 시스템
> 런 중 빌드를 강화하는 비전투 시스템입니다.

- [ ] 6-1. ShopSystem 구현 ★★
  - 상점 인벤토리 생성 (4슬롯, 카테고리별 랜덤)
  - 가격 규칙 적용 (relic_common: 60, rare: 100, epic: 150 등)
  - 구매 처리 (골드 차감 + 유물/스킬 획득)
  - 리롤 기능 (비용 증가: 10→20→30)
- [ ] 6-2. EventSystem 구현 ★★
  - 3종 이벤트 구현:
    - 피의 제단 (HP 15% 소모 → 레어 유물)
    - 일그러진 웅덩이 (물/암흑 스폰 가중치 변경)
    - 유물 용광로 (유물 1개 파괴 → 업그레이드 제안)
  - 선택지 표시 & 비용/보상 처리
- [ ] 6-3. 휴식 노드 구현 ★
  - HP 일정량 회복
  - 선택적 추가 옵션 (유물 업그레이드 등)
- [ ] 6-4. RunModifier 시스템 ★★
  - water_spawn_weight_up, dark_spawn_weight_up
  - 보드 타일 생성 가중치에 반영

**완료 기준:** 상점에서 유물 구매, 이벤트 선택지 처리, 런 모디파이어 보드 반영 확인

---

## Chapter 7: UI 전체 구현
> 9개 필수 화면 + 배틀 HUD를 구현합니다.

- [ ] 7-1. UI_MainMenu (메인 메뉴) ★★
  - 게임 시작, 메타 상점, 설정 버튼
  - 캐릭터 선택 (MVP: 1캐릭터)
- [ ] 7-2. UI_MetaProgression (메타 성장) ★★
  - soul_shard 표시
  - 언락 목록 & 구매 버튼
  - 해금 상태 표시
- [ ] 7-3. UI_RunMap (런 맵) ★★★
  - 분기 노드 맵 시각화
  - 노드 타입별 아이콘
  - 현재 위치 표시
  - 노드 선택 상호작용
  - 방문한 노드 표시
- [ ] 7-4. UI_Battle (배틀 HUD) ★★★★
  - 플레이어 HP/Mana/Barrier 바
  - 적 HP바 + 인텐트 표시
  - 상태이상 아이콘 (플레이어 & 적)
  - 스킬 버튼 (2슬롯 + 마나 코스트 표시)
  - 턴 카운터
  - 빌드 요약 버튼
  - 데미지 폰트
- [ ] 7-5. UI_RewardSelect (보상 선택) ★★
  - 유물 3개 중 1개 선택
  - 유물 상세 정보 표시 (이름, 등급, 효과 설명)
  - 스킵 옵션
- [ ] 7-6. UI_Shop (상점) ★★
  - 4슬롯 상품 표시
  - 가격 & 구매 버튼
  - 리롤 버튼 + 비용 표시
  - 골드 잔액 표시
- [ ] 7-7. UI_Event (이벤트) ★★
  - 이벤트 설명 텍스트
  - 선택지 버튼 (비용/보상 표시)
- [ ] 7-8. UI_Pause (일시정지) ★
  - 계속, 포기(런 종료), 설정 버튼
- [ ] 7-9. UI_RunResult (런 결과) ★★
  - 도달 리전, 처치 보스, 수집 유물
  - 속성별 데미지 통계
  - 획득 soul_shard
  - 메인 메뉴 복귀 버튼
- [ ] 7-10. UI_BuildSummary (빌드 요약 서브팝업) ★★
  - 보유 유물 목록
  - 장착 스킬
  - 활성 모디파이어
- [ ] 7-11. 키워드 툴팁 시스템 ★★
  - 상태이상/키워드에 마우스오버/탭 시 설명 표시

**완료 기준:** 모든 화면 전환 가능, 배틀 HUD에서 실시간 전투 정보 표시

---

## Chapter 8: 세이브/로드 시스템
> 프로필 저장 + 런 중간 저장을 구현합니다.

- [ ] 8-1. SaveSystem 구현 ★★★
  - ProfileSave (메타 언락, soul_shard, 설정)
  - RunSave (현재 런 전체 상태)
  - JSON 직렬화/역직렬화
- [ ] 8-2. 프로필 저장 ★★
  - 메타 언락 상태
  - 통화 (soul_shard)
  - 해금된 캐릭터
  - 볼륨/언어 설정
- [ ] 8-3. 런 중간 저장 ★★★
  - 맵 상태 (방문한 노드, 생성된 노드)
  - 플레이어 상태 (HP, 마나, 배리어, 상태이상)
  - 보유 스킬/유물/골드/런 모디파이어
  - 전투 중 저장 (보드 상태, 적 인스턴스, 턴 인덱스) - 선택사항
- [ ] 8-4. 자동 저장 트리거 ★
  - 노드 이동 시, 전투 종료 시, 상점/이벤트 후
- [ ] 8-5. 런 복구 ★★
  - 앱 재시작 시 진행 중 런 감지 & 복원

**완료 기준:** 앱 종료 후 재시작 시 진행 중인 런 이어하기 가능

---

## Chapter 9: 사운드 & 비주얼 폴리시
> 게임 느낌을 살리는 피드백 시스템입니다.

- [ ] 9-1. SFX 통합 ★★
  - match_pop (매치 시)
  - chain_rise (캐스케이드 연쇄 시 피치 상승)
  - special_blast (특수룬 발동)
  - reward_pick (보상 선택)
  - 데미지/힐/배리어 사운드
- [ ] 9-2. BGM 시스템 ★
  - 메인 메뉴, 전투, 보스전, 맵 화면별 BGM
- [ ] 9-3. VFX 구현 ★★★
  - 캐스케이드 피드백 (연쇄 수에 따라 강도 증가)
  - 특수룬 활성화 이펙트
  - 체인 데미지 이동 궤적
  - 상태이상 적용 이펙트
- [ ] 9-4. 화면 전환 연출 ★
  - 씬 전환 페이드/슬라이드
  - 전투 시작/종료 연출
- [ ] 9-5. 데미지 폰트 시스템 ★★
  - 레퍼런스 DamageFont 패턴 이식
  - 크리티컬/일반/힐/배리어 색상 구분
- [ ] 9-6. 보드 터치 피드백 ★
  - 타일 선택 하이라이트
  - 유효하지 않은 스왑 시 흔들림

**완료 기준:** 매치 → 캐스케이드 → 데미지까지 시청각 피드백 체인 완성

---

## Chapter 10: 밸런스 & QA
> 데이터 튜닝과 최종 검증입니다.

- [ ] 10-1. 전투 밸런스 조정 ★★★
  - 일반 전투 3~6턴 목표 달성 확인
  - 속성별 DPS 비교 테스트
  - 마나 경제 검증 (물 룬 매치 빈도 vs 스킬 코스트)
- [ ] 10-2. 빌드 다양성 검증 ★★★
  - 5가지 빌드 축 각각 보스 클리어 가능 확인
  - "번개 최강" 상황 방지 확인
  - 암흑 빌드 초반 체감 개선
- [ ] 10-3. 경제 밸런스 ★★
  - 런 내 골드 수입/지출 균형
  - 상점 가격 적정성
  - soul_shard 수급 속도 (메타 언락 페이싱)
- [ ] 10-4. 컨텐츠 확장 (권장) ★★★
  - 일반 몬스터 2종 → 6~8종 확대
  - 유물 10개 → 25~30개 확대
  - 이벤트 3종 → 6~8종 확대
- [ ] 10-5. 버그 테스트 & 엣지 케이스 ★★
  - 보드 교착 상태 감지 & 셔플
  - 동시 상태이상 상호작용
  - 유물 조합 예외 처리

**완료 기준:** 10회 이상 풀런 플레이 시 크래시 없음, 빌드별 클리어 가능

---

## 요약: 챕터별 예상 비중

| 챕터 | 내용 | 비중 |
|------|------|------|
| Ch.0 | 프레임워크 기반 | 8% |
| Ch.1 | 데이터 레이어 | 7% |
| Ch.2 | 보드 & 퍼즐 엔진 | **20%** |
| Ch.3 | 전투 시스템 | **15%** |
| Ch.4 | 유물 & 스킬 | **13%** |
| Ch.5 | 맵 & 런 | 10% |
| Ch.6 | 상점 & 이벤트 | 5% |
| Ch.7 | UI 전체 | **15%** |
| Ch.8 | 세이브/로드 | 4% |
| Ch.9 | 사운드 & 비주얼 | 5% |
| Ch.10 | 밸런스 & QA | - |

**핵심 경로: Ch.0 → Ch.1 → Ch.2 → Ch.3 → Ch.4** (여기까지 완성되면 게임의 핵심 재미 검증 가능)
