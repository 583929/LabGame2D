using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.LowLevelPhysics2D;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MenuController : MonoBehaviour
{
    private VisualElement root;
    [SerializeField]
    private Biendungchung bienDungChung;
    void Start()
    {

    }

    private void OnEnable()
    {
        root = GetComponent<UIDocument>().rootVisualElement;

        Button btnResume = root.Q<Button>("btnResume");
        btnResume.clicked += RemuseGame;

        Button btnLv1 = root.Q<Button>("btnLv1");
        btnLv1.clicked += level1;

        Button btnLv2 = root.Q<Button>("btnLv2");
        btnLv2.clicked += level2;

        Button btnLv3 = root.Q<Button>("btnLv3");
        btnLv3.clicked += level3;

        Button btnLv4 = root.Q<Button>("btnLv4");
        btnLv4.clicked += level4;

    }


    void RemuseGame()
    {
        Time.timeScale = 1;
        gameObject.SetActive(false);
    }

    void level1()
    {
        bienDungChung.CurrentMap = 1;
        SceneManager.LoadScene(bienDungChung.CurrentMap - 1);
    }

    void level2()
    {
        bienDungChung.CurrentMap = 2;
        SceneManager.LoadScene(bienDungChung.CurrentMap - 1);
    }
    void level3()
    {
        bienDungChung.CurrentMap = 3;
        SceneManager.LoadScene(bienDungChung.CurrentMap - 1);
    }
    void level4()
    {
        bienDungChung.CurrentMap = 4;
        SceneManager.LoadScene(bienDungChung.CurrentMap - 1);
    }
}