using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using KinematicCharacterController.Examples;

public class FanWindArea : MonoBehaviour
{
    [SerializeField] private float windForce = 2f;
    [SerializeField] private GameObject fanBlades;
    private Transform playerLocation;
    [SerializeField] private GameObject player;
    private bool playerInRange;

    

    private void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("Input registered");
            AttemptUnstuck();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        
    }   

    private void OnTriggerStay(Collider other)
    {
        var bladeScript = fanBlades.GetComponent<FanSpin>();

        if (this.gameObject.CompareTag("CeilingFan"))
        {
            if (bladeScript != null && bladeScript.isOn)
            {
                if (other.attachedRigidbody != null)
                {
                    other.attachedRigidbody.AddForce(Vector3.down * windForce * 5, ForceMode.Acceleration);
                }

                var controller = other.GetComponent<CharacterController>();
                if (controller != null)
                {
                    var player = controller.GetComponent<Controller2Point5D>();
                    if (player != null)
                    {
                        player.ApplyExternalForce(Vector3.down * windForce);
                        
                    }
                }
            }
        }

        Debug.Log("In TriggerStay");
        if (this.gameObject.CompareTag("MovingFan"))
        {
            
            if (bladeScript != null && bladeScript.isOn)
            {
                Vector3 directionOutward = (other.transform.position - transform.position).normalized;

                //Debug.Log("directionOutward: " + directionOutward);

                /*var controller = other.GetComponent<CharacterController>();
                if (controller != null)
                {
                    var player = controller.GetComponent<Controller2Point5D>();
                    if (player != null)
                    {
                        Debug.Log("second force applied");
                        player.ApplyExternalForce(directionOutward * windForce);
                    }
                }*/
                
                if (other.CompareTag("Player"))
                {
                    if (player != null)
                    {
                        Controller2Point5D playerController = player.GetComponent<Controller2Point5D>();
                        if (playerController != null)
                        {
                            //Debug.Log("player force applied");
                            playerController.ApplyExternalForce(directionOutward * windForce);
                        }

                    }
                }
                else
                {
                    if (other.attachedRigidbody != null)
                    {
                        //Debug.Log("non player force applied");
                        other.attachedRigidbody.AddForce(directionOutward * windForce, ForceMode.Acceleration);
                    }
                }
                

            }
        }
        
        if (this.gameObject.CompareTag("FloorFanForce") && other.CompareTag("Player"))
        {
            var controller = other.GetComponent<CharacterController>();
            if (controller != null)
            {
                var player = controller.GetComponent<Controller2Point5D>();
                if (player != null && player.heldObject != null)
                {
                    return;
                }
            }
        }
        
        if (this.gameObject.CompareTag("FloorFanForce") && transform.eulerAngles.y > 1f)
        {
            if (bladeScript != null && bladeScript.isOn)
            {
                if (other.attachedRigidbody != null)
                {
                    //other.attachedRigidbody.AddForce(Vector3.up * windForce, ForceMode.Acceleration);
                    other.attachedRigidbody.AddForce(transform.forward * windForce, ForceMode.Acceleration);
                }

                var controller = other.GetComponent<CharacterController>();
                if (controller != null)
                {
                    var player = controller.GetComponent<Controller2Point5D>();
                    if (player != null)
                    {
                        //player.ApplyExternalForce(Vector3.up * windForce * 20);
                        player.ApplyExternalForce(transform.forward * windForce * 20);
                    }
                }
            }
        }
    }
    
    private void AttemptUnstuck()
    {
        Vector3 awayFromPlayer = player.transform.position - transform.position;
        Vector3 forceDirection = Vector3.Lerp(Vector3.up, awayFromPlayer, Time.deltaTime * 10f);
        Transform floorFan = transform.Find("FloorFan");
        Rigidbody rb = floorFan.GetComponent<Rigidbody>();
        rb.AddForce(forceDirection.normalized * 5f, ForceMode.Impulse);
        Debug.Log("Unstuck attempted");
    }

}
