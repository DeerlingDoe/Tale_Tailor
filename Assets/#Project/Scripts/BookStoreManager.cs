
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class BookStoreManager : MonoBehaviour
{

    [SerializeField] private GameObject[] listPrefabsCharacters;
    [SerializeField] private Button dialogButton;
    private AdvancedDialogueManager advanceDialogueManager;

    private GameObject CurrentPrefab => listPrefabsCharacters[currentDialogIndex];
    
    private int currentDialogIndex = -1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        advanceDialogueManager =  GameObject.Find("DialogueManager").GetComponent<AdvancedDialogueManager>();
        advanceDialogueManager.Initialize();
        advanceDialogueManager.onDialogEnd.AddListener(DialogueOver);
        InstanciatePrefabs();
        LoadNextDialog();
    }

    void DialogueOver()
    {
        LoadNextDialog();
    }

    void InstanciatePrefabs()
    {
        for(int index=0; index <listPrefabsCharacters.Length; index++)
        {
            GameObject prefab = Instantiate(listPrefabsCharacters[index]);
            prefab.SetActive(false);
            listPrefabsCharacters[index] = prefab;
        }
    }

    void LoadNextDialog()
    {
        currentDialogIndex++;
        CurrentPrefab.SetActive(true);
        
        NPCDialogue nPCDialogue = CurrentPrefab.GetComponentInChildren<NPCDialogue>();
        nPCDialogue.advanceDialogueManager = advanceDialogueManager;
        dialogButton.onClick.RemoveAllListeners();
        dialogButton.onClick.AddListener(nPCDialogue.RunDialogue);
        nPCDialogue.RunDialogue();
    }

}
