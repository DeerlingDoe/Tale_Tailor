using System.IO;
using UnityEngine;


[CreateAssetMenu(fileName = "DialogueData", menuName = "Dialogue/DialogueData" )]
public class DialogueSO : ScriptableObject
{
    [SerializeField] private string[] speakerName;
    [SerializeField] private string[] lines;

    [SerializeField] private GameObject speakerSprite;


}
