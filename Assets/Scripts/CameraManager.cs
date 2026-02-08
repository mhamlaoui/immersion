using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [Header("Camera States")]
    public Transform menuPosition;      // Position de la caméra pour le menu
    public Transform playerTarget;      // Le joueur à suivre
    
    [Header("Menu Settings")]
    public Vector3 menuCameraPosition = new Vector3(0, 0, -10);
    public float menuCameraSize = 5f;
    
    [Header("Game Settings")]
    public Vector3 gameOffset = new Vector3(0, 2, 0);
    public float gameCameraSize = 5f;
    public float smoothSpeed = 0.125f;
    
    [Header("Transition")]
    public float transitionSpeed = 2f;
    
    private Camera cam;
    private SmoothCameraFollow2D cameraFollow;
    private bool isInGame = false;
    private bool isTransitioning = false;
    
    public enum CameraState
    {
        Menu,
        Game,
        Transitioning
    }
    
    private CameraState currentState = CameraState.Menu;
    
    void Start()
    {
        cam = GetComponent<Camera>();
        cameraFollow = GetComponent<SmoothCameraFollow2D>();
        
        // Commencer sur le menu
        SetMenuMode();
    }
    
    void Update()
    {
        if (currentState == CameraState.Transitioning)
        {
            HandleTransition();
        }
    }
    
    public void SetMenuMode()
    {
        currentState = CameraState.Menu;
        isInGame = false;
        
        // Désactiver le suivi de caméra
        if (cameraFollow != null)
            cameraFollow.enabled = false;
        
        // Positionner la caméra sur le menu
        transform.position = menuCameraPosition;
        cam.orthographicSize = menuCameraSize;
        
        Debug.Log("Caméra en mode Menu");
    }
    
    public void StartGameTransition()
    {
        if (playerTarget == null)
        {
            Debug.LogError("PlayerTarget non assigné ! Impossible de démarrer la transition.");
            return;
        }
        
        currentState = CameraState.Transitioning;
        isTransitioning = true;
        
        Debug.Log("Début de la transition vers le jeu");
    }
    
    private void HandleTransition()
    {
        // Position cible : joueur + offset
        Vector3 targetPosition = playerTarget.position + gameOffset;
        targetPosition.z = -10; // Garder la profondeur de caméra
        
        // Transition douce vers la position du joueur
        transform.position = Vector3.Lerp(transform.position, targetPosition, transitionSpeed * Time.deltaTime);
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, gameCameraSize, transitionSpeed * Time.deltaTime);
        
        // Vérifier si la transition est terminée
        float distance = Vector3.Distance(transform.position, targetPosition);
        float sizeDistance = Mathf.Abs(cam.orthographicSize - gameCameraSize);
        
        if (distance < 0.1f && sizeDistance < 0.1f)
        {
            // Transition terminée, activer le suivi
            SetGameMode();
        }
    }
    
    public void SetGameMode()
    {
        currentState = CameraState.Game;
        isInGame = true;
        isTransitioning = false;
        
        // Activer le suivi de caméra
        if (cameraFollow != null)
        {
            cameraFollow.target = playerTarget;
            cameraFollow.offset = gameOffset;
            cameraFollow.smoothSpeed = smoothSpeed;
            cameraFollow.enabled = true;
        }
        
        Debug.Log("Caméra en mode Jeu - Suivi du joueur activé");
    }
    
    // Méthodes publiques pour contrôler la caméra
    public void SwitchToMenu()
    {
        SetMenuMode();
    }
    
    public void SwitchToGame()
    {
        if (playerTarget != null)
        {
            StartGameTransition();
        }
        else
        {
            Debug.LogError("Impossible de passer en mode jeu : PlayerTarget non assigné");
        }
    }
    
    // Méthode pour assigner le joueur dynamiquement
    public void SetPlayerTarget(Transform player)
    {
        playerTarget = player;
        Debug.Log($"PlayerTarget assigné : {player.name}");
    }
    
    // Getters pour l'état actuel
    public bool IsInMenu() { return currentState == CameraState.Menu; }
    public bool IsInGame() { return currentState == CameraState.Game; }
    public bool IsTransitioning() { return currentState == CameraState.Transitioning; }
} 