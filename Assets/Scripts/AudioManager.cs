using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Clips")]
    [SerializeField] private AudioClip saut;
    [SerializeField] private AudioClip double_saut;
    [SerializeField] private AudioClip feu_contact;
    [SerializeField] private AudioClip mort;
    [SerializeField] private AudioClip roulade;
    
    [Header("Volume Settings")]
    [SerializeField] private float jumpVolume = 1f;
    [SerializeField] private float doubleJumpVolume = 1f;
    [SerializeField] private float damageVolume = 0.3f;
    [SerializeField] private float deathVolume = 1f;
    [SerializeField] private float rollVolume = 0.8f;
    
    private AudioSource audioSource;
    private static AudioManager instance;
    
    public static AudioManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindObjectOfType<AudioManager>();
                if (instance == null)
                {
                    GameObject audioManagerGO = new GameObject("AudioManager");
                    instance = audioManagerGO.AddComponent<AudioManager>();
                }
            }
            return instance;
        }
    }
    
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }
    
    private void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.volume = 1f;
        audioSource.loop = false;
        audioSource.mute = false;
        audioSource.spatialBlend = 0f;
        
        LoadAudioClips();
    }
    
    private void LoadAudioClips()
    {
        if (saut == null)
        {
            saut = Resources.Load<AudioClip>("saut");
            if (saut == null)
                Debug.LogError("saut.wav not found in Resources folder!");
        }
        
        if (double_saut == null)
        {
            double_saut = Resources.Load<AudioClip>("double_saut");
            if (double_saut == null)
                Debug.LogError("double_saut.wav not found in Resources folder!");
        }
        
        if (feu_contact == null)
        {
            feu_contact = Resources.Load<AudioClip>("feu_contact");
            if (feu_contact == null)
                Debug.LogError("feu_contact.wav not found in Resources folder!");
        }
        
        if (mort == null)
        {
            mort = Resources.Load<AudioClip>("mort");
            if (mort == null)
                Debug.LogError("mort.wav not found in Resources folder!");
        }
        
        if (roulade == null)
        {
            roulade = Resources.Load<AudioClip>("roulade");
            if (roulade == null)
                Debug.LogError("roulade.wav not found in Resources folder!");
        }
    }
    
    public void PlayJumpSound()
    {
        if (saut != null && audioSource != null)
        {
            audioSource.PlayOneShot(saut, jumpVolume);
        }
    }
    
    public void PlayDoubleJumpSound()
    {
        if (double_saut != null && audioSource != null)
        {
            audioSource.PlayOneShot(double_saut, doubleJumpVolume);
        }
    }
    
    public void PlayDamageSound()
    {
        if (feu_contact != null && audioSource != null)
        {
            audioSource.PlayOneShot(feu_contact, damageVolume);
        }
    }
    
    public void PlayDeathSound()
    {
        if (mort != null && audioSource != null)
        {
            audioSource.PlayOneShot(mort, deathVolume);
        }
    }
    
    public void PlayRollSound()
    {
        if (roulade != null && audioSource != null)
        {
            audioSource.PlayOneShot(roulade, rollVolume);
        }
    }
    
    public void SetJumpVolume(float volume)
    {
        jumpVolume = Mathf.Clamp01(volume);
    }
    
    public void SetDoubleJumpVolume(float volume)
    {
        doubleJumpVolume = Mathf.Clamp01(volume);
    }
    
    public void SetDamageVolume(float volume)
    {
        damageVolume = Mathf.Clamp01(volume);
    }
    
    public void SetDeathVolume(float volume)
    {
        deathVolume = Mathf.Clamp01(volume);
    }
    
    public void SetRollVolume(float volume)
    {
        rollVolume = Mathf.Clamp01(volume);
    }
} 