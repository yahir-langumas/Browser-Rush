using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UIHandler : MonoBehaviour
{
    public void ToggleText(TextMeshProUGUI text)
    {
        if (text.enabled)
        {
            text.enabled = false;
        }
        else
        {
            text.enabled = true;
        }
    }

    public void ToggleButton(Button button)
    {
        if (button.enabled)
        {
            button.enabled = false;
        }
        else
        {
            button.enabled = true;
        }
    }

    public void EnableText(TextMeshProUGUI text)
    {
        text.enabled = true;
    }

    public void EnableButton(Button button)
    {
        button.enabled = true;
    }

    public void DisableText(TextMeshProUGUI text)
    {
        text.enabled = false;
    }

    public void DisableButton(Button button)
    {
        button.enabled = false;
    }
}
