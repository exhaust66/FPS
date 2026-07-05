using UnityEngine;

public enum WeaponAim
{
    NONE,
    SELF_AIM,
    AIM
}
public enum FireMode
{
    SINGLE,
    MULTIPLE    
}
public enum BulletType
{
    BULLET, 
    ARROW,
    SPEAR,
    NONE
}

 
public class WeaponHandler : MonoBehaviour
{
    private Animator animator;


    [SerializeField]
    private GameObject muzzle_flash;

    [SerializeField]
    private AudioSource shoot_sound, reload_sound;

    public WeaponAim weapon_aim;
    public FireMode fire_mode;
    public BulletType bullet_type;

    public GameObject attack_point;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    private void Update()
    {
        
    }
    public void ShootAnimation()
    {
        animator.SetTrigger(AnimationTags.SHOOT_TRIGGER);
    }

    public void Aim(bool canAim)
    {
        animator.SetBool(AnimationTags.AIM_PARAMETER, canAim);
    }
    public void TurnOnMuzzleFlash()
    {
        muzzle_flash.SetActive(true);
    }
    public void TurnOffMuzzleFlash()
    {
        muzzle_flash.SetActive(false);
    }
    public void PlayShootSound()
    {
        shoot_sound.Play();
    }
    public void PlayReloadSound()
    {
        reload_sound.Play();
    }
    public void TurnOnAttackPoint()
    {
        attack_point.SetActive(true);
    }
    public void TurnOffAttackPoint()
    {
        if (attack_point.activeInHierarchy)
        {
            attack_point.SetActive(false);
        }
    }
}
