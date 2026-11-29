using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    public EnemyStats stats;
    private int startingHealth;
    public int currentHealth;
    public float sinkSpeed = 2.5f;
    private int scoreValue;
    public AudioClip deathClip;
    EnemyManager enemyPool;


    Animator anim;
    AudioSource enemyAudio;
    ParticleSystem hitParticles;
    CapsuleCollider capsuleCollider;
    bool isDead;
    bool isSinking;


    void Awake ()
    {
        startingHealth = stats.enemyHealth;
        scoreValue = stats.enemyPointValue;
        anim = GetComponent <Animator> ();
        enemyAudio = GetComponent <AudioSource> ();
        hitParticles = GetComponentInChildren <ParticleSystem> ();
        capsuleCollider = GetComponent <CapsuleCollider> ();

        currentHealth = startingHealth;
    }

    void Update ()
    {
        if(isSinking)
        {
            transform.Translate (-Vector3.up * sinkSpeed * Time.deltaTime);
        }
    }

    public void TakeDamage (int amount, Vector3 hitPoint)
    {
        if(isDead)
            return;

        enemyAudio.Play ();

        currentHealth -= amount;
            
        hitParticles.transform.position = hitPoint;
        hitParticles.Play();

        if(currentHealth <= 0)
        {
            Death ();
        }
    }

    void Death ()
    {
        isDead = true;

        capsuleCollider.isTrigger = true;

        anim.SetTrigger ("Dead");

        enemyAudio.clip = deathClip;
        enemyAudio.Play ();
    }


    public void StartSinking ()
    {
        GetComponent <UnityEngine.AI.NavMeshAgent> ().enabled = false;
        GetComponent <Rigidbody> ().isKinematic = true;
        isSinking = true;
        ScoreManager.score.UpdateScore(scoreValue); 
        StartCoroutine(DelayedDisable());
    }

    private void OnDisable()
    {
        if(enemyPool != null)
        {
            enemyPool.AddToQueue(this);
        }
    }
    public void SetPool(EnemyManager ep)
    {
        enemyPool = ep;
    }

    IEnumerator DelayedDisable()
    {
        yield return new WaitForSeconds(2);
        gameObject.SetActive(false);
    }
}
