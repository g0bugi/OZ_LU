using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class CenterRaycastShooter : MonoBehaviour
{

    [Header("Raycast")]
    // 카메라(화면)의 중점에서 ray 쏘고자 함, 카메라를 알아야 함
    [SerializeField]
    private Camera m_cam;
    // ray에 필터링될 영역을 마스크로 정하도록
    [SerializeField]
    private LayerMask m_hittableMask;
    // ray의 최대 거리
    [SerializeField]
    private float m_maxDistance = 100.0f;

    private PlayerInput _pi;
    private InputAction _fire;

    private void Awake()
    {

        _pi = GetComponent<PlayerInput>();
        _fire = _pi.actions.FindAction("Fire", true);

        if (m_cam == null) m_cam = Camera.main;

    }

    private void OnEnable()
    {

        _fire.performed += OnRayFire;

    }

    private void OnDisable()
    {

        _fire.performed -= OnRayFire;

    }

    private void OnRayFire(InputAction.CallbackContext _)
    {

        // 화면 중앙(카메라)에서 쏠 것
        Vector2 screenCenter = new(Screen.width * 0.5f, Screen.height * 0.5f);

        Ray _ray = m_cam.ScreenPointToRay(screenCenter);

        if (Physics.Raycast(_ray, out RaycastHit hit, m_maxDistance, m_hittableMask))
        {

            // ray가 어떤 오브젝트에 맞았을 때 로그 출력, 기즈모 그리기
            Debug.Log($"[CenterRaycastShooter] Hit {hit.collider.name} at {hit.point}");
            Debug.DrawLine(_ray.origin, hit.point, Color.green, 1.0f);

        }
        else
        {

            Debug.Log("감지 안 됨");
            Debug.DrawLine(_ray.origin, _ray.direction* m_maxDistance, Color.yellow, 0.5f);

        }

        SphereCastExample();

    }

    void SphereCastExample()
    {

        float radius = 5.5f;
        float maxDistance = 100.0f;

        Vector3 origin = transform.position;
        Vector3 direction = transform.forward;

        if (Physics.SphereCast(origin, radius, direction, out RaycastHit hit, maxDistance, m_hittableMask))
        {

            Debug.Log($"Sphere Hit {hit.collider.name}");

        }

    }

    // 즉발 장판기. 결과값을 Collider를 복수개 배열로 반환
    void OverlapExample()
    {

        Vector3 center = transform.position;
        float radius = 5.0f;

        Collider[] hitColliders = Physics.OverlapSphere(center, radius);

        foreach(Collider hitCollider in hitColliders)
        {

            Debug.Log($"Detected: {hitCollider.name}");

        }

        

    }

    private Collider[] results = new Collider[10];

    void OptimizedOverlap()
    {

        int count = Physics.OverlapSphereNonAlloc(transform.position, 5.0f, results);

        for (int i = 0; i < count; i++) 
        {

            Debug.Log($"NoneAlloc Hit : {results[i].name}");

        }

    }

    private void OnDrawGizmos()
    {
        
        Gizmos.color = Color.blueViolet;

        Gizmos.DrawWireSphere(transform.position + transform.forward * 100, 10f);

    }

}
