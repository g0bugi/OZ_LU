
using UnityEngine;

public class ChestInteractable : MonoBehaviour, IInteractable
{

    [Header("Chest")]
    [SerializeField]
    private string chestName = "Chest";

    [SerializeField]
    private bool isOpened;

    [SerializeField]
    private Renderer targetRenderer;

    [SerializeField]
    private Color openedColor = Color.gray;


    public string InteractionPrompt
    {

        get
        {

            if (isOpened)
            {

                return "[R] 이미 열린 상자";

            }

            return "[R] 상자 열기";

        }

    }


    private void Awake()
    {

        if (targetRenderer == null)
        {

            targetRenderer = GetComponentInChildren<Renderer>();

        }

    }


    public void Interact(GameObject interactor)
    {

        if (isOpened)
        {

            Debug.Log($"[ChestInteractable] {chestName}은 이미 열려 있습니다.");
            return;

        }


        isOpened = true;

        Debug.Log($"[ChestInteractable] {interactor.name}이/가 {chestName}을 열었습니다.");


        if (targetRenderer != null)
        {

            targetRenderer.material.color = openedColor;

        }

    }

}
