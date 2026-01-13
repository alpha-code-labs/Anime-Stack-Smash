using UnityEngine;

public class FeedbackPanelController : MonoBehaviour
{
    public GameObject feedbackPanel;

    public void ShowFeedbackPanel()
    {
        feedbackPanel.SetActive(true);
    }

    public void HideFeedbackPanel()
    {
        feedbackPanel.SetActive(false);
    }
}
