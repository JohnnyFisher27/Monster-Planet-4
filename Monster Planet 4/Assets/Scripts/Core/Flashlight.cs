using UnityEngine;
using UnityEngine.InputSystem;

public class Flashlight : MonoBehaviour
{
    private GameObject player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameManager.Instance.player;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 playerPos = player.transform.position;
        transform.rotation = Quaternion.FromToRotation(Vector3.down, Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue()) - new Vector3(playerPos.x, playerPos.y, -10));
    }
}
