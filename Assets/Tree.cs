using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Tree : MonoBehaviour
{
    [Header("Tree Settings")]
    public int health = 3;
    public GameObject brokenTreePrefab;

    [Header("HealthBar Settings")]
    public GameObject healthBarPrefab; // префаб Canvas+Slider
    private Slider healthBar;
    private GameObject healthBarInstance;
    private Camera mainCamera;

    private Coroutine hideCoroutine;
    private float hideDelay = 3f; // секунды до скрытия после удара

    public int coinsReward = 5;

    void Start()
    {
        mainCamera = Camera.main;

        if (healthBarPrefab != null)
        {
            // вычисляем верх дерева
            float topY = transform.position.y;
            Renderer rend = GetComponentInChildren<Renderer>();
            Collider col = GetComponentInChildren<Collider>();

            if (rend != null)
                topY = rend.bounds.max.y;
            else if (col != null)
                topY = col.bounds.max.y;

            // создаём healthbar чуть выше верхушки
            Vector3 hbPos = new Vector3(transform.position.x, topY - 4f, transform.position.z);
            healthBarInstance = Instantiate(healthBarPrefab, hbPos, Quaternion.identity);
            healthBarInstance.transform.SetParent(transform); // двигается с деревом

            // Slider внутри префаба
            healthBar = healthBarInstance.GetComponentInChildren<Slider>();
            healthBar.maxValue = health;
            healthBar.value = health;

            // изначально скрыт
            healthBarInstance.SetActive(false);
        }
    }

    void Update()
    {
        // чтобы healthbar всегда смотрел на камеру
        if (healthBarInstance != null && healthBarInstance.activeSelf && mainCamera != null)
        {
            Vector3 lookPos = healthBarInstance.transform.position + mainCamera.transform.forward;
            healthBarInstance.transform.LookAt(lookPos);
        }
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        health = Mathf.Clamp(health, 0, health);

        // показать healthbar после удара
        if (healthBarInstance != null && !healthBarInstance.activeSelf)
            healthBarInstance.SetActive(true);

        if (healthBar != null)
            healthBar.value = health;

        // запуск/сброс таймера скрытия
        if (healthBarInstance != null)
        {
            if (hideCoroutine != null)
                StopCoroutine(hideCoroutine);
            hideCoroutine = StartCoroutine(HideAfterDelay(hideDelay));
        }

        if (health <= 0)
        {
            BreakTree();
        }
    }

    private IEnumerator HideAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (healthBarInstance != null)
            healthBarInstance.SetActive(false);
    }

    void BreakTree()
    {
        if (brokenTreePrefab != null)
            Instantiate(brokenTreePrefab, transform.position, transform.rotation);

        PlayerInventory player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerInventory>();
        if (player != null)
        {
            player.AddCoins(coinsReward);
        }

        Destroy(gameObject);
    }
}
