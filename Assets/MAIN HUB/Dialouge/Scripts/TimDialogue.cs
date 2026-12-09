using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class TimDialogue : MonoBehaviour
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
    public string greeting = "Tim: Hello there wana hear a joke?";

    // 1st question
    public string jokeOption1 = "Sure what is it";
    public string jokeOption2 = "No, i don't";

    // reply when the player says no (bad)
    public string replyNoJoke = "Tim: oof why so serious?";

    // reply when the player says yes
    public string replyJoke = "Tim: Nothing hahaha";

    // players reaction to the joke
    public string laughOption1 = "AHAHAHA";
    public string laughOption2 = "...";

    //final line (good)
    public string replyLaughed = "Tim: Alright here, take this disc.";

    // final line(bad)
    public string replyNotLaughed = "Tim: ...okay?";

    private enum State { Idle, WaitingForE, Greeting, JokeChoice, Reply, LaughChoice, Finished }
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

    // player walks up to Tim making the E key pop up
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

    // waiting for E key
    void Update()
    {

        if (!goodEndingReached && state == State.WaitingForE && Input.GetKeyDown(KeyCode.E))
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
        TypeText(greeting, onFinished: ShowJokeChoice);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    // tim asking about the joke
    void ShowJokeChoice()
    {
        state = State.JokeChoice;
        ShowChoices(jokeOption1, jokeOption2);
    }

    // tim reply
    void ShowReply(string line, System.Action next)
    {
        state = State.Reply;
        HideChoices();
        TypeText(line, onFinished: next);
    }
    // player reaction (showing 2 buttons)

    void ShowLaughChoice()
    {
        state = State.LaughChoice;
        ShowChoices(laughOption1, laughOption2);
    }
    // after the player laughs
    void ShowLaughedEnd()
    {
        state = State.Finished;
        HideChoices();
        goodEndingReached = true;   // good ending which allows me to stop the conversation from happening once the good ending has been reached
        TypeText(replyLaughed, onFinished: EndConversation);

    }

    // any bad ending (said no to the joke or didn't laugh)
    void ShowEnd(string line)
    {
        state = State.Finished;
        HideChoices();
        goodEndingReached = false;  // bad ending -> the conversation can happen again
        TypeText(line, onFinished: EndConversation);

    }

    // conversation is over -> wait a moment so the last line can be read, then close the box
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

        // bad ending -> Tim can be talked to again
        if (!goodEndingReached)
        {
            state = State.Idle;
            if (playerInRange) PlayerEntered();   // still standing next to Tim -> show the E text again
        }
    }

    // buttons 1st choices

    void OnOptionAPressed()
    {
        if (state == State.JokeChoice)
        {
            // "Sure what is it"
            ShowReply(replyJoke, ShowLaughChoice);
        }
        else if (state == State.LaughChoice)
        {
            // "AHAHAHA"
            ShowLaughedEnd();
        }
    }
    // buttons 2nd choices

    void OnOptionBPressed()
    {
        if (state == State.JokeChoice)
        {
            // "No, i don't"
            ShowEnd(replyNoJoke);
        }
        else if (state == State.LaughChoice)
        {
            // "..."
            ShowEnd(replyNotLaughed);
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