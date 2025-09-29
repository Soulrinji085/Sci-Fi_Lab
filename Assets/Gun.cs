using UnityEngine;
using StarterAssets;


public class Gun : MonoBehaviour
{
    StarterAssetsInputs _input;
    public GameObject bulletPrefab;
    public GameObject bulletPoint;
    public float bulletSpeed = 600f;
    AudioSource asource;
    public AudioClip shootSound;

    void Start()
    {
        _input = transform.root.GetComponent<StarterAssetsInputs>();
        asource = GetComponent<AudioSource>();
    }

    void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, 
                                        bulletPoint.transform.position,
                                        transform.rotation
                                        );
        bullet.GetComponent<Rigidbody>().AddForce(bulletPoint.transform.right * bulletSpeed);
        asource.PlayOneShot(shootSound);
        Destroy(bullet, 1);
    }

    void Update()
    {
        if (_input.Shoot) 
        { 
            Shoot();
            _input.Shoot = false;
        } 
    }
}
