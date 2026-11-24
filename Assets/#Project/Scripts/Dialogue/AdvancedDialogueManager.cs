using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.Events;

public class AdvancedDialogueManager : MonoBehaviour
{

    private AdvancedDialogueSO currentConversation;

    private DialogueActors currentActor;

    private Button dialogueButton;
    private int stepNum;
    
    private bool dialogueActivated;

    //UI references

    private GameObject dialogueCanvas;
    private TMP_Text actor;
    private TMP_Text dialogueText;

    public UnityEvent onDialogEnd;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Initialize()
    {
        dialogueCanvas = GameObject.Find("DialogueCanvas");
        actor = GameObject.Find("NameText").GetComponent<TMP_Text>();
        dialogueText = GameObject.Find("DialogueText").GetComponent<TMP_Text>();
        dialogueButton = GameObject.Find("DialogueButton").GetComponent<Button>();

        
    }

    // Update is called once per frame
    void Update()
    {
        
        if(dialogueActivated)
        {
            if(stepNum >= currentConversation.actors.Length)
            {
                TurnOffDialogue();
                onDialogEnd?.Invoke();
            }
            else
            {
                actor.text = currentConversation.actors[stepNum].ToString();
                dialogueText.text = currentConversation.dialogue[stepNum];
                dialogueCanvas.SetActive(true);
                
            }
        }
    }

    public void InitiateDialogue(NPCDialogue npcDialogue)
    {
        currentConversation = npcDialogue.conversation[0];

        dialogueActivated = true;
        dialogueCanvas.SetActive(true);
        
    }

    public void TurnOffDialogue()
    {
        stepNum = 0;

        dialogueActivated = false;
        dialogueCanvas.SetActive(false);
    }

    public void NextLine()
    {
        stepNum++;
    }

    
}

public enum DialogueActors
{
    Romeo,
    Lucienne,
    Diane,
    Penny,
};