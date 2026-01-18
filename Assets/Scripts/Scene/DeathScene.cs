using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathScene : MonoBehaviour
{
    private const int LevelOneIndex = 0;

    void Start()
    {
        // Wait for player input to respawn.
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneController.setScene(LevelOneIndex);
        }
    }
}
