using UnityEngine;
using System.Collections;

public class HoleTrigger : MonoBehaviour
{
    [Header("Настройки погружения")]
    public float sinkSpeed = 2f;
    public float sinkDepth = 0.5f;
    public float destroyDelay = 1f;
    
    [Header("Эффекты")]
    public AudioClip holeSound;
    public ParticleSystem splashEffect;
    
    [Header("Настройки")]
    public string ballTag = "Ball";
    
    private bool isHoleActivated = false;
    private LevelManager levelManager;
    private UIManager uiManager;
    
    void Start()
    {
        levelManager = FindObjectOfType<LevelManager>();
        uiManager = FindObjectOfType<UIManager>();
        
        if (uiManager == null)
            Debug.LogWarning("⚠️ UIManager не найден!");
        
        Collider col = GetComponent<Collider>();
        if (col != null && !col.isTrigger)
        {
            Debug.LogWarning("Лунка: коллайдер должен быть Trigger!");
        }
        
        if (holeSound != null && GetComponent<AudioSource>() == null)
        {
            gameObject.AddComponent<AudioSource>();
        }
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(ballTag) && !isHoleActivated)
        {
            ActivateHole(other.gameObject);
        }
    }
    
    void ActivateHole(GameObject ball)
    {
        Debug.Log("=== 🎯 Активация лунки 🎯 ===");
        
        isHoleActivated = true;
        
        Rigidbody ballRigidbody = ball.GetComponent<Rigidbody>();
        GolfBallController ballController = ball.GetComponent<GolfBallController>();
        
        PlayHoleSound();
        PlayVisualEffect(ball.transform.position);
        
        StartCoroutine(SinkBall(ball, ballRigidbody, ballController));
        
        // Завершаем уровень и показываем панель
        if (levelManager != null)
        {
            int currentLevel = levelManager.GetCurrentLevel();
            int totalLevels = levelManager.GetTotalLevels();
            Debug.Log($"📊 Текущий уровень: {currentLevel}, Всего: {totalLevels}");
            
            levelManager.CompleteLevel();
            
            // Показываем панель через UIManager
            if (uiManager != null)
            {
                if (currentLevel >= totalLevels)
                {
                    Debug.Log("🏆 ПОСЛЕДНИЙ УРОВЕНЬ - показываем победу!");
                    uiManager.ShowVictory();
                }
                else
                {
                    Debug.Log($"✅ УРОВЕНЬ {currentLevel} - показываем завершение");
                    uiManager.ShowLevelComplete();
                }
            }
            else
            {
                Debug.LogError("❌ UIManager не найден!");
            }
        }
        else
        {
            Debug.LogError("❌ LevelManager не найден!");
        }
    }
    
    IEnumerator SinkBall(GameObject ball, Rigidbody rb, GolfBallController controller)
    {
        if (controller != null)
            controller.enabled = false;
        
        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.useGravity = false;
            rb.isKinematic = true;
        }
        
        Vector3 startPosition = ball.transform.position;
        Vector3 targetPosition = new Vector3(
            startPosition.x,
            startPosition.y - sinkDepth,
            startPosition.z
        );
        
        Vector3 startScale = ball.transform.localScale;
        Vector3 targetScale = Vector3.zero;
        
        float elapsedTime = 0f;
        
        while (elapsedTime < 1f)
        {
            elapsedTime += Time.deltaTime * sinkSpeed;
            float t = Mathf.Clamp01(elapsedTime);
            
            ball.transform.position = Vector3.Lerp(startPosition, targetPosition, t);
            ball.transform.localScale = Vector3.Lerp(startScale, targetScale, t);
            
            yield return null;
        }
        
        ball.transform.position = targetPosition;
        ball.transform.localScale = Vector3.zero;
        
        yield return new WaitForSeconds(destroyDelay);
        
        Destroy(ball);
        Debug.Log("💀 Шар исчез в лунке!");
    }
    
    void PlayHoleSound()
    {
        if (holeSound != null)
        {
            AudioSource audioSource = GetComponent<AudioSource>();
            if (audioSource != null)
            {
                audioSource.PlayOneShot(holeSound);
            }
            else
            {
                AudioSource.PlayClipAtPoint(holeSound, transform.position);
            }
        }
    }
    
    void PlayVisualEffect(Vector3 position)
    {
        if (splashEffect != null)
        {
            ParticleSystem effect = Instantiate(splashEffect, position, Quaternion.identity);
            effect.Play();
            Destroy(effect.gameObject, effect.main.duration);
        }
    }
}