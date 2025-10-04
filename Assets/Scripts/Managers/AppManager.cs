using System.Collections.Generic;
using UnityEngine;

public class AppManager : MonoBehaviour
{
    [Header("API Configuration")]
    public string geminiApiKey = "";
    
    [Header("Managers")]
    public ARController arController;
    public UIManager uiManager;
    
    [Header("Settings")]
    public bool showDebugInfo = true;
    
    private GeminiService geminiService;
    private List<Memory> memories = new List<Memory>();
    
    void Awake()
    {
        // Ensure app doesn't sleep
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        
        // Set target framerate
        Application.targetFrameRate = 60;
    }
    
    void Start()
    {
        // Initialize services
        geminiService = new GeminiService(geminiApiKey);
        
        // Find managers if not assigned
        if (arController == null)
            arController = FindObjectOfType<ARController>();
            
        if (uiManager == null)
            uiManager = FindObjectOfType<UIManager>();
        
        // Validate setup
        if (string.IsNullOrEmpty(geminiApiKey))
        {
            Debug.LogWarning("⚠️ Gemini API Key is not set! AI features will not work.");
            ShowMessage("API Key Missing", "Please set your Gemini API key in AppManager.");
        }
        
        // Load saved memories
        LoadMemories();
        
        ShowMessage("AR Memory Journal", "Point your camera at a flat surface and tap to place a memory.");
    }
    
    public void OnMemoryCreated(Memory memory)
    {
        memories.Add(memory);
        SaveMemories();
        
        if (uiManager != null)
        {
            uiManager.ShowMemoryEditor(memory, OnMemorySaved);
        }
    }
    
    void OnMemorySaved(Memory memory)
    {
        SaveMemories();
        
        // Generate AI description if needed
        if (geminiService != null && !string.IsNullOrEmpty(memory.title))
        {
            StartCoroutine(geminiService.GenerateMemoryEnhancement(memory, (enhanced) =>
            {
                if (enhanced != null)
                {
                    int index = memories.FindIndex(m => m.id == memory.id);
                    if (index >= 0)
                    {
                        memories[index] = enhanced;
                        SaveMemories();
                    }
                }
            }));
        }
    }
    
    void SaveMemories()
    {
        string json = JsonUtility.ToJson(new MemoryList { memories = memories }, true);
        PlayerPrefs.SetString("SavedMemories", json);
        PlayerPrefs.Save();
        
        if (showDebugInfo)
            Debug.Log($"Saved {memories.Count} memories");
    }
    
    void LoadMemories()
    {
        string json = PlayerPrefs.GetString("SavedMemories", "");
        if (!string.IsNullOrEmpty(json))
        {
            try
            {
                MemoryList list = JsonUtility.FromJson<MemoryList>(json);
                memories = list.memories;
                
                if (showDebugInfo)
                    Debug.Log($"Loaded {memories.Count} memories");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Failed to load memories: {e.Message}");
            }
        }
    }
    
    void ShowMessage(string title, string message)
    {
        if (uiManager != null)
        {
            uiManager.ShowMessage(title, message);
        }
        
        if (showDebugInfo)
            Debug.Log($"{title}: {message}");
    }
    
    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            SaveMemories();
        }
    }
}

[System.Serializable]
public class MemoryList
{
    public List<Memory> memories = new List<Memory>();
}

