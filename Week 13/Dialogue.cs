using TMPro;
using UnityEngine;
using System.Collections;
public class Dialogue : MonoBehaviour
{
    public TextMeshProUGUI dialogueText1;
    public string[] dialogues1 =
    {
"Hello, Player!",
"Welcome to my village!",
"Be careful! There are enemies ahead!"
};

    public TextMeshProUGUI dialogueText2;
    public int npc;
    public string[] dialogues2 =
    {
"I am scared!",
"Please protect my family!",
"Kill that evil enemy!"
};
    public TextMeshProUGUI dialogueText3;
    public string[] dialogues3 =
    {
"Hey",
"What are you doing here?",
};
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }
    // Update is called once per frame
    void Update()
    {
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if(npc==1)
            {
                StartCoroutine(ShowDialogue1());
            }
            else if (npc == 2)
            {
                StartCoroutine(ShowDialogue2());
            }
            else if (npc == 3)
            {
                StartCoroutine(ShowDialogue3());
            }
        }
    }
    IEnumerator ShowDialogue1()
    {
        for (int i = 0; i < dialogues1.Length; i++)
        {
            dialogueText1.text = dialogues1[i];
            //dialogueText1.text = dialogues1[0];
            //dialogueText1.text = "Hello, Player!";
            //second time
            //dialogueText1.text = dialogues1[1];
            //dialogueText1.text = "Welcome to my village!";
            //third time
            //dialogueText1.text = dialogues1[2];
            //dialogueText1.text = "Be careful! There are enemies ahead!";
            yield return new WaitForSeconds(2f);
        }
        dialogueText1.text = "";
    }
    IEnumerator ShowDialogue2()
    {
        for (int i = 0; i < dialogues2.Length; i++)
        {
            dialogueText2.text = dialogues2[i];
            //dialogueText2.text = dialogues2[0];
            //dialogueText2.text = "I am scared!";
            //second time
            //dialogueText2.text = dialogues2[1];
            //dialogueText2.text = "Please protect my family!";
            //third time
            //dialogueText2.text = dialogues2[2];
            //dialogueText2.text = "Kill that evil enemy!";
            yield return new WaitForSeconds(2f);
        }
        dialogueText2.text = "";
    }
    IEnumerator ShowDialogue3()
    {
        for (int i = 0; i < dialogues3.Length; i++)
        {
            dialogueText3.text = dialogues3[i];
            //dialogueText3.text = dialogues3[0];
            //dialogueText3.text = "Hey";
            //second time
            //dialogueText3.text = dialogues3[1];
            //dialogueText3.text = "What are you doing here?";
            yield return new WaitForSeconds(2f);
        }
        dialogueText3.text = "";
... (3 lines left)
