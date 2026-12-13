using UnityEngine;
using TMPro;
public class GameController : MonoBehaviour
{
    [SerializeField] private GameObject Player;
    [SerializeField] public float Timer;
    [SerializeField] private TMP_Text TimeText;
    [SerializeField] private TMP_Text LoseText;
    [SerializeField] Transform iniPos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LoseText.text="";
        Timer=10;
        Player.SetActive(true);
        Player.transform.position=iniPos.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            LoseText.text="";
            Timer=10;
            Player.SetActive(true);
            Player.transform.position=iniPos.position;
        }

        if (Timer > 0)
        {
            int TimeLeft=((int)Timer);
            TimeText.text=TimeLeft.ToString();
            Timer=Timer-1*Time.deltaTime;
        }
        else
        {
            LoseText.text="Has perdido";
            Player.SetActive(false);
        }

    }
    public void MoreTime()
    {
        Timer=10;
    }
}
