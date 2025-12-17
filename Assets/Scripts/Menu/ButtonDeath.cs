using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonDeath : MonoBehaviour
{
  public void ReturnMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
