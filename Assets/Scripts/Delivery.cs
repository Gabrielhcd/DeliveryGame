using System;
using UnityEngine;

public class Delivery : MonoBehaviour
{
    bool bHasPackage = false;

    [SerializeField] float delay = 1f;

    void OnTriggerEnter2D(Collider2D collision)
    {

        ParticleSystem CarParticleSystem = GetComponent<ParticleSystem>();
        if (collision.CompareTag("Package") && !bHasPackage)
        {
            bHasPackage = true;
            Debug.Log("Picked");
            CarParticleSystem.Play();
            Destroy(collision.gameObject, delay);
        }
        if (collision.CompareTag("Customer") && bHasPackage)
        {
            bHasPackage = false;
            CarParticleSystem.Stop();
            Debug.Log("Delivered");
            Destroy(collision.gameObject);
        }
    }


}
