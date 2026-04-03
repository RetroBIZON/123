using UnityEngine;
using System.Collections;

public class GolfBallController : MonoBehaviour
{
    [Header("Настройки удара")]
    public float maxPower = 1500f;
    public float powerMultiplier = 10f;
    public float minPower = 5f;
    
    [Header("Визуализация")]
    public LineRenderer trajectoryLine;
    public int trajectoryPoints = 30;
    public float trajectoryTimeStep = 0.08f;
    
    [Header("Настройки камеры")]
    public Camera playerCamera;
    
    private Rigidbody rb;
    private bool canShoot = true;  // Флаг: можно ли бить
    private bool isCharging = false;
    private Vector3 aimDirection;
    private float currentPower = 0f;
    private LineRenderer line;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        if (playerCamera == null)
            playerCamera = Camera.main;
        
        // Создаем линию траектории
        line = gameObject.AddComponent<LineRenderer>();
        line.startWidth = 0.1f;
        line.endWidth = 0.05f;
        line.startColor = Color.red;
        line.endColor = Color.yellow;
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.enabled = false;
        
        // Курсор видим в начале
        UnityEngine.Cursor.visible = true;
        UnityEngine.Cursor.lockState = CursorLockMode.None;
    }
    
    void Update()
    {
        // Если шар движется - ничего не делаем
        if (rb.velocity.magnitude > 0.1f)
        {
            line.enabled = false;
            return;
        }
        
        // Шар остановился - можно бить
        if (rb.velocity.magnitude < 0.05f && !canShoot)
        {
            canShoot = true;
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            UnityEngine.Cursor.visible = true;
            UnityEngine.Cursor.lockState = CursorLockMode.None;
            Debug.Log("Шар остановился. Можно бить!");
        }
        
        // Прицеливание и удар
        if (canShoot)
        {
            HandleAiming();
            HandleShoot();
            DrawTrajectory();
        }
    }
    
    void HandleAiming()
    {
        // Показываем курсор
        UnityEngine.Cursor.visible = true;
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        
        // Получаем направление от мыши
        Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);
        Plane groundPlane = new Plane(Vector3.up, transform.position);
        
        if (groundPlane.Raycast(ray, out float enter))
        {
            Vector3 hitPoint = ray.GetPoint(enter);
            Vector3 direction = hitPoint - transform.position;
            direction.y = 0;
            
            if (direction.magnitude > 0.1f)
            {
                aimDirection = direction.normalized;
            }
        }
        
        // Зарядка силы
        if (Input.GetMouseButtonDown(0))
        {
            isCharging = true;
            currentPower = 0f;
        }
        
        if (Input.GetMouseButton(0) && isCharging)
        {
            currentPower += Time.deltaTime * powerMultiplier;
            if (currentPower > maxPower) currentPower = maxPower;
        }
    }
    
    void HandleShoot()
    {
        if (Input.GetMouseButtonUp(0) && isCharging && aimDirection != Vector3.zero)
        {
            isCharging = false;
            canShoot = false;  // Запрещаем бить снова пока шар не остановится
            
            float finalPower = currentPower < minPower ? minPower : currentPower;
            rb.AddForce(aimDirection * finalPower, ForceMode.Impulse);
            
            currentPower = 0f;
            line.enabled = false;
            
            // Скрываем курсор
            UnityEngine.Cursor.visible = false;
            UnityEngine.Cursor.lockState = CursorLockMode.Locked;
            
            Debug.Log($"Удар! Сила: {finalPower}");
        }
        
        if (Input.GetMouseButtonUp(0) && isCharging)
        {
            isCharging = false;
        }
    }
    
    void DrawTrajectory()
    {
        if (!canShoot || aimDirection == Vector3.zero || currentPower < 0.1f)
        {
            line.enabled = false;
            return;
        }
        
        line.enabled = true;
        
        Vector3 startVelocity = aimDirection * (currentPower / rb.mass);
        Vector3 startPosition = transform.position;
        
        line.positionCount = trajectoryPoints;
        
        for (int i = 0; i < trajectoryPoints; i++)
        {
            float time = i * trajectoryTimeStep;
            Vector3 point = startPosition + startVelocity * time + 0.5f * Physics.gravity * time * time;
            
            if (point.y < 0.1f)
            {
                line.positionCount = i + 1;
                point.y = 0.1f;
                line.SetPosition(i, point);
                break;
            }
            
            line.SetPosition(i, point);
        }
    }
    
    // Вызывается из HoleTrigger когда шар попал в лунку
    public void DisableControl()
    {
        canShoot = false;
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        line.enabled = false;
        enabled = false;  // Отключаем весь скрипт
    }
}