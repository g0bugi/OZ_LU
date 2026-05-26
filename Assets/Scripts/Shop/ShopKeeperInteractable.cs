using UnityEngine;

public class ShopKeeperInteractable : MonoBehaviour, IInteractable
{

    [Header("Shop")]
    [SerializeField]
    private ShopUI shopUI;

    [SerializeField]
    private string interactionPrompt = "R: 상점 열기";

    public string InteractionPrompt => interactionPrompt;

    private void Awake()
    {

        if (shopUI == null)
        {

            shopUI = FindFirstObjectByType<ShopUI>(FindObjectsInactive.Include);

        }

    }

    public void Interact(GameObject interactor)
    {

        if (shopUI == null)
        {

            Debug.LogWarning("[ShopKeeperInteractable] ShopUI가 없습니다.");

            return;

        }

        Debug.Log("[ShopKeeperInteractable] 상점 열기");

        shopUI.Open();

    }

}