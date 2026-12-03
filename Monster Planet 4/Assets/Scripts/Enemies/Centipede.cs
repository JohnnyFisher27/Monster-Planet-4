using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class Centipede : MonoBehaviour
{
    public int health;
    public int damage;
    public Stats stats;
    private NavMeshAgent agent;
    private GameObject player;
    [SerializeField] private Animator animator;
    [SerializeField] private float turnSpeed = 90f;
    [SerializeField] private AudioClip ambienceSound;
    void Start()
    {
        //configure stats and behaviour
        stats = new Stats(this.gameObject, health, damage);
        stats.OnDeath += Die;
        player = GameManager.Instance.player;
        //pathfinding
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        agent.speed = 4.5f;

        SoundFXManager.Instance.PlaySoundFXClip(ambienceSound, transform, 0.5f);
    }

    // Update is called once per frame
    void Update()
    {
        agent.SetDestination(player.transform.position);
        //rotating centipede towards the player
        Vector2 direction = GameManager.Instance.player.transform.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion targetRotation = Quaternion.Euler(0, 0, angle + 180f);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
    }

    private void Die()
    {
        EventBus.Instance.DoDestroy(this.gameObject);
        Destroy(this.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject == player)
        {
            //moved this to PlayerController
            //SceneManager.LoadScene("Restart");
            EventBus.Instance.DoDamage(GameManager.Instance.player, stats.attack);
        }
    }
}
