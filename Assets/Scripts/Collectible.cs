using UnityEngine;
using UnityEngine.UI;

public class Collectible : MonoBehaviour
{
    public float rotationSpeed = 90f;
    public float floatAmplitude = 0.2f;
    public float floatFrequency = 2f;

    private Vector3 startPosition;
    private bool collected;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
        Vector3 p = startPosition;
        p.y += Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
        transform.position = p;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        TryCollect();
    }

    public void TryCollect()
    {
        if (collected) return;

        GameManager manager = GameManager.Instance;
        if (manager == null)
            manager = Object.FindFirstObjectByType<GameManager>();

        if (manager == null)
        {
            manager = new GameObject("Game Manager").AddComponent<GameManager>();
            manager.collectibleText = FindText("Collectible Counter");
            manager.messageText = FindText("Message");
            manager.helpText = FindText("Help");
        }

        collected = true;
        manager.AddCollectible();
        Destroy(gameObject);
    }

    static Text FindText(string objectName)
    {
        foreach (Text text in Object.FindObjectsByType<Text>(FindObjectsInactive.Exclude))
            if (text.name == objectName) return text;
        return null;
    }
}
