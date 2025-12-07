using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // Needed for scene loading
using System.Collections.Generic;

public class LevelSelector : MonoBehaviour
{
    [Header("Level Buttons")]
    public List<Button> levelButtons;

    [Header("Navigation Buttons")]
    public Button nextButton;
    public Button prevButton;
    public Button playButton; 

    [Range(0.1f, 2f)] public float highlightedScale = 1f;
    [Range(0.1f, 2f)] public float dimmedScale = 0.7f;

    private int currentIndex = 0;

    private void Start()
    {
        if (nextButton != null) nextButton.onClick.AddListener(SelectNext);
        if (prevButton != null) prevButton.onClick.AddListener(SelectPrev);
        if (playButton != null) playButton.onClick.AddListener(PlayCurrentLevel); 

        if (levelButtons.Count > 0) HighlightCurrent();
    }

    private void HighlightCurrent()
    {
        for (int i = 0; i < levelButtons.Count; i++)
        {
            if (i == currentIndex)
                levelButtons[i].transform.localScale = Vector3.one * highlightedScale;
            else
                levelButtons[i].transform.localScale = Vector3.one * dimmedScale;
        }
    }

    private void SelectNext()
    {
        currentIndex++;
        if (currentIndex >= levelButtons.Count) currentIndex = 0;
        HighlightCurrent();
    }

    private void SelectPrev()
    {
        currentIndex--;
        if (currentIndex < 0) currentIndex = levelButtons.Count - 1;
        HighlightCurrent();
    }

    private void PlayCurrentLevel()
    {
        // Load by button name which corresponds to scene name.
        string sceneName = levelButtons[currentIndex].name;
    }
}
