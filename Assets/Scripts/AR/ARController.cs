using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARController : MonoBehaviour
{
    [Header("AR Components")]
    public ARRaycastManager raycastManager;
    public ARPlaneManager planeManager;
    public ARAnchorManager anchorManager;
    public Camera arCamera;
    
    [Header("Prefabs")]
    public GameObject memoryPinPrefab;
    public GameObject distantPinIndicatorPrefab; // For pins far away
    
    [Header("Anchor Persistence Settings")]
    public bool persistAnchorsAcrossSession = true;
    public float maxVisibilityDistance = 50f; // Show pins up to 50 meters away
    public bool showDistantIndicators = true;
    public float distantIndicatorDistance = 10f; // Show arrows for pins beyond 10m
    
    [Header("Settings")]
    public float minDistanceBetweenPins = 0.3f;
    
    private List<ARRaycastHit> hits = new List<ARRaycastHit>();
    private List<GameObject> spawnedPins = new List<GameObject>();
    private Dictionary<string, ARAnchor> activeAnchors = new Dictionary<string, ARAnchor>();
    private Dictionary<string, GameObject> anchorToPinMap = new Dictionary<string, GameObject>();
    private AppManager appManager;
    
    void Start()
    {
        appManager = FindObjectOfType<AppManager>();
        
        if (raycastManager == null)
            raycastManager = GetComponent<ARRaycastManager>();
        
        if (planeManager == null)
            planeManager = GetComponent<ARPlaneManager>();
            
        if (anchorManager == null)
            anchorManager = GetComponent<ARAnchorManager>();
            
        if (arCamera == null)
            arCamera = Camera.main;
    }
    
    void Update()
    {
        // Check for touch input
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            
            if (touch.phase == TouchPhase.Began)
            {
                HandleTouch(touch.position);
            }
        }
        
        // For testing in Unity Editor with mouse
        #if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0))
        {
            HandleTouch(Input.mousePosition);
        }
        #endif
        
        // Update pin visibility and distant indicators based on camera distance
        UpdatePinVisibility();
    }
    
    void UpdatePinVisibility()
    {
        if (arCamera == null) return;
        
        Vector3 cameraPos = arCamera.transform.position;
        
        foreach (var pin in spawnedPins)
        {
            if (pin == null) continue;
            
            float distance = Vector3.Distance(cameraPos, pin.transform.position);
            MemoryPin pinComponent = pin.GetComponent<MemoryPin>();
            
            if (distance > maxVisibilityDistance)
            {
                // Too far - hide completely
                pin.SetActive(false);
            }
            else if (distance > distantIndicatorDistance && showDistantIndicators)
            {
                // Show as distant indicator (smaller, simplified)
                pin.SetActive(true);
                if (pinComponent != null)
                {
                    pinComponent.SetDistantMode(true, distance);
                }
            }
            else
            {
                // Normal visibility
                pin.SetActive(true);
                if (pinComponent != null)
                {
                    pinComponent.SetDistantMode(false, distance);
                }
            }
        }
    }
    
    void HandleTouch(Vector2 screenPosition)
    {
        // Perform raycast against AR planes
        if (raycastManager.Raycast(screenPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;
            
            // Check if location is too close to existing pins
            if (!IsTooCloseToExistingPin(hitPose.position))
            {
                PlaceMemoryPin(hitPose);
            }
            else
            {
                Debug.Log("Too close to existing pin. Try a different location.");
            }
        }
    }
    
    bool IsTooCloseToExistingPin(Vector3 position)
    {
        foreach (GameObject pin in spawnedPins)
        {
            if (pin != null && Vector3.Distance(pin.transform.position, position) < minDistanceBetweenPins)
            {
                return true;
            }
        }
        return false;
    }
    
    void PlaceMemoryPin(Pose hitPose)
    {
        // Create anchor for persistence
        ARAnchor anchor = anchorManager.AddAnchor(hitPose);
        
        if (anchor != null)
        {
            string anchorId = anchor.trackableId.ToString();
            
            // Instantiate memory pin at anchor position
            GameObject pin = Instantiate(memoryPinPrefab, hitPose.position, hitPose.rotation);
            pin.transform.parent = anchor.transform;
            spawnedPins.Add(pin);
            
            // Track anchor and pin relationship
            activeAnchors[anchorId] = anchor;
            anchorToPinMap[anchorId] = pin;
            
            // Create memory data
            Memory newMemory = new Memory("New Memory", "Tap to add details", hitPose.position);
            newMemory.anchorId = anchorId;
            
            // Setup pin component
            MemoryPin pinComponent = pin.GetComponent<MemoryPin>();
            if (pinComponent != null)
            {
                pinComponent.Initialize(newMemory, this);
            }
            
            // Notify app manager
            if (appManager != null)
            {
                appManager.OnMemoryCreated(newMemory);
            }
            
            Debug.Log($"✅ Memory pin placed at {hitPose.position}");
            Debug.Log($"📍 Total anchors tracked: {activeAnchors.Count}");
        }
    }
    
    public void RemovePin(GameObject pin)
    {
        if (spawnedPins.Contains(pin))
        {
            // Find and remove anchor
            string anchorIdToRemove = null;
            foreach (var kvp in anchorToPinMap)
            {
                if (kvp.Value == pin)
                {
                    anchorIdToRemove = kvp.Key;
                    break;
                }
            }
            
            if (anchorIdToRemove != null)
            {
                anchorToPinMap.Remove(anchorIdToRemove);
                if (activeAnchors.ContainsKey(anchorIdToRemove))
                {
                    Destroy(activeAnchors[anchorIdToRemove].gameObject);
                    activeAnchors.Remove(anchorIdToRemove);
                }
            }
            
            spawnedPins.Remove(pin);
            Destroy(pin);
            
            Debug.Log($"📍 Removed pin. Total anchors: {activeAnchors.Count}");
        }
    }
    
    public void TogglePlaneVisualization(bool show)
    {
        if (planeManager != null)
        {
            planeManager.enabled = show;
            foreach (var plane in planeManager.trackables)
            {
                plane.gameObject.SetActive(show);
            }
        }
    }
    
    // Get all memory locations for map/list view
    public List<MemoryPin> GetAllMemoryPins()
    {
        List<MemoryPin> pins = new List<MemoryPin>();
        foreach (GameObject pinObj in spawnedPins)
        {
            if (pinObj != null)
            {
                MemoryPin pin = pinObj.GetComponent<MemoryPin>();
                if (pin != null)
                {
                    pins.Add(pin);
                }
            }
        }
        return pins;
    }
    
    // Get count of active anchors
    public int GetActiveAnchorCount()
    {
        return activeAnchors.Count;
    }
    
    // Find pin by anchor ID
    public GameObject GetPinByAnchorId(string anchorId)
    {
        if (anchorToPinMap.ContainsKey(anchorId))
        {
            return anchorToPinMap[anchorId];
        }
        return null;
    }
}

