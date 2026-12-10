using UnityEngine;

public class animController : MonoBehaviour
{

    public Animator anim;

    // Use this for initialization
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        //animations for opening and closing the transition door
        if (Input.GetKeyDown("1"))
        {
            anim.Play("TransitionDoor_swingAnim");
        }
        if (Input.GetKeyDown("2"))
        {
            anim.Play("TransitionDoor_closeAnim");
        }
    }
}