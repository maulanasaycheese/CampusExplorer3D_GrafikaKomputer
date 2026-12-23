using UnityEngine;
using UnityEngine.UI;

public enum GameState
{
    Playing,
    GameOver
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public Text collectibleText;
    public Text messageText;
    public Text helpText;
    public int targetCollectibles = 3;
    public GameState CurrentState { get; private set; } = GameState.Playing;

    private int collected;
    private float messageTimer;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    void Start()
    {
        UpdateCounter();
        if (helpText != null)
            helpText.text = "WASD: Bergerak | Mouse: Melihat | E: Interaksi | ESC: Bebaskan kursor";
        ShowMessage("Selamat datang di ITS Campus Explorer!");
    }

    void Update()
    {
        if (messageTimer > 0)
        {
            messageTimer -= Time.deltaTime;
            if (messageTimer <= 0 && messageText != null) messageText.text = "";
        }
    }

    public void AddCollectible()
    {
        if (CurrentState == GameState.GameOver) return;

        collected++;
        UpdateCounter();

        if (collected >= targetCollectibles)
            EnterGameOver();
        else
            ShowMessage("Collectible ditemukan! Total: " + collected);
    }

    void EnterGameOver()
    {
        CurrentState = GameState.GameOver;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (messageText == null)
            messageText = CreateMessageText();

        if (messageText != null)
        {
            messageText.text = "GAME OVER! Semua collectible telah dikumpulkan.";
            messageTimer = 0;
        }
    }

    void UpdateCounter()
    {
        if (collectibleText != null) collectibleText.text = "Collectible: " + collected;
    }

    public void ShowMessage(string message)
    {
        if (messageText == null)
            messageText = CreateMessageText();

        if (messageText == null) return;
        messageText.text = message;
        messageTimer = 4f;
    }

    Text CreateMessageText()
    {
        foreach (Text text in Object.FindObjectsByType<Text>(FindObjectsInactive.Exclude))
            if (text.name == "Message") return text;

        Canvas canvas = Object.FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObject = new GameObject(
                "Game UI",
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster));
            canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        }

        GameObject messageObject = new GameObject(
            "Message",
            typeof(RectTransform),
            typeof(Text));
        messageObject.transform.SetParent(canvas.transform, false);

        RectTransform rect = messageObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0);
        rect.anchorMax = new Vector2(0.5f, 0);
        rect.pivot = new Vector2(0.5f, 0);
        rect.anchoredPosition = new Vector2(0, 120);
        rect.sizeDelta = new Vector2(1100, 60);

        Text textComponent = messageObject.GetComponent<Text>();
        textComponent.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        textComponent.fontSize = 24;
        textComponent.color = Color.white;
        textComponent.alignment = TextAnchor.MiddleCenter;
        return textComponent;
    }
}
