using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    private Vector2 inputDirection;
    [SerializeField]
    private int speed = 5;
    private Vector3 viTriBatDau;
    [SerializeField]
    private Biendungchung bienDungChung;
    [SerializeField]
    private GameObject[] beans;
    void Start()
    {
        viTriBatDau = transform.position;
        CancelInvoke(nameof(SpeedUp));

        InvokeRepeating(nameof(SpeedUp), 0f, 5f);
    }
    private void SpeedUp()
    {

        if (bienDungChung == null)
        {
            Debug.LogWarning("bienDungChung is not assigned on Player");
            return;
        }

        if (bienDungChung.EnmySpeed < 10)
        {
            bienDungChung.EnmySpeed += 1;
        }
    }
    private void OnDisable()
    {
        CancelInvoke(nameof(SpeedUp));
    }
    void Update()
    {
        if (inputDirection != Vector2.zero)
        {
            transform.Translate(inputDirection * Time.deltaTime * speed);
        }
    }
    public void OnMove(InputValue value)
    {
        inputDirection = value.Get<Vector2>();
      
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enmy"))
        {
            transform.position = viTriBatDau;
            if (bienDungChung != null)
            {
                bienDungChung.EnmySpeed = 4;
                bienDungChung.DieCount += 1;
            }
            else
            {
                Debug.LogWarning("bienDungChung is not assigned on Player");
            }

            if (beans != null)
            {
                foreach (var item in beans)
                {
                    if (!item.activeSelf)
                    {
                        item.SetActive(true);
                    }
                }
            }
        }
        if (collision.gameObject.CompareTag("Finish"))
        {
            //tim tat ca gameobject co tag la beans
            //gom tat ca gameobject co tag la beans vao 1 mang
            //if (GameObject.FindGameObjectWithTag("Beans")
            if (GameObject.FindGameObjectsWithTag("Beans").Length < 1)
            {
                if (bienDungChung != null)
                {
                    if (bienDungChung.CurrentMap < bienDungChung.TotalMap)  //CurrentMap hien tai la map 1, TotalMap la 2, neu CurrentMap < TotalMap thi load map tiep theo
                    {
                        bienDungChung.CurrentMap++;
                        SceneManager.LoadScene(bienDungChung.CurrentMap - 1);
                    }
                    else
                    {
                        Debug.Log("You Win!");
                    }
                }
                else
                {
                    Debug.LogWarning("bienDungChung is not assigned on Player");
                }
            }
            
        }
    }
}
