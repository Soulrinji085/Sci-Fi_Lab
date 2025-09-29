using UnityEngine;

public class WarrokAnimation : MonoBehaviour
{
    Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }
    public void IdleAnim()
    {
        anim.SetInteger("State", 0);
    }

    public void WalkingAnim()
    {
        anim.SetInteger("State", 1);
    }

    public void FlairAnime()
    {
        anim.SetInteger("State", 2);
    }

    public void KickAnime()
    {
        anim.SetInteger("State", 3);
    }

    public void Quit()
    {
        Application.Quit();
    }

}
