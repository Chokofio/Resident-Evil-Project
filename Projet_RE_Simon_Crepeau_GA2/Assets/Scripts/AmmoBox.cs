using UnityEngine;

public class AmmoBox : MonoBehaviour
{
    public int nbAmmoGiving;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerShoot>().ammoCount += nbAmmoGiving;
            Destroy(gameObject);
        }
    }
}
