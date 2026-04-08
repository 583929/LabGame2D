using UnityEngine;

public class btnMenuController : MonoBehaviour
{
    [SerializeField]
    GameObject menuPanel;

    public void onClick()
    {
        menuPanel.SetActive(true);
        Time.timeScale = 1;
    }
}