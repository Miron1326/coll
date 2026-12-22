using UnityEngine;

public class WinPCEntity : MonoBehaviour
{
    private PlayerFunctions playerFunctions;

    private void Start()
    {
        playerFunctions = GameObject.Find("Player").GetComponent<PlayerFunctions>();
    }

    public void OnTriggerEnter2D(UnityEngine.Collider2D collision)
    {
        if (collision.transform.tag == "Player")
        {
            
        }
    }
}
