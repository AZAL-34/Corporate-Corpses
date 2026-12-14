using UnityEngine;
using UnityEngine.SceneManagement;

public class WinCheck : MonoBehaviour
{
    public GameObject finalArena;

    void Update()
    {
        if (finalArena.transform.childCount == 0)
        {
            SceneManager.LoadScene("WinScreen");
        }
    }
}
