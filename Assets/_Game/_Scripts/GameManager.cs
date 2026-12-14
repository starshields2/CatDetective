using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private AudioClip defaultTrack;
    [SerializeField] private AudioClip basementTrack;
    [SerializeField] private GameObject pauseMenu;
    
    void Start()
    {
        AudioManager.instance.PlayMusic(defaultTrack);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && pauseMenu)
        {
            pauseMenu.SetActive(!pauseMenu.activeSelf);
        }
    }
    
    public void SwapMusic()
    {
        AudioManager.instance.PlayMusic(basementTrack);
    }

    public void StartCaseOne()
    {
        SceneManager.LoadScene("Case 1");
    }

    public void StartMainMenu()
    {
        SceneManager.LoadScene("Main Menu");
    }
    public void Quit()
    {
        Application.Quit();
    }
}
