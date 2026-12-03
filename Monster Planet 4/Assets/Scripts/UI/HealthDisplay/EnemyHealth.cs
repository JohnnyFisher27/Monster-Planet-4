using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private GameObject parent;
    private float fullWidth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fullWidth = gameObject.GetComponent<RectTransform>().sizeDelta.x;
        EventBus.Instance.OnDestroy += RemoveUI;
    }

    // Update is called once per frame
    void Update()
    {
        if (parent)
        {
            SetHealth();
            transform.parent.position = Camera.main.WorldToScreenPoint(parent.transform.position + new Vector3(0, 1, 0));
        }
    }

    private void SetHealth()
    {
        Stats hp = parent.GetComponent<Centipede>().stats;
        float ratio = (float)hp.health / hp.maxHealth;
        RectTransform rect = gameObject.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(fullWidth * ratio, rect.sizeDelta.y);
    }

    private void RemoveUI(GameObject obj)
    {
        if (obj == null || obj == parent)
            Destroy(transform.parent.gameObject);
    }
}
