using UnityEngine;
using System.Collections;

public class ControlsPanel : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(HidePanel());
    }

    IEnumerator HidePanel()
    {
        yield return new WaitForSeconds(5f);

        gameObject.SetActive(false);
    }
}