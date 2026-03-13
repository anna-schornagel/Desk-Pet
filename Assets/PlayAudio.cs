using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayAudio : MonoBehaviour
{
    [SerializeField] public AudioSource eatingInitiatedSound;
    [SerializeField] public AudioSource eatingSound;
    [SerializeField] public AudioSource doneEatingSound;
    [SerializeField] public AudioSource cleanupSuccessSound;
    [SerializeField] public AudioSource cleanupSound;
    [SerializeField] public AudioSource trashBaggedSound;
    
    [SerializeField] public AudioSource soundOn;
    [SerializeField] public AudioSource soundOff;
    
    private bool sfxOn = true;
    public float soundDelay = 1;


    public void PlayEatingInitiatedSound()
    {
        eatingInitiatedSound.Play();
    }

    public void PlayEatingSound()
    {
        eatingSound.Play();
    }

    public void PlayDoneEatingSound()
    {
        doneEatingSound.Play();
    }

    public void PlayCleanupSuccessSound()
    {
        cleanupSuccessSound.Play();
    }

    public void PlayCleanupSound()
    {
        cleanupSound.Play();
    }

    public void PlayTrashBaggedSound()
    {
        trashBaggedSound.Play();
    }

    public void PlaySoundOn()
    {
        soundOn.Play();
    }

    public void PlaySoundOff()
    {
        soundOff.Play();
    }

    public void ToggleSound()
    {
        if (sfxOn == true)
        {
            PlaySoundOff();
            sfxOn = false;
            StartCoroutine(DisableSoundAfterDelay());

        }

        else if (sfxOn == false)
        {
            AudioListener.pause = false;
            AudioListener.volume = 1;
            PlaySoundOn();
            sfxOn = true;

        }
    }

    private IEnumerator DisableSoundAfterDelay()
    {
        yield return new WaitForSeconds(soundDelay);
        AudioListener.volume = 0;
        sfxOn = false;
    }
}
