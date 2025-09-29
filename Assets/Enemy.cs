using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    NavMeshAgent agent;
    public GameObject player;
    Animator anim;
    AudioSource asource;
    public AudioClip Die;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        asource = GetComponent<AudioSource>();
    }

    void Update()
    {
        agent.SetDestination(player.transform.position);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bullet"))
        {
            asource.PlayOneShot(Die);
            agent.isStopped = true;
            anim.SetBool("Die", true);
            Destroy(gameObject, 5);
        }
    }
}