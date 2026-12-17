using UnityEngine;
using UnityEngine.SceneManagement;

public class JUT_StartSystem : MonoBehaviour
{
    void Update()
    {
        if (Input.anyKeyDown)
        {
            SceneManager.LoadScene("JumpUpTower");
        }
    }
}
