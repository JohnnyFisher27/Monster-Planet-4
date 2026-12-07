using UnityEngine;
using UnityEngine.SceneManagement;

public class UI : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void playMap() 
    {
        GameManager.Instance.state = GameManager.GameState.Play;
        SceneManager.LoadScene("Map");
    }

    public void playDungeon() 
    {
        GameManager.Instance.state = GameManager.GameState.Play;
        SceneManager.LoadScene("Dungeon");
    }
}