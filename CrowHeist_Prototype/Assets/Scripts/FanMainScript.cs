using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FanMainScript : MonoBehaviour
{

    private bool playerInRange = false;
    [SerializeField] private GameObject player;
    
    

    // Update is called once per frame
    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("Input registered");
            AttemptUnstuck();
        }
    }
    
    private void AttemptUnstuck()
    {
        Vector3 awayFromPlayer = player.transform.position - transform.position;
        Vector3 forceDirection = Vector3.Lerp(Vector3.up, awayFromPlayer, Time.deltaTime * 10f);
        Transform floorFan = transform.Find("FloorFan");
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.AddForce(forceDirection.normalized * 5f, ForceMode.Impulse);
        Debug.Log("Unstuck attempted");
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            
            playerInRange = true;
            Debug.Log("playerInRange: " + playerInRange);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && playerInRange)
        {
            playerInRange = false;
            Debug.Log("playerInRange: " + playerInRange);
        }
    }
}
