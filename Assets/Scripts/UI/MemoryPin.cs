using UnityEngine;
using TMPro;

public class MemoryPin : MonoBehaviour
{
    [Header("Visual Settings")]
    public float pulseSpeed = 2f;
    public float pulseScale = 0.1f;
    public Color defaultColor = new Color(0.5f, 0.3f, 0.8f); // Purple
    public Color selectedColor = new Color(1f, 0.5f, 0.8f); // Pink
    public Color distantColor = new Color(0.3f, 0.5f, 0.8f, 0.5f); // Translucent blue
    
    [Header("Distant Mode Settings")]
    public float distantScaleMultiplier = 0.5f; // Smaller when far
    public GameObject distanceLabel; // Optional: shows distance in meters
    
    private Memory memoryData;
    private ARController arController;
    private Vector3 originalScale;
    private Renderer pinRenderer;
    private bool isSelected = false;
    private bool isInDistantMode = false;
    private TextMeshPro distanceText;
    
    void Start()
    {
        originalScale = transform.localScale;
        pinRenderer = GetComponentInChildren<Renderer>();
        
        if (pinRenderer != null)
        {
            pinRenderer.material.color = defaultColor;
        }
        
        // Try to find distance label if it exists
        if (distanceLabel != null)
        {
            distanceText = distanceLabel.GetComponent<TextMeshPro>();
            distanceLabel.SetActive(false); // Hidden by default
        }
    }
    
    void Update()
    {
        // Gentle pulsing animation
        float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseScale;
        transform.localScale = originalScale * pulse;
        
        // Face the camera
        if (Camera.main != null)
        {
            Vector3 lookPos = Camera.main.transform.position;
            lookPos.y = transform.position.y;
            transform.LookAt(lookPos);
        }
    }
    
    public void Initialize(Memory memory, ARController controller)
    {
        memoryData = memory;
        arController = controller;
        gameObject.name = $"MemoryPin_{memory.id}";
    }
    
    void OnMouseDown()
    {
        OnPinTapped();
    }
    
    public void OnPinTapped()
    {
        isSelected = !isSelected;
        
        if (pinRenderer != null)
        {
            pinRenderer.material.color = isSelected ? selectedColor : defaultColor;
        }
        
        // Show memory details
        UIManager uiManager = FindObjectOfType<UIManager>();
        if (uiManager != null && memoryData != null)
        {
            uiManager.ShowMemoryDetails(memoryData);
        }
        
        Debug.Log($"Memory pin tapped: {memoryData?.title}");
    }
    
    public Memory GetMemory()
    {
        return memoryData;
    }
    
    // Set distant mode - called by ARController based on distance
    public void SetDistantMode(bool isDistant, float distance)
    {
        isInDistantMode = isDistant;
        
        if (isDistant)
        {
            // Smaller scale and different color when far away
            transform.localScale = originalScale * distantScaleMultiplier;
            
            if (pinRenderer != null && !isSelected)
            {
                pinRenderer.material.color = distantColor;
            }
            
            // Show distance label
            if (distanceLabel != null && distanceText != null)
            {
                distanceLabel.SetActive(true);
                distanceText.text = $"{distance:F0}m";
            }
        }
        else
        {
            // Normal scale and color
            // Scale is already handled in Update() with pulse
            
            if (pinRenderer != null && !isSelected)
            {
                pinRenderer.material.color = defaultColor;
            }
            
            // Hide distance label when close
            if (distanceLabel != null)
            {
                distanceLabel.SetActive(false);
            }
        }
    }
    
    // Get world position
    public Vector3 GetWorldPosition()
    {
        return transform.position;
    }
    
    // Get distance from camera
    public float GetDistanceFromCamera()
    {
        if (Camera.main != null)
        {
            return Vector3.Distance(Camera.main.transform.position, transform.position);
        }
        return 0f;
    }
}

