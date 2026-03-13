using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeBase : MonoBehaviour
{

    [SerializeField] public Sprite pinkGlitter;
    [SerializeField] public Sprite pinkDots;
    [SerializeField] public Sprite magentaGlitter;
    [SerializeField] public Sprite magentaDots;
    [SerializeField] public Sprite purpleGlitter;
    [SerializeField] public Sprite purpleDots;
    [SerializeField] public SpriteRenderer renderer;
    private int baseIndex = 0;

    [SerializeField] public AudioSource transitionSound;


    public void changeBase()
    {
        baseIndex++;
        if (baseIndex > 4) // excludes purple polka dots for now
        {
            baseIndex = 0;
        }


        if (baseIndex == 0)
        {
            renderer.sprite = pinkGlitter;
        }
        else if (baseIndex == 1)
        {
            renderer.sprite = pinkDots;
        }
        else if (baseIndex == 2)
        {
            renderer.sprite = magentaGlitter;
        }
        else if (baseIndex == 3)
        {
            renderer.sprite = magentaDots;
        }
        else if (baseIndex == 4)
        {
            renderer.sprite = purpleGlitter;
        }
        else if (baseIndex == 5)
        {
            renderer.sprite = purpleDots;
        }

        PlayTransitionSound();

    }

    private void PlayTransitionSound()
    {
        transitionSound.Play();
    }
}
