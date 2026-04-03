using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LevelManager : MonoBehaviour
{
    [Header("Настройки уровней")]
    public int currentLevel = 1;      // ← Это поле должно быть видно в Inspector
    public int totalLevels = 2;       // ← Это поле должно быть видно в Inspector
    
    private bool isLevelComplete = false;
    private static LevelManager instance;
    
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("✅ LevelManager создан");
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }
    
    void Start()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        Debug.Log($"LevelManager Start. Текущий уровень: {currentLevel}, Всего: {totalLevels}");
    }
    
    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        isLevelComplete = false;
        Debug.Log($"📁 Загружена сцена: {scene.name}, уровень {currentLevel}");
        UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        UnityEngine.Cursor.visible = false;
    }
    
    public void CompleteLevel()
    {
        if (isLevelComplete) return;
        isLevelComplete = true;
        Debug.Log($"✅ Уровень {currentLevel} завершен!");
    }
    
    public void LoadNextLevel()
    {
        if (currentLevel < totalLevels)
        {
            currentLevel++;
            SceneManager.LoadScene($"Level{currentLevel}");
        }
    }
    
    public void RestartCurrentLevel()
    {
        SceneManager.LoadScene($"Level{currentLevel}");
    }
    
    public int GetCurrentLevel() => currentLevel;
    public int GetTotalLevels() => totalLevels;
    public bool IsLevelComplete() => isLevelComplete;
}