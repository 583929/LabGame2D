using UnityEngine;
using UnityEngine.UI;

public class DieCount : MonoBehaviour
{
    private Text text;
    [SerializeField]
    private Biendungchung bienDungChung;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        text = GetComponent<Text> ();
    }

    // Update is called once per frame
    void Update()
    {
        text.text = "Die Count: " + bienDungChung.DieCount .ToString();
    }
}
