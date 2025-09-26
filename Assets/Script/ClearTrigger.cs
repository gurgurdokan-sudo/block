using UnityEngine;

public class ClearTrigger : MonoBehaviour
{
    GameObject gameController;
    void Start()
    {
        gameController = GameObject.FindWithTag("GameController");
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        gameController.SendMessage("IncreaseeScore");
    }
}
