using UnityEngine;

public class NPCDialogue : MonoBehaviour
{

    public AdvancedDialogueSO[] conversation;
    private AdvancedDialogueManager advanceDialogueManager;

    private bool dialogueInitiated;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        advanceDialogueManager = GameObject.Find("DialogueManager").GetComponent<AdvancedDialogueManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void RunDialogue()
    {
        if (!dialogueInitiated)
        {
            advanceDialogueManager.InitiateDialogue(this);
            dialogueInitiated = true;
        }
        else
        {
            advanceDialogueManager.NextLine();
        }
        
    }
}
