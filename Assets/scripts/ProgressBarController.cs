using UnityEngine;
using UnityEngine.UI;

public class ProgressBarController : MonoBehaviour
{
    public Slider playerProgressBar;
    public Slider shadowProgressBar;
    public Transform player; // Assign in Inspector or auto-find
    public Transform shadow; // Assign in Inspector or auto-find
    public float minX = 0f; // Set to your level's min X
    public float maxX = 89f;  // Set to your level's max X

    void Awake()
    {
        // Auto-find by tag if not assigned in Inspector
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }
        if (shadow == null)
        {
            GameObject shadowObj = GameObject.FindGameObjectWithTag("Shadow");
            if (shadowObj != null)
                shadow = shadowObj.transform;
        }
    }

    void Start()
    {
        ShowProgressBars(); // Show progress bars when level starts
    }

    void Update()
    {
        if (playerProgressBar != null && player != null)
        {
            playerProgressBar.value = Mathf.Lerp(0, 100, Mathf.InverseLerp(minX, maxX, player.position.x));
        }
        if (shadowProgressBar != null && shadow != null)
        {
            shadowProgressBar.value = Mathf.Lerp(0, 100, Mathf.InverseLerp(minX, maxX, shadow.position.x));
        }
    }

    public void ShowProgressBars()
    {
        if (playerProgressBar != null)
            playerProgressBar.gameObject.SetActive(true);
        if (shadowProgressBar != null)
            shadowProgressBar.gameObject.SetActive(true);
    }

    public void HideProgressBars()
    {
        if (playerProgressBar != null)
            playerProgressBar.gameObject.SetActive(false);
        if (shadowProgressBar != null)
            shadowProgressBar.gameObject.SetActive(false);
    }
}