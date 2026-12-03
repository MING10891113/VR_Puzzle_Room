using UnityEngine;

// Shows the "Talk to the Guide" button only when the player is close to the NPC
// and the dialogue is not already open.
public class TalkProximity : MonoBehaviour
{
    public GameObject talkButton;
    public GameObject dialoguePanel;
    public Transform player;          // leave empty to use the main camera
    public float showDistance = 1.8f; // metres (horizontal)

    void LateUpdate()
    {
        if (talkButton == null) return;
        if (player == null)
        {
            if (Camera.main == null) return;
            player = Camera.main.transform;
        }

        Vector3 d = player.position - transform.position;
        d.y = 0f;
        bool near = d.magnitude <= showDistance;
        bool dialogueOpen = dialoguePanel != null && dialoguePanel.activeSelf;

        bool show = near && !dialogueOpen;
        if (talkButton.activeSelf != show) talkButton.SetActive(show);
    }
}
