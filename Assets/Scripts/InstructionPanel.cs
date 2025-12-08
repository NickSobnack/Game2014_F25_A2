using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class InstructionPanel : MonoBehaviour
{
    [SerializeField] private Button nextButton;
    [SerializeField] private Button prevButton;

    [SerializeField] private List<GameObject> pages = new List<GameObject>();

    private int currentPageIndex = 0;

    void Start()
    {
        ShowPage(0);

        nextButton.onClick.AddListener(NextPage);
        prevButton.onClick.AddListener(PrevPage);
    }

    void ShowPage(int index)
    {
        if (pages.Count == 0) return;

        // Hide all pages except the one we want
        for (int i = 0; i < pages.Count; i++)
        {
            pages[i].SetActive(i == index);
        }

        currentPageIndex = index;

        // Disable buttons at boundaries
        prevButton.interactable = currentPageIndex > 0;
        nextButton.interactable = currentPageIndex < pages.Count - 1;
    }

    public void NextPage()
    {
        if (currentPageIndex < pages.Count - 1)
        {
            ShowPage(currentPageIndex + 1);
        }
    }

    public void PrevPage()
    {
        if (currentPageIndex > 0)
        {
            ShowPage(currentPageIndex - 1);
        }
    }
}
