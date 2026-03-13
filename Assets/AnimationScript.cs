using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class AnimationScript : MonoBehaviour
{
    [SerializeField] public Animator animator;
    public bool pooped = false;

    [SerializeField] private GameObject buttons;


    public void StartEatAnimation()
    {
        if (pooped == false)
        {
            animator.SetBool("isEating", true);
            animator.SetBool("cleanupTriggered", false);
            pooped = true;
        }
        else if (pooped == true)
        {
            animator.SetBool("cleanupTriggered", true);
            animator.SetBool("isEating", false);
            pooped = false;
        }

    }

}
