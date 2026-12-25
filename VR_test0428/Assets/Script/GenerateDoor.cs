using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.SceneManagement;

public class GenerateDoor : MonoBehaviour
{
    public GameObject Door;
    public  GameObject NewDoor;

    int doorRnd;

    [SerializeField] GameObject RightSlide;
    [SerializeField] GameObject LeftSlide;
    [SerializeField] GameObject RightPull;
    [SerializeField] GameObject LeftPull;

    protected static int Opened = 0;　　//とびら　開けた数


    [SerializeField] TextMeshProUGUI Text;


    public float OpenNum;  //Open判定の値
    public float MoveNum;　//扉スライドに移る値
    public float StopNum;  //扉　止まる位置
  //  public float speed;


    public AudioSource audioSource;
    public AudioClip Slide;　　//スライド
    public AudioClip Pull;  //軋み

    public GameObject pauseCanvas;
    public bool Pause = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    void Update()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            pauseCanvas.gameObject.SetActive(true);
            Time.timeScale = 0;
            Pause = true;
        }

        if (Pause)
        {
            if (Input.GetKey(KeyCode.C))
            {
                pauseCanvas.gameObject.SetActive(false);
                Time.timeScale = 1;
                Pause = false;
            }

            if (Input.GetKey(KeyCode.M))
            {
                SceneManager.LoadScene("StartScene");
                Pause = false;
            }
        }
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Door = GameObject.FindWithTag("Door");

        if (Door.GetComponent<Open>().open)
        {
            if (doorRnd <= 2)
                audioSource.PlayOneShot(Slide);       //効果音
            else
                audioSource.PlayOneShot(Pull);       //効果音


            if (Opened <= 10)
                doorRnd = Random.Range(1, 3);
            else
                doorRnd = Random.Range(1, 5);


            switch (doorRnd)
            {
                case 1:
                    NewDoor = RightSlide; break;

                case 2:
                    NewDoor = LeftSlide; break;

                case 3:
                    NewDoor = RightPull ;  break;

                case 4:
                    NewDoor = LeftPull; break;
            }

            Instantiate(NewDoor);
            Destroy(Door);

            Opened++;
            string opened = Opened.ToString();
            Text.text = opened;
        }

       
    }

    public static int GetScore()
    {
        return Opened;
    }
}
