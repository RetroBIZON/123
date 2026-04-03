using UnityEngine;

public class Rotator : MonoBehaviour
{
    [Header("Настройки вращения")]
    [Tooltip("Скорость вращения (градусов в секунду)")]
    public float rotationSpeed = 100f;
    
    [Tooltip("Ось вращения")]
    public Vector3 rotationAxis = Vector3.up;  // ← ИЗМЕНЕНО: теперь Y (вверх)
    
    [Tooltip("Вращать по часовой стрелке")]
    public bool clockwise = true;
    
    [Header("Эффекты (опционально)")]
    public AudioClip rotationSound;
    public ParticleSystem rotationParticles;
    
    private AudioSource audioSource;
    private bool isRotating = true;
    
    void Start()
    {
        if (rotationSound != null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.clip = rotationSound;
            audioSource.loop = true;
            audioSource.playOnAwake = false;
        }
        
        if (rotationParticles != null)
        {
            rotationParticles.Play();
        }
    }
    
    void Update()
    {
        if (isRotating)
        {
            float direction = clockwise ? 1f : -1f;
            // Вращаем вокруг оси Y (вертикально)
            transform.Rotate(rotationAxis * direction * rotationSpeed * Time.deltaTime, Space.World);
        }
        
        // Звук
        if (audioSource != null && isRotating && !audioSource.isPlaying)
        {
            audioSource.Play();
        }
        else if (audioSource != null && !isRotating && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }
    
    public void StartRotation()
    {
        isRotating = true;
        if (rotationParticles != null) rotationParticles.Play();
    }
    
    public void StopRotation()
    {
        isRotating = false;
        if (rotationParticles != null) rotationParticles.Stop();
    }
}