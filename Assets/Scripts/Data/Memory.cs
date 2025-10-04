using System;
using UnityEngine;

[Serializable]
public class Memory
{
    public string id;
    public string title;
    public string description;
    public string location;
    public string timestamp;
    public Vector3 worldPosition;
    public string anchorId;
    public string imageUrl;
    
    public Memory(string title, string description, Vector3 position)
    {
        this.id = Guid.NewGuid().ToString();
        this.title = title;
        this.description = description;
        this.worldPosition = position;
        this.timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
    }
}

