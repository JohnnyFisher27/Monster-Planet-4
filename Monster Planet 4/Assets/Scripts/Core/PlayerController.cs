using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public event Action<Vector2> OnMove;
    public Stats stats;

    public Weapon weapon;
    public int extraAmmo = 0;
    private WeaponHandler weaponHandler;
    private GameObject player;
    private Rigidbody2D body;
    [SerializeField] private float speed = 5.0f;

    //help from example https://docs.unity3d.com/6000.6/Documentation/ScriptReference/CharacterController.Move.html
    [Header("Input Actions")]
    [SerializeField] private InputActionReference moveInput;
    [SerializeField] private InputActionReference mouseInput;
    //[SerializeField] private InputActionReference menuInput;
    //how to animate https://youtu.be/AdQz2wStdLY
    [SerializeField] private Animator _animator;

    private PlayerAnimator animateMe;
    public Vector2 moveDir;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Awake()
    {
        //set gamemanager player model
        GameManager.Instance.player = this.gameObject;
        GameManager.Instance.playerController = this;
        weaponHandler = this.GetComponent<WeaponHandler>();
    }
    void Start()
    {
        player = GameManager.Instance.player;
        body = player.GetComponent<Rigidbody2D>();
        stats = new Stats(player, 100, 10);
        stats.OnDeath += GameOver;
        animateMe = new PlayerAnimator(_animator);

        weapon.SwitchWeapon(new Pistol());
        EventBus.Instance.SwitchWeapon(weapon.WhatsMyWeapon().ammoCount);
    }

    // Update is called once per frame
    void Update()
    {
        if(GameManager.Instance.state == GameManager.GameState.Play)
        {
            move();
            if (mouseInput.action.triggered)
                Attack();
        }

        if(Keyboard.current.rKey.wasReleasedThisFrame)
        {
            ReloadAction();
        }
    }

    private void move()
    {
        Vector2 input = moveInput.action.ReadValue<Vector2>();
        Vector3 move = input.normalized * speed;

        float moveX = move.x * Time.deltaTime;
        float moveY = move.y * Time.deltaTime;
        moveDir = new Vector2(moveX, moveY);

        body.linearVelocity = move;

        //if (input != Vector2.zero)
        OnMove?.Invoke(input);
    }
    private void Attack()
    {
        EventBus.Instance.Attack(weapon.WhatsMyWeapon());
    }

    private void GameOver()
    {
        //gameover trigger here
        GameManager.Instance.state = GameManager.GameState.GameOver;
        SceneManager.LoadScene("Restart");
    }

    public void Shoot()
    {
        GameManager.Instance.projectileManager.Fire(transform.position, Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue()) - transform.position, stats.attack, body.linearVelocity);
    }

    private void ReloadAction()
    {
        Gun gun = weapon.WhatsMyWeapon<Gun>();
        int magSize;
        if (gun != null)
        {
            magSize = gun.magazineSize - gun.ammoCount;
        }
        else
        {
            magSize = 0;
        }
        if (extraAmmo < magSize) magSize = extraAmmo;
        extraAmmo -= magSize;
        weaponHandler.Reload(weapon, magSize);
    }
}
