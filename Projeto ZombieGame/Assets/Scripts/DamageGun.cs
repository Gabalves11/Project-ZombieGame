using UnityEngine;
using System.Collections; 
using System.Collections.Generic;

public class DamageGun : MonoBehaviour
{
    public float Damage = 10f;
    public float BulletRange = 100f;
    public Transform PlayerAim;

    public void Shoot()
    {
        Vector3 shootDirection = Quaternion.Euler(0, 90f, 0) * PlayerAim.forward;

        Ray gunRay = new Ray(PlayerAim.position, shootDirection);

        if (Physics.Raycast(gunRay, out RaycastHit hitInfo, BulletRange))
        {
            if (hitInfo.collider.gameObject.TryGetComponent(out Entity enemy))
            {
                enemy.Health -= Damage;
            }
        }
    }
}