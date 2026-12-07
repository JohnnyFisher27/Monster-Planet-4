using UnityEngine;
using UnityEngine.SceneManagement;

public class UI_Dungeon : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void restartDungeon() 
    {
        GameManager.Instance.state = GameManager.GameState.Play;
        SceneManager.LoadScene("Dungeon");
    }
}
