using UnityEngine;

public class NPCDialogue : MonoBehaviour
{

    public AdvancedDialogueSO[] conversation;
    public AdvancedDialogueManager advanceDialogueManager;

    private bool dialogueInitiated;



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
