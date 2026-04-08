using UnityEngine;

public class Enmy4 : MonoBehaviour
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
       transform.rotation = Quaternion.Euler(
           0,0, transform.rotation.eulerAngles.z
           +direction * bienDungChung.EnmySpeed
           *Time.deltaTime*10);
       
    }
    
   
}
