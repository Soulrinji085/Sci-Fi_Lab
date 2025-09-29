using UnityEngine;
using UnityEngine.AI;

public class XbotAI : MonoBehaviour
{
    NavMeshAgent agent;
    public GameObject target1, target2, target3, target4;
    Vector3[] Targets = new Vector3[4];
    int index;


    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        Targets[0] = target1.transform.position;
        Targets[1] = target2.transform.position;
        Targets[2] = target3.transform.position;
        Targets[3] = target4.transform.position;
    }

    void Update()
    {
        agent.SetDestination(Targets[index]);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("WayPoint"))
        {
            index++;
            if (index > 3) index = 0;
        }
        
    }
}