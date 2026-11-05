using TMPro;
using UnityEngine;

public class Dialogue : MonoBehaviour
{

    //UI References

    [SerializeField] private GameObject dialogueCanvas;

    [SerializeField] private TMP_Text speakerText;

    [SerializeField] private TMP_Text dialogueText;

    //Dialogue Content

    [SerializeField] private string[] speaker;

    [SerializeField] private string[] dialogueWords;


    private int step;

    // Update is called once per frame
    void Update()
    {
     
    }

    public void RunDialogue()
    {
        if(step >= speaker.Length)
        {
            dialogueCanvas.SetActive(false);
            
        }
        else
        {
            dialogueCanvas.SetActive(true);
            speakerText.text = speaker[step];
            dialogueText.text = dialogueWords[step];
            step++;
        }
        

    }
}
