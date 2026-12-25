using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.Audio;


public class StartScript : MonoBehaviour
{
    [SerializeField] GameObject Rdoor;
    [SerializeField] GameObject Ldoor;

    public bool Ropen = false;
    public bool Lopen = false;
    public AudioSource Slide;  //スライド効果音

    public GameObject startCanvas;
    public GameObject Canvas2;

    [SerializeField] TextMeshProUGUI TimerText;
    public GameObject CDcanvas;  //カウントダウンキャンバス

    public float countdown;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       // StartCoroutine("StartText");
    }

    // Update is called once per frame
    void Update()
    {
   
        if (Ropen && Lopen) //左右の扉が開いたら
        {
            CDcanvas.gameObject.SetActive(true);

            countdown -= Time.deltaTime;　　//カウントダウン開始
            if (countdown <= 1)
            {
                countdown = 1;
                ChangeScene();
            }
            TimerText.text = countdown.ToString("F0");
        }

        if (Ropen ==false && Rdoor.GetComponent<Open>().open)
        {
            Slide.Play();       //効果音
            Destroy(Rdoor);
            Ropen = true;
        }
        if (Lopen == false && Ldoor.GetComponent<Open>().open)
        {
            Slide.Play();       //効果音
            Destroy(Ldoor);
            Lopen = true;
        }

        if (Input.GetKey(KeyCode.Space))
        {
            Ropen = true;
            Lopen = true;
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            startCanvas.gameObject.SetActive(false);
            Canvas2.gameObject.SetActive(true);
        }
    }


    //IEnumerator StartText()
    //{
    //    yield return new WaitForSeconds(3.0f);
    //    startCanvas.gameObject.SetActive(false);
    //    Canvas2.gameObject.SetActive(true);
    //}

    void ChangeScene()
    {
        SceneManager.LoadScene("MainScene");
    }
}
