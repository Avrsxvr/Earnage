using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Photon.Pun;
using System.Collections.Generic;
using System.Collections;
using System.Text;

public class ChatManager : MonoBehaviour
{
    // --- SINGLETON ---
    public static ChatManager Instance;

    public TMP_InputField chatInputField;
    
    [Header("Bubble Settings")]
    public GameObject messagePrefab; // Drag your bubble prefab here
    public Transform chatContainer; // Drag your "Content" object inside the Scroll View here
    
    public int maxMessages = 25;
    private List<GameObject> messageObjects = new List<GameObject>();

    void Awake()
    {
        // Set the static instance so ChatProximity can find it
        Instance = this;
    }

    void Start()
    {
        chatInputField.onEndEdit.AddListener(OnEndEdit);
        
        // --- HARDCODE FIX (FOR FIRST MESSAGE POSITION) ---
        if (chatContainer != null)
        {
            RectTransform rt = chatContainer.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchoredPosition = Vector2.zero;
            }
        }
    }

    void OnEndEdit(string text)
    {
        if (!string.IsNullOrWhiteSpace(text))
        {
            SendChatMessage(text);
        }
    }

    public void SendChatMessage(string rawMessage)
    {
        if (!PhotonNetwork.InRoom) return;

        // 1. FIND YOUR OWN PLAYER (the one with your local script)
        ChatProximity myProxy = FindMyLocalProxy();
        if (myProxy == null)
        {
            Debug.LogError("CHAT ERROR: Could not find your player's ChatProximity script. Is it attached to your Player prefab?");
            return;
        }

        // 2. FORMAT THE MESSAGE (11 and 22 char dynamic wrap)
        string senderName = string.IsNullOrEmpty(PhotonNetwork.NickName) ? "Guest" : PhotonNetwork.NickName;
        string formattedBody = FormatToDynamicWidth(rawMessage);
        string finalMessage = senderName + ": " + formattedBody;
        
        // 3. BROADCAST THROUGH YOUR PLAYER
        myProxy.Broadcast(finalMessage);

        chatInputField.text = "";
        chatInputField.ActivateInputField(); 
    }

    // --- HELPER TO FIND OUR OWN LOCAL PLAYER SCRIPT ---
    private ChatProximity FindMyLocalProxy()
    {
        foreach (GameObject p in GameObject.FindGameObjectsWithTag("Player"))
        {
            PhotonView pv = p.GetComponent<PhotonView>();
            if (pv != null && pv.IsMine)
            {
                return p.GetComponent<ChatProximity>();
            }
        }
        return null;
    }

    // --- RE-USE: DYNAMIC WRAP LOGIC ---
    string FormatToDynamicWidth(string input)
    {
        if (string.IsNullOrEmpty(input)) return "";
        StringBuilder sb = new StringBuilder();
        int currentLineLength = 0;
        int maxForThisLine = 11;

        for (int i = 0; i < input.Length; i++)
        {
            sb.Append(input[i]);
            currentLineLength++;
            if (currentLineLength >= maxForThisLine)
            {
                if (i + 1 < input.Length)
                {
                    sb.Append("\n");
                    currentLineLength = 0;
                    maxForThisLine = 22;
                }
            }
        }
        return sb.ToString();
    }

    // --- NEW: CALLED BY ChatProximity TO SHOW THE MESSAGE ---
    public void AddMessageToUI(string message)
    {
        // --- STEP 1: CREATE THE MESSAGE BUBBLE ---
        GameObject newBubble = Instantiate(messagePrefab, chatContainer);
        
        // --- STEP 2: SET THE TEXT ---
        TMP_Text bubbleText = newBubble.GetComponentInChildren<TMP_Text>();
        if (bubbleText != null)
        {
            bubbleText.text = message;
        }

        // --- STEP 3: MANAGE HISTORY ---
        messageObjects.Add(newBubble);
        if (messageObjects.Count > maxMessages)
        {
            Destroy(messageObjects[0]);
            messageObjects.RemoveAt(0);
        }

        // --- STEP 4: FORCE LAYOUT REBUILD ---
        LayoutRebuilder.ForceRebuildLayoutImmediate(chatContainer.GetComponent<RectTransform>());

        // --- STEP 5: AUTO-SCROLL ---
        StartCoroutine(ScrollToBottom());
    }

    private IEnumerator ScrollToBottom()
    {
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        
        ScrollRect scrollRect = chatContainer.GetComponentInParent<ScrollRect>();
        if (scrollRect != null)
        {
            scrollRect.verticalNormalizedPosition = 0f;
        }
    }
}
