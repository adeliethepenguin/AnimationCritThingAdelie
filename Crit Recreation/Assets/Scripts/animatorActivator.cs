using UnityEngine;

public class animatorActivator : MonoBehaviour
{
    public Animator thisanim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (thisanim == null)
        {
            thisanim = GetComponent<Animator>();
        }
    }

    public void ActivateMyLovelyAnimatorSoThatWeMayLiveABeautifulLivingLifeTogetherMyFriend()
    {
        thisanim.enabled = true;

    }
        public void UnActivate()
    {
        thisanim.enabled = false;
    }
}
