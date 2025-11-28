using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class NavigationScript : MonoBehaviour
{
    public Transform player;
    private NavMeshAgent agent;

    [Header("Follow Settings")]
    public float followDistance = 2.5f; // how far to stay away from player

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

 
    }

    void Update()
    {
        if (player == null || agent == null) return;

        float distToPlayer = Vector3.Distance(transform.position, player.position);

        // Only move if outside followDistance
        if (distToPlayer > followDistance + 0.2f) // add small buffer
        {
            agent.SetDestination(player.position);
        }
        else
        {
            // Stop moving when close enough
            agent.ResetPath();
        }
    }
}