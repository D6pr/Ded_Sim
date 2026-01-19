using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public float interactDistance = 4f;
    public float attackCooldown = 3f;
    public Camera playerCamera;
    public LayerMask interactMask;

    public Animator axeAnimator;   // Animator топора
    public float attackDelay = 0.15f; // Когда наносится урон в анимации

    private float nextAttackTime = 0f;
    private bool canAttack = true;

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && Time.time >= nextAttackTime)
    {
        // Запускаем анимацию
        axeAnimator.SetTrigger("Attack");

        // Таймер для удара через Animation Event или Invoke
        Invoke(nameof(PerformAttack), attackDelay);

        // Обновляем следующий доступный момент атаки
        nextAttackTime = Time.time + attackCooldown;
    }
}

    void PerformAttack()
    {
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactMask))
        {
            Tree tree = hit.collider.GetComponentInParent<Tree>();
            if (tree != null)
            {
                Debug.Log("Удар по дереву!");
                tree.TakeDamage(1);
            }
        }
    }

    void ResetAttack()
    {
        canAttack = true;
    }
}
