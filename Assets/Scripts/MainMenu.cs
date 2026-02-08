using UnityEngine;
using UnityEngine.UI;

public class FullscreenBackground : MonoBehaviour
{
    private RectTransform rectTransform;
    private Image backgroundImage;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        backgroundImage = GetComponent<Image>();
        
        SetupFullscreen();
    }

    void SetupFullscreen()
    {
        // Forcer l'image à prendre tout l'écran
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.one;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;
        
        // Désactiver preserve aspect
        backgroundImage.preserveAspect = false;
        backgroundImage.type = Image.Type.Simple;
    }

    void Update()
    {
        // S'assurer que l'image reste fullscreen
        if (rectTransform.sizeDelta != Vector2.zero)
        {
            rectTransform.sizeDelta = Vector2.zero;
        }
    }
}

public class MainMenu : MonoBehaviour
{
    [Header("References")]
    public CameraManager cameraManager;
    public GameObject menuUI;           // Interface du menu
    public GameObject gameUI;           // Interface du jeu (si vous en avez une)
    public GameObject player;           // Le joueur à activer
    
    [Header("Input")]
    public KeyCode startGameKey = KeyCode.Space;
    
    void Start()
    {
        // S'assurer que le menu est actif au début
        ShowMenu();
    }
    
    void Update()
    {
        // Démarrer le jeu avec la touche Espace (ou autre)
        if (Input.GetKeyDown(startGameKey) && cameraManager.IsInMenu())
        {
            StartGame();
        }
        
        // Retour au menu avec Escape (optionnel)
        if (Input.GetKeyDown(KeyCode.Escape) && cameraManager.IsInGame())
        {
            ReturnToMenu();
        }
    }
    
    public void StartGame()
    {
        Debug.Log("Démarrage du jeu...");
        
        // Activer le joueur s'il était désactivé
        if (player != null)
        {
            player.SetActive(true);
            
            // Assigner le joueur au CameraManager
            cameraManager.SetPlayerTarget(player.transform);
        }
        
        // Masquer le menu UI
        if (menuUI != null)
            menuUI.SetActive(false);
        
        // Afficher le game UI
        if (gameUI != null)
            gameUI.SetActive(true);
        
        // Démarrer la transition de caméra
        cameraManager.SwitchToGame();
    }
    
    public void ReturnToMenu()
    {
        Debug.Log("Retour au menu...");
        
        // Désactiver le joueur (optionnel)
        if (player != null)
            player.SetActive(false);
        
        // Afficher le menu UI
        if (menuUI != null)
            menuUI.SetActive(true);
        
        // Masquer le game UI
        if (gameUI != null)
            gameUI.SetActive(false);
        
        // Retourner la caméra au menu
        cameraManager.SwitchToMenu();
    }
    
    // Méthodes pour les boutons UI (si vous utilisez des boutons)
    public void OnStartButtonClicked()
    {
        StartGame();
    }
    
    public void OnQuitButtonClicked()
    {
        Debug.Log("Quitter le jeu");
        Application.Quit();
    }
    
    private void ShowMenu()
    {
        // Configuration initiale du menu
        if (menuUI != null)
            menuUI.SetActive(true);
        
        if (gameUI != null)
            gameUI.SetActive(false);
        
        // Le joueur peut être désactivé au début (optionnel)
        // if (player != null)
        //     player.SetActive(false);
    }
}
