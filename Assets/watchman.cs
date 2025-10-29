using System.Collections;
using UnityEngine;

public class watchman : MonoBehaviour
{
    private Animator anim;
    private bool back = true;
    [SerializeField] private float interval = 5f;

    private void Start()
    {
        anim = GetComponent<Animator>();
        StartCoroutine(AnimateLoop());
    }

    private IEnumerator AnimateLoop()
    {
        while (true)
        {
            back = !back;                   // Toggle direction
            anim.SetBool("back", back);     // Update Animator parameter

            yield return new WaitForSeconds(interval);
        }
    }
}
