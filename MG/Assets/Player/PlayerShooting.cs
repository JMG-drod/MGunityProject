using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] Transform firePoint;
    [SerializeField] float fireRate = 0.2f;
    private float nextFireTime = 0f;

    [SerializeField] float bulletSpeed = 20f;
    [SerializeField] int damage = 10;
    // Start is called before the first frame update

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKey(KeyCode.J) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        GameObject bulletGo = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        PlayerBullet bulletScript = bulletGo.GetComponent<PlayerBullet>();

        if (bulletScript != null)
        {
            float faceDirection = transform.lossyScale.x > 0 ? 1 : -1;
            Vector2 dir = new Vector2(faceDirection, 0);

            bulletScript.Setup(dir, bulletSpeed, damage);
        }
    }
}
