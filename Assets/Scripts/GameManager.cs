using UnityEngine;

/*-- GameManager: initializes and controls the Solitaire game in Unity --*/
public class GameManager : MonoBehaviour
{
    private Game gameInstance;

    void Start()
    {
        Debug.Log("Creating Solitaire Game object...");

        // Create a new GameObject and attach the Game script
        GameObject gameObject = new GameObject("Game");
        gameInstance = gameObject.AddComponent<Game>();

        Debug.Log("Game object initialized successfully!");
    }

    void Update()
    {
        // Press R to restart the game
        if (Input.GetKeyDown(KeyCode.R))
        {
            Debug.Log("Restarting Solitaire...");

            // Destroy the old Game object
            Destroy(GameObject.Find("Game"));

            // Create a new Game instance
            GameObject gameObject = new GameObject("Game");
            gameInstance = gameObject.AddComponent<Game>();
        }
    }
}
