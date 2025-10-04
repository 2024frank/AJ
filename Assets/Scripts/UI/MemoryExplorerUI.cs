using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MemoryExplorerUI : MonoBehaviour
{
    [Header("UI Components")]
    public GameObject explorerPanel;
    public GameObject memoryListContainer;
    public GameObject memoryListItemPrefab;
    public TextMeshProUGUI anchorCountText;
    public Button toggleButton;
    public Button closeButton;
    
    [Header("Settings")]
    public bool showOnStart = false;
    public float updateInterval = 1f; // Update list every second
    
    private ARController arController;
    private bool isVisible = false;
    private float lastUpdateTime = 0f;
    private List<GameObject> listItems = new List<GameObject>();
    
    void Start()
    {
        arController = FindObjectOfType<ARController>();
        
        if (explorerPanel != null)
        {
            explorerPanel.SetActive(showOnStart);
            isVisible = showOnStart;
        }
        
        if (toggleButton != null)
        {
            toggleButton.onClick.AddListener(ToggleExplorer);
        }
        
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(HideExplorer);
        }
    }
    
    void Update()
    {
        if (isVisible && Time.time - lastUpdateTime > updateInterval)
        {
            UpdateMemoryList();
            lastUpdateTime = Time.time;
        }
    }
    
    public void ToggleExplorer()
    {
        if (isVisible)
        {
            HideExplorer();
        }
        else
        {
            ShowExplorer();
        }
    }
    
    public void ShowExplorer()
    {
        if (explorerPanel != null)
        {
            explorerPanel.SetActive(true);
            isVisible = true;
            UpdateMemoryList();
        }
    }
    
    public void HideExplorer()
    {
        if (explorerPanel != null)
        {
            explorerPanel.SetActive(false);
            isVisible = false;
        }
    }
    
    void UpdateMemoryList()
    {
        if (arController == null || memoryListContainer == null)
            return;
        
        // Clear existing list items
        foreach (GameObject item in listItems)
        {
            Destroy(item);
        }
        listItems.Clear();
        
        // Get all memory pins
        List<MemoryPin> pins = arController.GetAllMemoryPins();
        
        // Update anchor count
        if (anchorCountText != null)
        {
            anchorCountText.text = $"📍 {pins.Count} Memories Anchored";
        }
        
        // Sort by distance (closest first)
        pins.Sort((a, b) => a.GetDistanceFromCamera().CompareTo(b.GetDistanceFromCamera()));
        
        // Create list items
        foreach (MemoryPin pin in pins)
        {
            if (pin == null) continue;
            
            Memory memory = pin.GetMemory();
            if (memory == null) continue;
            
            GameObject listItem = CreateListItem(memory, pin);
            if (listItem != null)
            {
                listItems.Add(listItem);
            }
        }
    }
    
    GameObject CreateListItem(Memory memory, MemoryPin pin)
    {
        GameObject item;
        
        if (memoryListItemPrefab != null)
        {
            item = Instantiate(memoryListItemPrefab, memoryListContainer.transform);
        }
        else
        {
            // Create simple list item if no prefab provided
            item = new GameObject("MemoryListItem");
            item.transform.SetParent(memoryListContainer.transform, false);
            
            // Add layout components
            var layoutGroup = item.AddComponent<HorizontalLayoutGroup>();
            layoutGroup.padding = new RectOffset(10, 10, 5, 5);
            layoutGroup.spacing = 10;
            layoutGroup.childAlignment = TextAnchor.MiddleLeft;
            
            // Add background
            var image = item.AddComponent<Image>();
            image.color = new Color(0.2f, 0.2f, 0.3f, 0.8f);
            
            // Create text elements
            GameObject textContainer = new GameObject("TextContainer");
            textContainer.transform.SetParent(item.transform, false);
            var vertLayout = textContainer.AddComponent<VerticalLayoutGroup>();
            vertLayout.childAlignment = TextAnchor.MiddleLeft;
            
            // Title
            GameObject titleObj = new GameObject("Title");
            titleObj.transform.SetParent(textContainer.transform, false);
            var titleText = titleObj.AddComponent<TextMeshProUGUI>();
            titleText.text = memory.title;
            titleText.fontSize = 18;
            titleText.fontStyle = FontStyles.Bold;
            
            // Distance
            GameObject distObj = new GameObject("Distance");
            distObj.transform.SetParent(textContainer.transform, false);
            var distText = distObj.AddComponent<TextMeshProUGUI>();
            float distance = pin.GetDistanceFromCamera();
            distText.text = $"📏 {distance:F1}m away";
            distText.fontSize = 14;
            distText.color = new Color(0.7f, 0.7f, 0.7f);
        }
        
        // Add button to navigate to memory
        var button = item.GetComponent<Button>();
        if (button == null)
        {
            button = item.AddComponent<Button>();
        }
        
        button.onClick.AddListener(() => OnMemoryItemClicked(pin));
        
        return item;
    }
    
    void OnMemoryItemClicked(MemoryPin pin)
    {
        if (pin != null)
        {
            // Select the pin
            pin.OnPinTapped();
            
            // Optional: Add visual indicator pointing to the pin
            StartCoroutine(HighlightPin(pin.gameObject));
        }
    }
    
    System.Collections.IEnumerator HighlightPin(GameObject pinObject)
    {
        MemoryPin pin = pinObject.GetComponent<MemoryPin>();
        if (pin != null)
        {
            // Flash the pin a few times
            for (int i = 0; i < 3; i++)
            {
                // Could add a glow or scale effect here
                yield return new WaitForSeconds(0.3f);
            }
        }
    }
}

