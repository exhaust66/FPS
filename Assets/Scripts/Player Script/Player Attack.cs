using Unity.VisualScripting;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    private WeaponManager weaponManager;

    public float fire_rate = 15f;
    private float next_time_to_fire;
    public float damage = 20f;

    private GameObject cross_hair;
    private Animator fp_camera_animator;
    private Camera main_camera;
    private bool zoom_in = false;
    private bool is_aiming = false;

    [SerializeField]
    private GameObject arrowPrefab, spearPrefab;

    [SerializeField]
    private Transform arrow_spear_spawn_point;

    private void Awake()
    {
        weaponManager = GetComponent<WeaponManager>();

        fp_camera_animator = transform.Find(Tags.LOOK_ROOT).transform.Find(Tags.ZOOM_CAMERA).gameObject.GetComponent<Animator>();
        cross_hair = GameObject.FindWithTag(Tags.CROSSHAIR);
        main_camera = Camera.main;
    }

    private void Update()
    {
        WeaponShoot();
        ZoomInAndOut();
    }
    void WeaponShoot()
    {
        if(weaponManager.GetCurrentSelectedWeapon().fire_mode == FireMode.MULTIPLE) 
        { 
            if(Input.GetMouseButton(0) && Time.time > next_time_to_fire) {

                next_time_to_fire = Time.time + 1f / fire_rate;

                weaponManager.GetCurrentSelectedWeapon().ShootAnimation();
                BulletFired();
            }
        }
        else
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (weaponManager.GetCurrentSelectedWeapon().CompareTag(Tags.AXE_TAG))
                {
                    weaponManager.GetCurrentSelectedWeapon().ShootAnimation();
                }
                if(weaponManager.GetCurrentSelectedWeapon().bullet_type == BulletType.BULLET)
                {
                    weaponManager.GetCurrentSelectedWeapon().ShootAnimation();

                    BulletFired();
                }
                else
                {
                    if (is_aiming)
                    {
                        weaponManager.GetCurrentSelectedWeapon().ShootAnimation();

                        if (weaponManager.GetCurrentSelectedWeapon().bullet_type == BulletType.ARROW)
                        {
                            ThrowArrowOrSpear(true);
                        }
                        if (weaponManager.GetCurrentSelectedWeapon().bullet_type == BulletType.SPEAR)
                        {
                            ThrowArrowOrSpear(false);
                        }
                    }
                }
            }
        }
    }
    void ZoomInAndOut()
    {
        if(weaponManager.GetCurrentSelectedWeapon().weapon_aim == WeaponAim.AIM)
        {
            if (Input.GetMouseButtonDown(1))
            {
                fp_camera_animator.Play(AnimationTags.ZOOM_IN_ANIM);
                cross_hair.SetActive(false);
            }
            if (Input.GetMouseButtonUp(1))
            {
                fp_camera_animator.Play(AnimationTags.ZOOM_OUT_ANIM);
                cross_hair.SetActive(true);
            }
        }
        if(weaponManager.GetCurrentSelectedWeapon().weapon_aim == WeaponAim.SELF_AIM)
        {
            if (Input.GetMouseButtonDown(1))
            {
                weaponManager.GetCurrentSelectedWeapon().Aim(true);
                is_aiming = true;
            }
            if (Input.GetMouseButtonUp(1))
            {
                weaponManager.GetCurrentSelectedWeapon().Aim(false);
                is_aiming = false;
            }
        }
    }

    void ThrowArrowOrSpear(bool throwArrow)
    {
        if (throwArrow)
        {
            print("throw arrow");
            GameObject arrow = Instantiate(arrowPrefab);
            arrowPrefab.transform.position = arrow_spear_spawn_point.position;

            arrow.GetComponent<ArrowBowScript>().Launch(main_camera);
        }
        else
        {
            print("throw spear");

            GameObject spear = Instantiate(spearPrefab, arrow_spear_spawn_point.position,Quaternion.identity);
            spearPrefab.transform.position = arrow_spear_spawn_point.position;

            spear.GetComponent<ArrowBowScript>().Launch(main_camera);
        }
    }
    void BulletFired()
    {
        RaycastHit hit;
        if (Physics.Raycast(main_camera.transform.position, main_camera.transform.forward, out hit))
        {
            if (hit.transform.gameObject.CompareTag(Tags.ENEMY_TAG)) {
                hit.transform.gameObject.GetComponent<HealthScript>().ApplyDamage(damage);
            }
            print("we hit" + hit.transform.gameObject.name);
        }
    }
}
