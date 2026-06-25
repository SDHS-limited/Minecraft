# ⛏️ Minecraft (Voxel Sandbox Prototype)
 
Unity로 제작한 1인칭 시점의 마인크래프트풍 복셀 샌드박스 게임 프로토타입입니다. 펄린 노이즈 기반 절차적 지형 생성과 플레이어 주변 청크(Chunk) 동적 로딩/언로딩 시스템을 직접 구현하는 데 집중했습니다.
 
## 📌 프로젝트 소개
 
플레이어가 자유롭게 이동하며 끝없이 펼쳐지는 지형을 탐험하고, 블록을 설치할 수 있는 3D 복셀 게임입니다. 마인크래프트의 핵심 시스템인 "절차적 무한 지형"과 "1인칭 블록 상호작용"을 1인 프로젝트로 구현해본 결과물입니다.
 
## 🛠 기술 스택
 
| 분류 | 내용 |
|---|---|
| Engine | Unity 6 (6000.4.1f1) |
| Language | C# |
| Rendering | Built-in 3D (CharacterController 기반) |
| Version Control | Git / GitHub |
 
## ✨ 주요 기능
 
- **절차적 지형 생성**: Perlin Noise 기반 fBM(fractal Brownian motion)으로 자연스러운 높낮이의 지형을 생성, `scale` · `octaves` · `persistence` · `lacunarity` 파라미터로 지형의 형태를 조절
- **청크 기반 무한 맵**: 플레이어 위치를 기준으로 일정 거리(`viewDistance`) 내의 청크만 동적으로 생성하고, 멀어진 청크는 자동으로 메모리에서 해제(`UnloadFarChunks`)해 무한히 확장 가능한 맵 구조 구현
- **지형 레이어링**: 표면은 잔디, 그 아래는 흙, 더 아래는 돌로 자동 배치되는 마인크래프트 특유의 지층 구조 구현
- **1인칭 캐릭터 컨트롤러**: `CharacterController` 기반 이동/점프/중력/달리기(Shift) 구현, 마우스로 시야 회전(`MouseLook`)
- **블록 설치**: 화면 중앙에서 레이캐스트를 쏴 충돌면을 찾고, 표면 바깥쪽 좌표를 1x1x1 그리드에 스냅시켜 블록을 정확히 설치
- **상태 패턴 기반 플레이어 행동 제어**: `IPlayerState` 인터페이스로 평상시(Normal)/공격(Attack) 상태를 분리, 좌클릭 시 공격 상태로 전환되어 쿨타임 동안 다른 행동을 제한
## 📂 프로젝트 구조
 
```
Assets/
 ├─ Script/
 │   ├─ MapGenerator.cs      # 청크 생성/로딩/언로딩, 지형 높이 계산, 블록 배치
 │   ├─ NoiseGenerator.cs    # fBM 펄린 노이즈 텍스처 생성 (지형 시각화/검증용)
 │   ├─ PlayerController.cs  # 이동, 점프, 블록 설치, 상태 패턴(Normal/Attack)
 │   └─ MouseLook.cs         # 마우스 기반 시야 회전
 ├─ Art/                     # 블록 프리팹 및 머티리얼
 └─ Scenes/
     └─ SampleScene.unity
```
 
## 🧩 핵심 설계 포인트
 
- **fBM 노이즈로 자연스러운 지형 만들기**: 단일 펄린 노이즈는 지형이 단조롭기 때문에, 옥타브를 겹쳐 쌓는 fBM 방식으로 큰 굴곡과 디테일을 동시에 표현 (`persistence`로 디테일 강도, `lacunarity`로 디테일 빈도를 조절)
- **딕셔너리 기반 청크 관리**: `Dictionary<Vector2Int, GameObject>`로 로드된 청크를 좌표 기준으로 관리해, 플레이어 이동 시 빠르게 로드 여부를 확인하고 거리 기반으로 언로드 대상 판별
- **상태 패턴(State Pattern) 적용**: 플레이어의 행동(이동/공격)을 if-else로 분기하지 않고 `Enter/Execute/Exit` 라이프사이클을 가진 상태 클래스로 분리해, 추후 채굴·상호작용 등 새로운 상태를 추가하기 쉬운 구조로 설계
## 🚀 실행 방법
 
1. [Unity Hub](https://unity.com/download)에서 **Unity 6000.4.1f1** 버전 설치
2. 저장소 클론
```bash
   git clone https://github.com/SDHS-limited/Minecraft.git
```
3. Unity Hub에서 `Add` → 클론한 프로젝트 폴더 선택 후 실행
4. `Assets/Scenes/SampleScene.unity` 씬을 열고 Play
5. WASD로 이동, Shift로 달리기, Space로 점프, 마우스로 시야 회전, 우클릭으로 블록 설치
## 🔭 향후 개선 계획
 
- [ ] 블록 파괴(채굴) 기능 추가
- [ ] 인벤토리 / 블록 종류 선택 UI
- [ ] 청크 메시 통합(Greedy Meshing 등)을 통한 드로우콜 최적화
- [ ] 청크 데이터 저장/로드(월드 영속성)
- [ ] 동굴, 광물 등 3D 노이즈 기반 지형 다양화
## 📝 License
 
추후 명시 예정
