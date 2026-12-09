using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class BobDialogue : MonoBehaviour
{
    // my textbox
    public TextMeshProUGUI textCompment;
    public float TextSpeed = 0.04f;

    // the box that holds the text (opens when the talking starts, closes when it ends)
    public GameObject dialogueBox;
    public float closeDelay = 2f;      // how long the last line stays on screen before closing (2 seconds)

    // my buttons
    public GameObject promptObject;
    public Button optionAButton;
    public Button optionBButton;

    // starting line
    public string greeting = "Bob: hello, do you like butterflies?";

    // 1st question
    public string likeOption1 = "Yes, i love them";
    public string likeOption2 = "No, i don't like them";

    // reply when the player says no (bad)
    public string replyNo = "Bob: Alright, you can leave.";

    // reply when the player says yes
    public string replyYes = "Bob: which colour is your favourite?";

    // 2nd question (colour)
    public string colourOption1 = "Orange";
    public string colourOption2 = "Blue";

    //final lines (good)
    public string replyOrange = "Bob: Same, i love Orange butterflies alot! Here take this disk!";
    public string replyBlue = "Bob: hmm, i prefer orange butterflies but still blue is pretty cool. Here take this disk!";

    private enum State { Idle, WaitingForE, Greeting, ButterflyChoice, Reply, ColourChoice, Finished }
    private State state = State.Idle;

    private Coroutine typingRoutine;
    private TMP_Text optionALabel;
    private TMP_Text optionBLabel;

    // false = the conversation can happen
    // true = the good ending was reached so not happening again
    private bool goodEndingReached = false;
    private bool playerInRange = false;   // true while the player is standing inside the trigger area

    void Awake()
    {
        // giving buttons space the listeners what ever
        optionALabel = optionAButton.GetComponentInChildren<TMP_Text>(true);
        optionBLabel = optionBButton.GetComponentInChildren<TMP_Text>(true);

        optionAButton.onClick.AddListener(OnOptionAPressed);
        optionBButton.onClick.AddListener(OnOptionBPressed);
    }

    void Start()
    {
        textCompment.text = string.Empty;
        promptObject.SetActive(false);
        dialogueBox.SetActive(false);
        HideChoices();
    }


    // 2D version
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) PlayerEntered();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) PlayerLeft();
    }

    //back up if my 2d version doesn't work (its 3D)
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) PlayerEntered();
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) PlayerLeft();
    }

    // player walks up to Bob making the E key pop up
    void PlayerEntered()
    {
        playerInRange = true;
        if (goodEndingReached) return;     // good ending already done means no more pressing E text
        if (state != State.Idle) return;
        promptObject.SetActive(true);
        state = State.WaitingForE;
    }

    // player walks away before pressing E -> hide the text again
    void PlayerLeft()
    {
        playerInRange = false;
        if (state != State.WaitingForE) return;
        promptObject.SetActive(false);
        state = State.Idle;
    }

    // waiting for E key (and the dialogue box isn't already open for someone else)
    void Update()
    {

        if (!goodEndingReached && state == State.WaitingForE && !dialogueBox.activeSelf && Input.GetKeyDown(KeyCode.E))
        {
            promptObject.SetActive(false);
            dialogueBox.SetActive(true);
            ShowGreeting();
        }
    }

    // step by step dialouge

    void ShowGreeting()
    {
        state = State.Greeting;
        TypeText(greeting, onFinished: ShowButterflyChoice);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    // bob asking about butterflies
    void ShowButterflyChoice()
    {
        state = State.ButterflyChoice;
        ShowChoices(likeOption1, likeOption2);
    }

    // bob reply
    void ShowReply(string line, System.Action next)
    {
        state = State.Reply;
        HideChoices();
        TypeText(line, onFinished: next);
    }
    // player picks a colour (showing 2 buttons)

    void ShowColourChoice()
    {
        state = State.ColourChoice;
        ShowChoices(colourOption1, colourOption2);
    }
    // after either colour is picked
    void ShowGoodEnd(string line)
    {
        state = State.Finished;
        HideChoices();
        goodEndingReached = true;   // good ending which allows me to stop the conversation from happening once the good ending has been reached
        TypeText(line, onFinished: EndConversation);

    }

    // bad ending, player doesn't like butterflies
    void ShowEnd(string line)
    {
        state = State.Finished;
        HideChoices();
        goodEndingReached = false;  // bad ending so convo can happen again
        TypeText(line, onFinished: EndConversation);

    }

    // ending conversation, waitin a bit then close dialogue
    void EndConversation()
    {
        StartCoroutine(CloseAfterDelay());
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    IEnumerator CloseAfterDelay()
    {
        yield return new WaitForSeconds(closeDelay);
        textCompment.text = string.Empty;
        dialogueBox.SetActive(false);

        // bad ending -> Bob can be talked to again
        if (!goodEndingReached)
        {
            state = State.Idle;
            if (playerInRange) PlayerEntered();   // still standing next to Bob -> show the E text again
        }
    }

    // buttons 1st choices

    void OnOptionAPressed()
    {
        if (state == State.ButterflyChoice)
        {
            // "Yes, i love them"
            ShowReply(replyYes, ShowColourChoice);
        }
        else if (state == State.ColourChoice)
        {
            // "Orange"
            ShowGoodEnd(replyOrange);
        }
    }
    // buttons 2nd choices

    void OnOptionBPressed()
    {
        if (state == State.ButterflyChoice)
        {
            // "No, i don't like them"
            ShowEnd(replyNo);
        }
        else if (state == State.ColourChoice)
        {
            // "Blue"
            ShowGoodEnd(replyBlue);
        }
    }

    // button show/disable and stop typing

    void ShowChoices(string optionA, string optionB)
    {
        optionALabel.text = optionA;
        optionBLabel.text = optionB;
        optionAButton.gameObject.SetActive(true);
        optionBButton.gameObject.SetActive(true);
    }

    void HideChoices()
    {
        optionAButton.gameObject.SetActive(false);
        optionBButton.gameObject.SetActive(false);
    }

    void StopTyping()
    {
        if (typingRoutine != null)
        {
            StopCoroutine(typingRoutine);
            typingRoutine = null;
        }
    }

    // replacing current text
    void TypeText(string line, System.Action onFinished = null)
    {
        StopTyping();
        textCompment.text = string.Empty;
        typingRoutine = StartCoroutine(TypeLine(line, onFinished));
    }

    IEnumerator TypeLine(string line, System.Action onFinished)
    {
        foreach (char c in line.ToCharArray())
        {
            textCompment.text += c;
            yield return new WaitForSeconds(TextSpeed);
        }
        typingRoutine = null;
        onFinished?.Invoke();
    }
}