
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponFire : MonoBehaviour
{
    [SerializeField] private Transform FirePoint;
    [SerializeField] private float ShootForce;
    [SerializeField] private GameObject BulletPrefab;
    [SerializeField] private float FireRate = 0.5f;
    [SerializeField] private bool HoldToShoot = false;
    [SerializeField] private AudioClip ShotSFX;

    [SerializeField] private AmmoType ammoType;
    private Ammo ammo;

    [SerializeField] private GameObject MuzzleFlashPrefab;
    [SerializeField] private float MuzzleFlashDuration = 0.2f;
    [SerializeField] private Transform Muzzle;
    [SerializeField] private Animator weaponAnimator;

    private float NextFireTime = 0f;

    private InputAction shootAction;

    private AudioSource audioSource;

    private void Awake()
    {
        ammo = GetComponentInParent<Ammo>();
        audioSource = GetComponent<AudioSource>();

        if (ammo == null)
        {

        }
    }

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

        if (weaponAnimator != null)
        {
            bool isShooting = HoldToShoot && shootAction != null && shootAction.IsPressed() && ammo != null && ammo.GetCurrentAmmo(ammoType) > 0;

            weaponAnimator.SetBool("IsShooting", isShooting);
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
        if (MuzzleFlashPrefab != null && Muzzle != null)
        {
            GameObject muzzleFlash = Instantiate(
                MuzzleFlashPrefab,
                Muzzle.position,
                Muzzle.rotation
            );

            Destroy(muzzleFlash, MuzzleFlashDuration);
        }
    }

    private void Shoot()
    {
        if (Time.time < NextFireTime)
            return;

        if (FirePoint == null || BulletPrefab == null || ammo == null)
            return;

        if (ammo.GetCurrentAmmo(ammoType) <= 0)
        {
            return;
        }

        NextFireTime = Time.time + FireRate;

        GameObject newBullet = Instantiate(
            BulletPrefab,
            FirePoint.position,
            FirePoint.rotation
        );

        if (newBullet.TryGetComponent(out Rigidbody rb))
        {
            rb.AddForce(
            ShootForce * FirePoint.forward * Time.fixedDeltaTime,
            ForceMode.Impulse
          );
        }
        else
        {
            Destroy(newBullet);
            return;
        }

        SpawnMuzzleFlash();

        if (ShotSFX != null && audioSource != null)
        {
            audioSource.PlayOneShot(ShotSFX);
        }

        ammo.ReduceCurrentAmmo(ammoType);
    }

    private void OnDisable()
    {
        if (shootAction != null)
            shootAction.started -= OnAttackButtonPressed;

        if (weaponAnimator != null) weaponAnimator.SetBool("IsShooting", false);
    }
}
