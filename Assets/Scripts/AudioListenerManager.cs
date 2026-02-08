using UnityEngine;

public class AudioListenerManager : MonoBehaviour
{
    void Start()
    {
        CleanupAudioListeners();
    }

    private void CleanupAudioListeners()
    {
        // Trouver tous les AudioListeners dans la scène
        AudioListener[] listeners = FindObjectsByType<AudioListener>(FindObjectsSortMode.None);
        
        Debug.Log($"Nombre d'AudioListeners trouvés: {listeners.Length}");
        
        if (listeners.Length <= 1)
        {
            Debug.Log("Un seul AudioListener trouvé, aucun nettoyage nécessaire");
            return;
        }
        
        // Trouver la caméra principale
        Camera mainCamera = Camera.main;
        AudioListener mainCameraListener = null;
        
        if (mainCamera != null)
        {
            mainCameraListener = mainCamera.GetComponent<AudioListener>();
        }
        
        // Supprimer tous les AudioListeners sauf celui de la caméra principale
        foreach (AudioListener listener in listeners)
        {
            if (listener != mainCameraListener)
            {
                Debug.Log($"Suppression de l'AudioListener sur: {listener.gameObject.name}");
                DestroyImmediate(listener);
            }
        }
        
        // Si aucun AudioListener n'était sur la caméra principale, en ajouter un
        if (mainCameraListener == null && mainCamera != null)
        {
            mainCamera.gameObject.AddComponent<AudioListener>();
            Debug.Log("AudioListener ajouté à la caméra principale");
        }
        
        Debug.Log("Nettoyage des AudioListeners terminé");
        
        // Se supprimer après le nettoyage
        Destroy(this);
    }
}
