using UnityEngine;

public class DoorControler : MonoBehaviour
{
    public Animator doorLeft;
    public Animator doorRight;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            doorLeft.SetInteger("DoorState", 1);
            doorRight.SetInteger("DoorState", 1);

        }
        
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            doorLeft.SetInteger("DoorState", 0);
            doorRight.SetInteger("DoorState", 0);
        }
         
    }

   
}
