using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class PrefabCreator : MonoBehaviour
{
    [SerializeField] private GameObject dragonPrefab;

    [SerializeField] private Vector3 dragonPrefabOffset;

    private ARTrackedImageManager arTrackedImageManager;
    private Dictionary<TrackableId, List<GameObject>> spawnedObjects = new();

    private void Awake()
    {
        arTrackedImageManager = GetComponent<ARTrackedImageManager>();
    }

    private void OnEnable()
    {
        if (arTrackedImageManager != null)
        {
            arTrackedImageManager.trackablesChanged.AddListener(OnTrackablesChanged);
        }
    }

    private void OnDisable()
    {
        if (arTrackedImageManager != null)
        {
            arTrackedImageManager.trackablesChanged.RemoveListener(OnTrackablesChanged);
        }
    }

    private void OnTrackablesChanged(ARTrackablesChangedEventArgs<ARTrackedImage> eventArgs)
    {
        foreach (ARTrackedImage image in eventArgs.added)
        {
            CreatePrefabs(image);
        }

        foreach (ARTrackedImage image in eventArgs.updated)
        {
            UpdatePrefabsPosition(image);
        }
    }

    private void CreatePrefabs(ARTrackedImage image)
    {
        if (!spawnedObjects.ContainsKey(image.trackableId))
        {
            spawnedObjects[image.trackableId] = new List<GameObject>();
        }

        // Спавнимо дракона
        GameObject dragon = Instantiate(dragonPrefab, image.transform.position + dragonPrefabOffset, image.transform.rotation);
        dragon.transform.SetParent(image.transform);
        spawnedObjects[image.trackableId].Add(dragon);
    }

    private void UpdatePrefabsPosition(ARTrackedImage image)
    {
        if (spawnedObjects.TryGetValue(image.trackableId, out List<GameObject> existingObjects))
        {
            // Dragon Position & Rotation
            if (existingObjects.Count > 0)
            {
                existingObjects[0].transform.position = image.transform.position + dragonPrefabOffset;
                existingObjects[0].transform.rotation = image.transform.rotation;
            }
        }
    }
}