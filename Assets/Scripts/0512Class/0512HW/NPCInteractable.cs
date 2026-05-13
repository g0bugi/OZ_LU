
using UnityEngine;

public class NpcInteractable : MonoBehaviour, IInteractable
{

    [Header("NPC")]
    [SerializeField]
    private string npcName = "NPC";

    [SerializeField]
    [TextArea]
    private string dialogueMessage = "안녕하세요.";


    public string InteractionPrompt
    {

        get
        {

            return "[R] 대화하기";

        }

    }


    public void Interact(GameObject interactor)
    {

        Debug.Log($"[NpcInteractable] {interactor.name}이/가 {npcName}와 대화합니다.");
        Debug.Log($"[NpcInteractable] {npcName}: {dialogueMessage}");

    }

}
