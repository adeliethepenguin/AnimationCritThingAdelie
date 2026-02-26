using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    public Animator lyn;

    

    // Update is called once per frame
    void Update()
    {
            

        if (Input.GetAxis("Horizontal") !=0 || Input.GetAxis("Vertical")!=0)
        {

        }
    }

    void StartWalking()
    {
        lyn.SetBool("Walking", true);
    }

    void StopWalking()
    {
        lyn.SetBool("Walking", false);
    }
}
