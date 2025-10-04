using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject messagePanel;
    public GameObject memoryEditorPanel;
    public GameObject memoryDetailsPanel;
    
    [Header("Message Panel")]
    public TextMeshProUGUI messageTitleText;
    public TextMeshProUGUI messageBodyText;
    public Button messageCloseButton;
    
    [Header("Memory Editor")]
    public TMP_InputField titleInput;
    public TMP_InputField descriptionInput;
    public TMP_InputField locationInput;
    public Button saveButton;
    public Button cancelButton;
    
    [Header("Memory Details")]
    public TextMeshProUGUI detailsTitleText;
    public TextMeshProUGUI detailsDescriptionText;
    public TextMeshProUGUI detailsLocationText;
    public TextMeshProUGUI detailsTimestampText;
    public Button detailsCloseButton;
    
    private Memory currentEditingMemory;
    private Action<Memory> onMemorySaveCallback;
    
    void Start()
    {
        // Hide all panels initially
        if (messagePanel != null) messagePanel.SetActive(false);
        if (memoryEditorPanel != null) memoryEditorPanel.SetActive(false);
        if (memoryDetailsPanel != null) memoryDetailsPanel.SetActive(false);
        
        // Setup button listeners
        if (messageCloseButton != null)
            messageCloseButton.onClick.AddListener(HideMessage);
            
        if (saveButton != null)
            saveButton.onClick.AddListener(OnSaveButtonClicked);
            
        if (cancelButton != null)
            cancelButton.onClick.AddListener(OnCancelButtonClicked);
            
        if (detailsCloseButton != null)
            detailsCloseButton.onClick.AddListener(HideMemoryDetails);
    }
    
    public void ShowMessage(string title, string message, float autoDismissTime = 3f)
    {
        if (messagePanel == null) return;
        
        if (messageTitleText != null)
            messageTitleText.text = title;
            
        if (messageBodyText != null)
            messageBodyText.text = message;
        
        messagePanel.SetActive(true);
        
        if (autoDismissTime > 0)
        {
            Invoke(nameof(HideMessage), autoDismissTime);
        }
    }
    
    void HideMessage()
    {
        if (messagePanel != null)
            messagePanel.SetActive(false);
    }
    
    public void ShowMemoryEditor(Memory memory, Action<Memory> onSave)
    {
        if (memoryEditorPanel == null) return;
        
        currentEditingMemory = memory;
        onMemorySaveCallback = onSave;
        
        if (titleInput != null)
            titleInput.text = memory.title;
            
        if (descriptionInput != null)
            descriptionInput.text = memory.description;
            
        if (locationInput != null)
            locationInput.text = memory.location ?? "";
        
        memoryEditorPanel.SetActive(true);
    }
    
    void OnSaveButtonClicked()
    {
        if (currentEditingMemory != null)
        {
            currentEditingMemory.title = titleInput?.text ?? "";
            currentEditingMemory.description = descriptionInput?.text ?? "";
            currentEditingMemory.location = locationInput?.text ?? "";
            
            onMemorySaveCallback?.Invoke(currentEditingMemory);
        }
        
        HideMemoryEditor();
    }
    
    void OnCancelButtonClicked()
    {
        HideMemoryEditor();
    }
    
    void HideMemoryEditor()
    {
        if (memoryEditorPanel != null)
            memoryEditorPanel.SetActive(false);
        
        currentEditingMemory = null;
        onMemorySaveCallback = null;
    }
    
    public void ShowMemoryDetails(Memory memory)
    {
        if (memoryDetailsPanel == null) return;
        
        if (detailsTitleText != null)
            detailsTitleText.text = memory.title;
            
        if (detailsDescriptionText != null)
            detailsDescriptionText.text = memory.description;
            
        if (detailsLocationText != null)
            detailsLocationText.text = $"📍 {memory.location ?? "Unknown Location"}";
            
        if (detailsTimestampText != null)
            detailsTimestampText.text = $"🕐 {memory.timestamp}";
        
        memoryDetailsPanel.SetActive(true);
    }
    
    void HideMemoryDetails()
    {
        if (memoryDetailsPanel != null)
            memoryDetailsPanel.SetActive(false);
    }
}

