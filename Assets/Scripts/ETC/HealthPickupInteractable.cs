using UnityEngine;

public class HealthPickupInteractable : MonoBehaviour, IInteractable
{

    [Header("회복")]
    [SerializeField]
    private int healAmount = 25;

    [SerializeField]
    private bool destroyAfterUse = true;

    [Header("상호작용 문구")]
    [SerializeField]
    private string interactionPrompt = "R: 회복하기";

    public string InteractionPrompt => interactionPrompt;

    public void Interact(GameObject interactor)
    {

        if (interactor == null)
        {

            return;

        }

        PlayerHealth playerHealth = interactor.GetComponent<PlayerHealth>();

        if (playerHealth == null)
        {

            playerHealth = interactor.GetComponentInParent<PlayerHealth>();

        }

        if (playerHealth == null)
        {

            Debug.LogWarning("[HealthPickupInteractable] 상호작용한 대상에게 PlayerHealth가 없습니다.");

            return;

        }

        if (playerHealth.IsDead)
        {

            Debug.Log("[HealthPickupInteractable] 플레이어가 이미 사망 상태라 회복할 수 없습니다.");

            return;

        }

        if (playerHealth.CurrentHealth >= playerHealth.MaxHealth)
        {

            Debug.Log("[HealthPickupInteractable] 플레이어 체력이 이미 최대입니다.");

            return;

        }

        playerHealth.Heal(healAmount);

        Debug.Log($"[HealthPickupInteractable] 회복 오브젝트 사용. 회복량: {healAmount}");

        if (destroyAfterUse)
        {

            Destroy(gameObject);

        }

    }

}