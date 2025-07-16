using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARImageModelLoader : MonoBehaviour
{
    private ARTrackedImageManager trackedImageManager;

    // Guarda las instancias creadas por nombre de imagen
    private Dictionary<string, GameObject> spawnedModels = new();

    void Awake()
    {
        trackedImageManager = GetComponent<ARTrackedImageManager>();
    }

    void OnEnable()
    {
        trackedImageManager.trackedImagesChanged += OnTrackedImagesChanged;
    }

    void OnDisable()
    {
        trackedImageManager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    private void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs args)
    {
        foreach (var trackedImage in args.added)
        {
            LoadModelForImage(trackedImage);
        }

        foreach (var trackedImage in args.updated)
        {
            UpdateModelVisibility(trackedImage);
        }

        foreach (var trackedImage in args.removed)
        {
            if (spawnedModels.TryGetValue(trackedImage.referenceImage.name, out GameObject model))
            {
                Destroy(model);
                spawnedModels.Remove(trackedImage.referenceImage.name);
            }
        }
    }

    private void LoadModelForImage(ARTrackedImage trackedImage)
    {
        string imageName = trackedImage.referenceImage.name;

        if (!spawnedModels.ContainsKey(imageName))
        {
            // Cargar el prefab desde Resources/Modelos/ con el mismo nombre que la imagen
            GameObject prefab = Resources.Load<GameObject>("Modelos/" + imageName);

            if (prefab != null)
            {
                GameObject model = Instantiate(prefab, trackedImage.transform);
                spawnedModels.Add(imageName, model);
            }
            else
            {
                Debug.LogWarning("No se encontró prefab para la imagen: " + imageName);
            }
        }

        UpdateModelVisibility(trackedImage);
    }

    private void UpdateModelVisibility(ARTrackedImage trackedImage)
    {
        if (spawnedModels.TryGetValue(trackedImage.referenceImage.name, out GameObject model))
        {
            model.SetActive(trackedImage.trackingState == TrackingState.Tracking);
        }
    }
}
