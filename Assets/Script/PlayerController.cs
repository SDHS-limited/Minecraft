using UnityEngine;

// ==========================================
// 1. 상태 패턴을 위한 인터페이스 및 클래스
// ==========================================
public interface IPlayerState
{
    void Enter(PlayerController player);
    void Execute(PlayerController player);
    void Exit(PlayerController player);
}

// 평상시 상태 (이동 및 상호작용 가능)
public class PlayerNormalState : IPlayerState
{
    public void Enter(PlayerController player) { }

    public void Execute(PlayerController player)
    {
        // 좌클릭: 공격 상태로 전환
        if (Input.GetMouseButtonDown(0))
        {
            player.ChangeState(new PlayerAttackState());
        }
        // 우클릭: 잔디 블록 생성
        else if (Input.GetMouseButtonDown(1))
        {
            player.PlaceGrassBlock();
        }
    }

    public void Exit(PlayerController player) { }
}

// 공격 상태 (공격 중 다른 행동 제어)
public class PlayerAttackState : IPlayerState
{
    private float attackTimer;
    private float attackDuration = 0.5f; // 공격 쿨타임/애니메이션 시간

    public void Enter(PlayerController player)
    {
        Debug.Log("공격 상태 진입!");
        attackTimer = 0f;
        // TODO: 이곳에 무기 휘두르기 애니메이션이나 데미지 판정 로직을 추가하세요.
    }

    public void Execute(PlayerController player)
    {
        attackTimer += Time.deltaTime;
        
        // 공격 시간이 끝나면 다시 평상시 상태로 복귀
        if (attackTimer >= attackDuration)
        {
            player.ChangeState(new PlayerNormalState());
        }
    }

    public void Exit(PlayerController player)
    {
        Debug.Log("공격 상태 종료!");
    }
}


// ==========================================
// 2. 메인 플레이어 컨트롤러
// ==========================================
public class PlayerController : MonoBehaviour
{
    public CharacterController controller;

    [Header("Movement Settings")]
    public float walkSpeed = 4.3f;    
    public float sprintSpeed = 5.6f;  
    public float gravity = -27.0f;    
    public float jumpHeight = 1.25f;  

    [Header("Ground Detection")]
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;      

    [Header("Interaction Settings")]
    public Camera playerCamera;       // 화면 중앙을 향해 Ray를 쏘기 위한 카메라
    public GameObject grassPrefab;    // 우클릭 시 생성할 잔디 블록 프리팹
    public float reachDistance = 5f;  // 블록을 설치/파괴할 수 있는 최대 사거리

    private Vector3 velocity;
    private bool isGrounded;
    private IPlayerState currentState;

    void Start()
    {
        // 메인 카메라 자동 할당 (인스펙터에서 비워뒀을 경우)
        if (playerCamera == null)
            playerCamera = Camera.main;

        // 초기 상태를 NormalState로 설정
        ChangeState(new PlayerNormalState());
    }

    void Update()
    {
        // 1. 이동 및 물리 로직 (상태와 무관하게 항상 실행)
        HandleMovement();

        // 2. 현재 상태의 행동 실행 (공격 쿨타임, 클릭 입력 등)
        currentState?.Execute(this);
    }

    // 상태 변경 메서드
    public void ChangeState(IPlayerState newState)
    {
        currentState?.Exit(this);
        currentState = newState;
        currentState?.Enter(this);
    }

    // 우클릭: 잔디 블록 설치 로직
    public void PlaceGrassBlock()
    {
        // 카메라 화면 중앙에서 앞으로 나아가는 레이(Ray) 생성
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

        if (Physics.Raycast(ray, out RaycastHit hit, reachDistance))
        {
            // 충돌한 지점(hit.point)에 충돌면의 수직 벡터(hit.normal)를 더해 
            // 블록 안쪽이 아닌 '표면 바깥쪽'에 설치되도록 계산
            Vector3 placePosition = hit.point + (hit.normal * 0.5f);

            // 마인크래프트처럼 1x1x1 그리드에 정확히 스냅(Snap)되도록 반올림
            placePosition.x = Mathf.Round(placePosition.x);
            placePosition.y = Mathf.Round(placePosition.y);
            placePosition.z = Mathf.Round(placePosition.z);

            // 잔디 프리팹 생성
            Instantiate(grassPrefab, placePosition, Quaternion.identity);
            Debug.Log($"블록 설치됨: {placePosition}");
        }
    }

    // 기존의 이동 로직을 별도의 메서드로 분리하여 깔끔하게 정리
    private void HandleMovement()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; 
        }

        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;

        if (move.magnitude > 1f)
        {
            move.Normalize();
        }

        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : walkSpeed;
        controller.Move(move * currentSpeed * Time.deltaTime);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}