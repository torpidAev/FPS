using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class WeaponFire : MonoBehaviour
{
    [SerializeField] private Transform FirePoint;
    [SerializeField] private float ShootForce;
    [SerializeField] private GameObject BulletPrefab;
    [SerializeField] private float FireRate = 0.5f;
    [SerializeField] private float ShootCooldown = 0.5f;
    [SerializeField] private bool HoldToShoot = false;
    [SerializeField] private GameObject MuzzleFlashPrefab;
    [SerializeField] private float MuzzleFlashDuration = 0.2f;

    private float NextFireTime = 0f;

    private InputAction shootAction;

    private void OnEnable()
    {
        shootAction = InputSystem.actions.FindAction("Attack");

        if (shootAction != null)
            shootAction.started += OnAttackButtonPressed;
    }

    private void Update()
    {
        if (HoldToShoot && shootAction != null && shootAction.IsPressed())
        {
            Shoot();
        }
    }

    private void OnAttackButtonPressed(InputAction.CallbackContext context)
    {
        if (!HoldToShoot)
        {
            Shoot();
        }
    }

    private void SpawnMuzzleFlash()
    {
        if (MuzzleFlashPrefab != null && FirePoint != null)
        {
            GameObject muzzleFlash = Instantiate(
                MuzzleFlashPrefab,
                FirePoint.position,
                FirePoint.rotation
            );
            Destroy(muzzleFlash, MuzzleFlashDuration);
        }
    }

    private void Shoot()
    {
        if (Time.time < NextFireTime)
            return;

        if (FirePoint == null || BulletPrefab == null)
            return;

        NextFireTime = Time.time + ShootCooldown + FireRate;

        GameObject newBullet = Instantiate(
            BulletPrefab,
            FirePoint.position,
            FirePoint.rotation
        );

        SpawnMuzzleFlash();

        if (newBullet.TryGetComponent(out Rigidbody rb))
        {
            rb.AddForce(
                ShootForce * FirePoint.forward * Time.fixedDeltaTime,
                ForceMode.Impulse
            );
        }
    }

    private void OnDisable()
    {
        if (shootAction != null)
            shootAction.started -= OnAttackButtonPressed;
    }
}