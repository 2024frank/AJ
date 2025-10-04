using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;

public class GeminiService
{
    private string apiKey;
    private const string API_URL = "https://generativelanguage.googleapis.com/v1beta/models/gemini-pro:generateContent";
    
    public GeminiService(string key)
    {
        apiKey = key;
    }
    
    public IEnumerator GenerateMemoryEnhancement(Memory memory, Action<Memory> callback)
    {
        if (string.IsNullOrEmpty(apiKey))
        {
            Debug.LogWarning("Gemini API key not set");
            callback?.Invoke(null);
            yield break;
        }
        
        string prompt = $@"Enhance this memory with a poetic, meaningful description:
Title: {memory.title}
Current Description: {memory.description}
Location: {memory.location}
Date: {memory.timestamp}

Provide a brief, emotional, and meaningful enhancement (2-3 sentences max).";

        var requestData = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            }
        };
        
        string jsonData = JsonConvert.SerializeObject(requestData);
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
        
        string url = $"{API_URL}?key={apiKey}";
        using (UnityWebRequest request = new UnityWebRequest(url, "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            
            yield return request.SendWebRequest();
            
            if (request.result == UnityWebRequest.Result.Success)
            {
                try
                {
                    var response = JsonConvert.DeserializeObject<GeminiResponse>(request.downloadHandler.text);
                    if (response?.candidates != null && response.candidates.Length > 0)
                    {
                        string enhancedText = response.candidates[0].content.parts[0].text;
                        memory.description = enhancedText;
                        callback?.Invoke(memory);
                    }
                    else
                    {
                        callback?.Invoke(null);
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError($"Failed to parse Gemini response: {e.Message}");
                    callback?.Invoke(null);
                }
            }
            else
            {
                Debug.LogError($"Gemini API Error: {request.error}");
                callback?.Invoke(null);
            }
        }
    }
    
    [Serializable]
    private class GeminiResponse
    {
        public Candidate[] candidates;
    }
    
    [Serializable]
    private class Candidate
    {
        public Content content;
    }
    
    [Serializable]
    private class Content
    {
        public Part[] parts;
    }
    
    [Serializable]
    private class Part
    {
        public string text;
    }
}

