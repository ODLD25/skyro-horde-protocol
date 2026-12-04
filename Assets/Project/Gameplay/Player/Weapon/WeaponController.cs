using FMODUnity;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;

public class WeaponController : MonoBehaviour
{
    [SerializeField]private float fireRate;
    [SerializeField]private float shootForce;
    [Inject]private AmmoPool ammoPool;

    [Header("Sounds")]
    [SerializeField]private EventReference shootSound;

    [Header("References")]
    [SerializeField]private Transform shootPoint;
    private Horde inputActions;

    private bool isShooting;
    private bool canShoot;

    public void Shoot()
    {
        GameObject spawnedAmmo = ammoPool.GetObject();
        spawnedAmmo.transform.position = shootPoint.position;
        spawnedAmmo.GetComponent<Rigidbody>().AddForce(transform.forward * shootForce, ForceMode.Impulse);
        if (!shootSound.IsNull)
        {
            RuntimeManager.PlayOneShot(shootSound);
        }
    }
}
