# [프로젝트: 2D Top-Down Retro Racing] 통합 개발 명세서

## 1. 프로젝트 개요
- **엔진:** Unity 6
- **언어:** C#
- **장르:** 2D 무한 스크롤 아케이드 레이싱 (세로형 화면 비율 Portrait 추천)
- **그래픽 에셋:** Kenney Racing Pack (Tilemap 및 Sprite 기반)
- **UI 시스템:** UGUI (Canvas)
- **입력 방식:** Unity New Input System 적용 (Action Map 활용)

## 2. 핵심 게임플레이 메커니즘
- **카메라 및 플레이어:** 카메라는 고정되어 있으며, 플레이어는 New Input System을 통해 $x$축(좌/우)으로만 부드럽게 이동한다.
- **무한 스크롤 (Infinite Scroll):** 배경(Tilemap)과 스폰된 객체들이 위에서 아래($y$축 감소 방향)로 이동하여 전진감을 준다.
- **다양한 적 차량 (Enemy Variations):** 속도, 크기, 외형이 다른 여러 종류의 적 차량이 화면 상단에서 생성된다.
- **다중 객체 풀링 (Multi-Object Pooling):** ObjectPool 시스템은 Dictionary를 활용해 다양한 프리팹을 독립된 풀(Pool)로 관리한다.
- **충돌 및 생명력 시스템 (Health & Collision):** 
  - 플레이어는 일정 개수의 목숨(Life)을 가지고 시작한다.
  - 충돌 시 목숨 감소 및 짧은 무적 시간(Invincibility Frame)이 적용된다.
- **레벨 및 난이도 진행 (Level & Difficulty Progression):**
  - **ScriptableObject 기반 데이터:** 각 레벨마다 배경 스크롤 속도, 적 차량 스폰 주기, 적 이동 속도 배율이 정의되어 있다.
  - 조건(점수 또는 생존 시간) 달성 시 다음 레벨로 넘어가며 템포가 빨라진다.

## 3. 오디오, 애니메이션 및 시각 효과 (Audio & VFX)
- **오디오 (Audio):** AudioManager를 통한 BGM(배경음악) 무한 반복 및 SFX(엔진음, 충돌음, 아이템 획득음, 레벨업 사운드) 출력.
- **시각 효과:** 충돌 시 플레이어 깜빡임(무적 상태), 적 파괴 시 폭발 애니메이션 및 파티클.
- **UI 연출:** 레벨업 시 팝업 텍스트 연출, 아이템 획득 시 점수 플로팅 효과.

## 4. 디렉토리 구조 (Directory Structure)
Assets/
├── 📁 Animations/       
├── 📁 Audio/            # BGM 및 SFX 오디오 클립
├── 📁 Input/            # New Input System의 InputActions 에셋
├── 📁 Prefabs/          
│   ├── PlayerCar.prefab
│   ├── 📁 Enemies/            
│   ├── 📁 Items/              
│   └── 📁 VFX/                
├── 📁 Scenes/
├── 📁 ScriptableObjects/# 레벨 데이터 에셋
├── 📁 Scripts/
│   ├── 📁 Core/         # GameManager, LevelManager, ObjectPool, AudioManager
│   ├── 📁 Entities/     # PlayerController, EnemyController, ItemController
│   ├── 📁 Environment/  # ScrollManager, SpawnerManager
│   └── 📁 UI/           # HUDManager, UIManager (상태 제어)
├── 📁 Sprites/
└── 📁 Tilemaps/         

## 5. Unity Hierarchy 구조 (GameScene 기준)
Scene/
├── Main Camera
├── ⚙️ GameManager        
├── ⚙️ LevelManager       
├── ⚙️ ObjectPool         
├── ⚙️ AudioManager       # BGM 및 SFX AudioSource 관리
│
├── 🌍 Environment
│   ├── ScrollManager     
│   └── Grid
│       ├── Tilemap_Road
│       └── Tilemap_Deco
│
├── 🚗 Entities
│   ├── PlayerCar         # (BoxCollider2D, Rigidbody2D, PlayerInput 포함)
│   └── SpawnerManager    
│
└── 🖼️ UI_Canvas (UGUI)
    ├── HUD_Panel
    │   ├── Text_Level    
    │   ├── Layout_Lifes  
    │   ├── Text_Score    
    │   └── Img_SpeedMeter
    ├── Popup_LevelUp     
    └── GameOver_Panel