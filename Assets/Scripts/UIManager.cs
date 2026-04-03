using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;

public class UIManager : MonoBehaviour
{
    [Header("UI Объекты")]
    public GameObject levelCompleteUI;
    public GameObject victoryUI;
    
    [Header("Ссылки")]
    public LevelManager levelManager;
    
    private VisualElement levelCompleteRoot;
    private VisualElement victoryRoot;
    private bool isGameReady = false;
    private bool isLevelCompleteShowing = false;
    private bool isVictoryShowing = false;
    
    void Start()
    {
        Debug.Log("=== UIManager Start ===");
        
        if (levelManager == null)
            levelManager = FindObjectOfType<LevelManager>();
        
        SetupLevelCompletePanel();
        StartCoroutine(SetupVictoryPanelCoroutine()); // Используем корутину для отложенной инициализации
        
        UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        UnityEngine.Cursor.visible = true;
        
        StartCoroutine(EnableGameReady());
    }
    
    IEnumerator EnableGameReady()
    {
        yield return new WaitForSeconds(1f);
        isGameReady = true;
        Debug.Log("✅ Игра готова");
    }
    
    void SetupLevelCompletePanel()
    {
        if (levelCompleteUI == null)
        {
            Debug.LogError("❌ levelCompleteUI не назначен!");
            return;
        }
        
        var doc = levelCompleteUI.GetComponent<UIDocument>();
        if (doc == null)
        {
            Debug.LogError($"❌ На объекте {levelCompleteUI.name} нет UIDocument!");
            return;
        }
        
        levelCompleteRoot = doc.rootVisualElement;
        if (levelCompleteRoot == null)
        {
            Debug.LogError("❌ Не удалось получить rootVisualElement для LevelCompleteUI");
            return;
        }
        
        levelCompleteRoot.style.display = DisplayStyle.None;
        Debug.Log("✅ LevelCompletePanel настроена");
        
        var nextButton = levelCompleteRoot.Q<Button>("nextLevelButton");
        if (nextButton != null)
            nextButton.clicked += OnNextLevelClicked;
        
        var restartButton = levelCompleteRoot.Q<Button>("restartButton");
        if (restartButton != null)
            restartButton.clicked += OnRestartClicked;
    }
    
    IEnumerator SetupVictoryPanelCoroutine()
    {
        // Ждем один кадр, чтобы Unity инициализировал все компоненты
        yield return null;
        
        if (victoryUI == null)
        {
            Debug.LogError("❌ victoryUI не назначен! Перетащите VictoryUI в Inspector");
            yield break;
        }
        
        // Временно включаем объект, чтобы получить rootVisualElement
        bool wasActive = victoryUI.activeSelf;
        if (!wasActive)
        {
            victoryUI.SetActive(true);
            Debug.Log("⚠️ VictoryUI временно включен для инициализации");
            // Ждем один кадр после включения
            yield return null;
        }
        
        var doc = victoryUI.GetComponent<UIDocument>();
        if (doc == null)
        {
            Debug.LogError($"❌ На объекте {victoryUI.name} нет UIDocument!");
            if (!wasActive) victoryUI.SetActive(false);
            yield break;
        }
        
        victoryRoot = doc.rootVisualElement;
        if (victoryRoot == null)
        {
            Debug.LogError("❌ Не удалось получить rootVisualElement для VictoryUI");
            if (!wasActive) victoryUI.SetActive(false);
            yield break;
        }
        
        victoryRoot.style.display = DisplayStyle.None;
        Debug.Log("✅ VictoryPanel настроена и скрыта");
        
        var restartButton = victoryRoot.Q<Button>("restartButton");
        if (restartButton != null)
        {
            restartButton.clicked += OnRestartClicked;
            Debug.Log("✅ Кнопка 'restartButton' в VictoryPanel настроена");
        }
        else
        {
            Debug.LogWarning("⚠️ Кнопка 'restartButton' не найдена в VictoryPanel");
        }
        
        // Возвращаем объект в исходное состояние (отключенным)
        if (!wasActive)
        {
            victoryUI.SetActive(false);
            Debug.Log("VictoryUI снова отключен");
        }
    }
    
    public void ShowLevelComplete()
    {
        Debug.Log($"📱 ShowLevelComplete() - isGameReady:{isGameReady}, isShowing:{isLevelCompleteShowing}, rootNull:{levelCompleteRoot == null}");
        
        if (!isGameReady) return;
        if (isLevelCompleteShowing) return;
        if (levelCompleteRoot == null) return;
        
        isLevelCompleteShowing = true;
        levelCompleteRoot.style.display = DisplayStyle.Flex;
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;
        DisableBallControl();
        Debug.Log("✅ Панель завершения уровня ПОКАЗАНА");
    }
    
    public void ShowVictory()
    {
        Debug.Log($"🏆 ShowVictory() - isGameReady:{isGameReady}, isShowing:{isVictoryShowing}, rootNull:{victoryRoot == null}");
        
        if (!isGameReady) return;
        if (isVictoryShowing) return;
        if (victoryRoot == null)
        {
            Debug.LogError("❌ victoryRoot == null! Панель не может быть показана");
            return;
        }
        
        isVictoryShowing = true;
        victoryRoot.style.display = DisplayStyle.Flex;
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;
        DisableBallControl();
        Debug.Log("✅ Панель победы ПОКАЗАНА");
    }
    
    public void HideAllPanels()
    {
        Debug.Log("🙈 HideAllPanels()");
        
        if (levelCompleteRoot != null)
            levelCompleteRoot.style.display = DisplayStyle.None;
        
        if (victoryRoot != null)
            victoryRoot.style.display = DisplayStyle.None;
        
        isLevelCompleteShowing = false;
        isVictoryShowing = false;
        
        UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        UnityEngine.Cursor.visible = false;
        EnableBallControl();
    }
    
    void OnNextLevelClicked()
    {
        Debug.Log("➡️ Следующий уровень");
        HideAllPanels();
        if (levelManager != null)
            levelManager.LoadNextLevel();
    }
    
    void OnRestartClicked()
    {
        Debug.Log("🔄 Перезапуск");
        HideAllPanels();
        if (levelManager != null)
            levelManager.RestartCurrentLevel();
    }
    
    void DisableBallControl()
    {
        var ball = GameObject.FindGameObjectWithTag("Ball");
        var controller = ball?.GetComponent<GolfBallController>();
        if (controller != null) controller.enabled = false;
    }
    
    void EnableBallControl()
    {
        var ball = GameObject.FindGameObjectWithTag("Ball");
        var controller = ball?.GetComponent<GolfBallController>();
        if (controller != null) controller.enabled = true;
    }
}