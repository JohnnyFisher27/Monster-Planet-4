using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering.Universal;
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
    [SerializeField] private Light2D playerLight;
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private float lightSpeed = 4f;
    [SerializeField] private float darkSpeed = 6f;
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
        bool illuminated = IsIlluminated();
        agent.speed = illuminated ? lightSpeed : darkSpeed;
        Debug.DrawLine(
            playerLight.transform.position,
            transform.position,
            illuminated ? Color.green : Color.red);
        Debug.Log("speed: " + agent.speed);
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
    private bool IsIlluminated()
    {
        // Convert centipede position into light's local space
        Vector2 point = playerLight.transform.InverseTransformPoint(
            transform.position);

        Vector3[] vertices = playerLight.shapePath;
        bool inside = false;

        for (int i = 0, j = vertices.Length - 1; i < vertices.Length; j = i++)
        {
            Vector2 a = vertices[i];
            Vector2 b = vertices[j];

            if ((a.y > point.y) != (b.y > point.y) &&
                point.x < (b.x - a.x) * (point.y - a.y) /
                (b.y - a.y) + a.x)
            {
                inside = !inside;
            }
        }

        if (!inside)
            return false;

        return true;
    }
}
