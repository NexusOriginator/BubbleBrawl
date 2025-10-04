using UnityEngine;

public class AudioManager : MonoBehaviour
{
    //PopBubble
    [Header("Pop Bubble")]
    [SerializeField] private AudioSource audioSourcePop;
    [SerializeField] private AudioClip audioClipPopBubble;

    //ShootBubble
    [Header("Shoot Bubble")]
    [SerializeField] private AudioSource audioSourceShoot;
    [SerializeField] private AudioClip audioClipShootBubble;

    //HealthBubble
    [Header("Health Bubble")]
    [SerializeField] private AudioSource audioSourceHealth;
    [SerializeField] private AudioClip audioClipHealthBubble;

    //HurtBubble
    [Header("Hurt Duck")]
    [SerializeField] private AudioSource audioSourceHurtDuck;
    [SerializeField] private AudioClip audioClipHurtDuck;

    private void Start()
    {
        if (audioSourcePop != null && audioClipPopBubble != null)
        {
            audioSourcePop.clip = audioClipPopBubble;
        }

        if (audioSourceShoot != null && audioClipShootBubble != null)
        {
            audioSourceShoot.clip = audioClipShootBubble;
        }

        if (audioSourceHealth != null && audioClipHealthBubble != null)
        {
            audioSourceHealth.clip = audioClipHealthBubble;
        }

        if (audioSourceHurtDuck != null && audioClipHurtDuck != null)
        {
            audioSourceHurtDuck.clip = audioClipHurtDuck;
        }
    }

    // Bubble Pop
    public void PlayCueBubblePop()
    {
        if (audioSourcePop != null)
        {
            audioSourcePop.Play();
        }
        else
        {
            UnityEngine.Debug.LogWarning("No AudioSource is assigned or found!");
        }
    }

    // Bubble Shoot
    public void PlayCueBubbleShoot()
    {
        if (audioSourceShoot != null)
        {
            audioSourceShoot.Play();
        }
        else
        {
            UnityEngine.Debug.LogWarning("No AudioSource is assigned or found!");
        }
    }

    //Health Bubble
    public void PlayCuePickUPHealthBubble()
    {
        if (audioSourceHealth != null)
        {
            audioSourceHealth.Play();
        }
        else
        {
            UnityEngine.Debug.LogWarning("No AudioSource is assigned or found!");
        }
    }

    //Hurt Duck
    public void PlayCueHurtDuck()
    {
        if (audioSourceHurtDuck != null)
        {
            audioSourceHurtDuck.Play();
        }
        else
        {
            UnityEngine.Debug.LogWarning("No AudioSource is assigned or found!");
        }
    }
}