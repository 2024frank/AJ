using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MemoryCard : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI descriptionText;
    public TextMeshProUGUI timestampText;
    public Image thumbnailImage;
    public Button cardButton;
    
    private Memory memoryData;
    
    public void SetupCard(Memory memory)
    {
        memoryData = memory;
        
        if (titleText != null)
            titleText.text = memory.title;
            
        if (descriptionText != null)
            descriptionText.text = memory.description;
            
        if (timestampText != null)
            timestampText.text = memory.timestamp;
        
        if (cardButton != null)
        {
            cardButton.onClick.AddListener(OnCardClicked);
        }
    }
    
    void OnCardClicked()
    {
        UIManager uiManager = FindObjectOfType<UIManager>();
        if (uiManager != null && memoryData != null)
        {
            uiManager.ShowMemoryDetails(memoryData);
        }
    }
}

