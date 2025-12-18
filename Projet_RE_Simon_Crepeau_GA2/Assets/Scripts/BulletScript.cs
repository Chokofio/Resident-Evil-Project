using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletScript : MonoBehaviour
{
    public int damage;
    [SerializeField] private string hitTag;

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag(hitTag))
        {
            other.GetComponent<ZombieHealth>().TakeDamage(damage);
            Destroy(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
