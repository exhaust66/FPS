using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class HealthScript : MonoBehaviour
{
    private EnemyAnimator enemyAnimator;
    private NavMeshAgent nav_agent;
    private EnemyController enemyController;

    public float health = 100f;

    public bool isPlayer, isCannibal, isBoar;

    public bool is_dead;

    private EnemyAudio enemyAudio;

    [SerializeField]
    private Image healthBar;

    private void Awake()
    {
        if(isCannibal || isBoar)
        {
            enemyAnimator = GetComponent<EnemyAnimator>();
            enemyController = GetComponent<EnemyController>();
            nav_agent = GetComponent<NavMeshAgent>();
        }
        if (isPlayer)
        {

        }

      
    }

    private void Start()
    {
       enemyAudio =  gameObject.GetComponentInChildren<EnemyAudio>();
    }

    public void ApplyDamage(float damage)
    {
        if (is_dead) return;
         
        health -= damage;

        if (isPlayer)
        {
            healthBar.fillAmount = health / 100;
        }
        if (isBoar || isCannibal)
        {
            if (enemyController.enemyState == EnemyState.PATROL)
            {
                enemyController.chase_distance = 50f;
            }
        }
        if(health <= 0)
        {
            PlayerDied();
            is_dead = true;
        }
    }

    private void PlayerDied()
    {
        if (isCannibal)
        {
            GetComponent<Animator>().enabled = false;
            GetComponent<BoxCollider>().enabled = false;
            GetComponent<Rigidbody>().AddTorque( -transform.forward * 50f );
            enemyController.enabled = false;
            enemyAnimator.enabled = false;
            nav_agent.enabled = false;

            StartCoroutine(DeathSound());
        }
        if (isBoar)
        {
            nav_agent.velocity = Vector3.zero;
            nav_agent.isStopped = true;
            enemyController.enabled = false;

            enemyAnimator.Dead();
            StartCoroutine(DeathSound());
            TurnOFfGameObject();
        }

        if (isPlayer)
        {
            GameObject[] enemies = GameObject.FindGameObjectsWithTag(Tags.ENEMY_TAG);

            for(int i = 0;i < enemies.Length; i++)
            {
                enemies[i].GetComponent<EnemyController>().enabled = false; 
            }
            GetComponent<PlayerMovement>().enabled = false;
            GetComponent<PlayerAttack>().enabled = false;
            GetComponent<WeaponManager>().GetCurrentSelectedWeapon().gameObject.SetActive(false);
        }
        if( tag == Tags.PLAYER_TAG)
        {
            Invoke("RestartGame", 3f);
        }
        else
        {
            Invoke("TurnOffGameObject", 3f);
        }
    }
    void RestartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("SampleScene");
    } 
    void TurnOFfGameObject()
    {
        gameObject.SetActive(false);

    }

    IEnumerator DeathSound()
    {
        yield return new WaitForSeconds(0.3f);
        enemyAudio.PlayDeathSound();
        yield return new WaitForSeconds(5f);
        TurnOFfGameObject();

    }
}
