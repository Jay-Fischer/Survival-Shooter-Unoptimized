using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.Events;

public class EnemyHealth : MonoBehaviour
{
    public EnemyStats stats;
    private int startingHealth;
    public int currentHealth;
    public float sinkSpeed = 2.5f;
    int scoreValue;
    public AudioClip deathClip;
    EnemyManager enemyPool;
    public UnityEvent<int> scoreEvent = new UnityEvent<int>();

    private static readonly int deathHash = Animator.StringToHash("Dead");
    Animator anim;
    AudioSource enemyAudio;
    ParticleSystem hitParticles;
    CapsuleCollider capsuleCollider;
    bool isDead;
    bool isSinking;


    private void Start()
    {
        scoreEvent.AddListener(GameObject.FindGameObjectWithTag("GameController").GetComponent<ScoreManager>().UpdateScore);
    }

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

        anim.SetTrigger (deathHash);

        enemyAudio.clip = deathClip;
        enemyAudio.Play ();
    }


    public void StartSinking ()
    {
        GetComponent <UnityEngine.AI.NavMeshAgent> ().enabled = false;
        GetComponent <Rigidbody> ().isKinematic = true;
        isSinking = true;
        scoreEvent.Invoke(scoreValue);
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
