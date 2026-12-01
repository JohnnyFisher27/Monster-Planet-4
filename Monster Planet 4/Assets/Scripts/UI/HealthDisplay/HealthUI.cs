using UnityEngine;

public class HealthUI : MonoBehaviour
{
    public GameObject reference;
    private float fullWidth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fullWidth = gameObject.GetComponent<RectTransform>().sizeDelta.x;
    }

    // Update is called once per frame
    void Update()
    {
        SetHealth();
    }

    private void SetHealth()
    {
        Stats hp = (reference == GameManager.Instance.player) ? reference.GetComponent<PlayerController>().stats : reference.GetComponent<Enemy>().stats;
        float ratio = (float) hp.health / hp.maxHealth;
        RectTransform rect = gameObject.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(fullWidth * ratio, rect.sizeDelta.y);
    }
}
