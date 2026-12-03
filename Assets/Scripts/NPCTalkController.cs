using UnityEngine;

// Plays the NPC's Talk animation while the dialogue panel is open, and Idle when it is closed.
public class NPCTalkController : MonoBehaviour
{
    public GameObject dialoguePanel;
    public Animator animator;
    public string parameterName = "Talking";

    void Awake()
    {
        if (animator == null) animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (animator != null && dialoguePanel != null)
            animator.SetBool(parameterName, dialoguePanel.activeInHierarchy);
    }
}
