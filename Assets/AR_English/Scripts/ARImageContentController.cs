using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARImageContentController : MonoBehaviour
{
    [SerializeField]
    private ARTrackedImageManager trackedImageManager;

    [SerializeField]
    private GameObject cubePrefab;

    private Dictionary<TrackableId, GameObject> spawnedObjects =
        new Dictionary<TrackableId, GameObject>();

    private void OnEnable()
    {
        trackedImageManager.trackedImagesChanged += OnTrackedImagesChanged;
    }

    private void OnDisable()
    {
        trackedImageManager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    private void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs eventArgs)
    {
        // Nueva imagen detectada
        foreach (ARTrackedImage trackedImage in eventArgs.added)
        {
            CreateContentForImage(trackedImage);
        }

        // Imagen que continúa siendo detectada
        foreach (ARTrackedImage trackedImage in eventArgs.updated)
        {
            UpdateContentForImage(trackedImage);
        }

        // Imagen eliminada
        foreach (ARTrackedImage trackedImage in eventArgs.removed)
        {
            if (spawnedObjects.TryGetValue(
                trackedImage.trackableId,
                out GameObject spawnedObject))
            {
                Destroy(spawnedObject);
                spawnedObjects.Remove(trackedImage.trackableId);
            }
        }
    }

    private void CreateContentForImage(ARTrackedImage trackedImage)
    {
        string imageName = trackedImage.referenceImage.name;

        // Solo nos interesa page_A
        if (imageName != "page_A")
        {
            return;
        }

        // Evitar crear el objeto dos veces
        if (spawnedObjects.ContainsKey(trackedImage.trackableId))
        {
            return;
        }

        Debug.Log("Imagen detectada: " + imageName);

        GameObject newObject = Instantiate(cubePrefab);

        // Hacer que el objeto sea hijo de la imagen detectada
        newObject.transform.SetParent(trackedImage.transform, false);

        // Posición relativa a la imagen
        newObject.transform.localPosition = new Vector3(0, 0, 0.05f);

        // Rotación relativa
        newObject.transform.localRotation = Quaternion.identity;

        // Escala
        newObject.transform.localScale = new Vector3(0.05f, 0.05f, 0.05f);

        spawnedObjects.Add(
            trackedImage.trackableId,
            newObject
        );

        Debug.Log("Contenido de page_A creado.");
    }

    private void UpdateContentForImage(ARTrackedImage trackedImage)
    {
        // Solo nos interesa page_A
        if (trackedImage.referenceImage.name != "page_A")
        {
            return;
        }

        // Si todavía no existe el contenido, lo creamos
        if (!spawnedObjects.ContainsKey(trackedImage.trackableId))
        {
            CreateContentForImage(trackedImage);
        }
    }
}