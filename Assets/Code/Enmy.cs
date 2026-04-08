using UnityEngine;

public class Enmy : MonoBehaviour
{
    
    private int direction = 1;
    [SerializeField]
    private Biendungchung bienDungChung;
    
    void Start()
    {
        direction = Random.Range(0, 2) == 0 ? -1 : 1;
        
       
    }
    
  
    void Update()
    {
        transform.Translate(
            Vector2.right * direction * bienDungChung.EnmySpeed * Time.deltaTime);
      
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name.Equals("Boudary"))
        {
            direction =-direction;

        }
    }
}
