using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class Dialolguescript : MonoBehaviour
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
    public string greeting = "Jack: hello there lovely weather here ain't it";

    // 1st question
    public string weatherOption1 = "Yes, indeed the weather is lovely";
    public string weatherOption2 = "It seems alright i guess";

    // replies to the answer of the 1st question
    public string replyGoodMood = "Jack: Yup, and im in a good mood so you can take this music disk i have lying around.";
    public string replyBadMood = "Jack: Ouch, you in a bad mood or something?";

    // player thanks Jack (good)
    public string thanksOption1 = "Thank you kind soul";
    public string thanksOption2 = "Oh dang thank you";

    //final line (good)
    public string replyNoProblem = "Jack: No problem";

    // players final responding line that ends convo (bad)
    public string leaveOption1 = "Yeah, ill just take my leave";
    public string leaveOption2 = "Bro why did i bother even talking to you.";

    // final line(bad)
    public string lineEnd = "Jack: . . .?";

    private enum State { Idle, WaitingForE, Greeting, WeatherChoice, Reply, ThanksChoice, LeaveChoice, Finished }
    private State state = State.Idle;

    private Coroutine typingRoutine;
    private TMP_Text optionALabel;
    private TMP_Text optionBLabel;

    // false = the conversation can happen 
    // true = the good ending was reached so not happening again
    private bool goodEndingReached = false;
    private bool playerInRange = false;   // true while the player is standing inside the trigger area
    private bool LockMouse = false;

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

    // player walks up to Jack making the E key pop up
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
        /*
        if (LockMouse = false)
        {
            Cursor.lockState = CursorLockMode.Locked;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
        }
        */
    }

    // step by step dialouge

    void ShowGreeting()
    {
        state = State.Greeting;
        TypeText(greeting, onFinished: ShowWeatherChoice);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    // jack asking about weather
    void ShowWeatherChoice()
    {
        state = State.WeatherChoice;
        ShowChoices(weatherOption1, weatherOption2);
    }

    // good jack reply
    void ShowReply(string line, System.Action next)
    {
        state = State.Reply;
        HideChoices();
        TypeText(line, onFinished: next);
    }
    // good player reply (showing 2 good buttons)

    void ShowThanksChoice()
    {
        state = State.ThanksChoice;
        ShowChoices(thanksOption1, thanksOption2);
    }
    // bad reply (showing 2 bad buttons)
    void ShowLeaveChoice()
    {
        state = State.LeaveChoice;
        ShowChoices(leaveOption1, leaveOption2);
    }
    // after either good button is pressed
    void ShowNoProblem()
    {
        state = State.Finished;
        HideChoices();
        goodEndingReached = true;   // good ending which allows me to stop the conversation from happening once the good ending has been reached
        TypeText(replyNoProblem, onFinished: EndConversation);

    }

    void ShowEnd()
    {
        state = State.Finished;
        HideChoices();
        goodEndingReached = false;  // bad ending -> the conversation can happen again
        TypeText(lineEnd, onFinished: EndConversation);
        //LockMouse = true;
        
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

        // bad ending -> Jack can be talked to again
        if (!goodEndingReached)
        {
            state = State.Idle;
            if (playerInRange) PlayerEntered();   // still standing next to Jack -> show the E text again
        }
    }

    // buttons good choices

    void OnOptionAPressed()
    {
        if (state == State.WeatherChoice)
        {

            ShowReply(replyGoodMood, ShowThanksChoice);
        }
        else if (state == State.ThanksChoice)
        {

            ShowNoProblem();
        }
        else if (state == State.LeaveChoice)
        {
            ShowEnd();
        }
    }
    // buttons bad choices

    void OnOptionBPressed()
    {
        if (state == State.WeatherChoice)
        {

            ShowReply(replyBadMood, ShowLeaveChoice);
        }
        else if (state == State.ThanksChoice)
        {

            ShowNoProblem();
        }
        else if (state == State.LeaveChoice)
        {
            ShowEnd();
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