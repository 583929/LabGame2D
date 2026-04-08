using UnityEngine;

public class BeanController : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name.CompareTo("Player")==0)
        {
            gameObject.SetActive(false);
        }
    }
}
