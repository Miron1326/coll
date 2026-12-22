using System.Collections.Generic;
using UnityEngine;

public class MouseControllerZone : MonoBehaviour
{
    [SerializeField]private List<CursorEnemy> cursorsEnabled;
    [SerializeField]private List<GameObject> cursorsAddWindow;

    public void OnTriggerEnter2D(UnityEngine.Collider2D collision)
    {
        if (collision.transform.tag == "Player")
        {
            foreach (CursorEnemy cursor in cursorsEnabled)
            {
                cursor.ActivateMouse();
                foreach(GameObject gameObjectToAdd in cursorsAddWindow)
                {
                    cursor.canCloseWindowsList.Add(gameObjectToAdd);
                }
            }
        }
    }

}
