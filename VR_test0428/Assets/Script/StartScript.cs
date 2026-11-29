using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;


public class StartScript : MonoBehaviour
{
    [SerializeField] GameObject Rdoor;
    [SerializeField] GameObject Ldoor;


    [SerializeField] TextMeshProUGUI TimerText;
    public GameObject Text;


    public float countdown = 3f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine("StartText");
    }

    // Update is called once per frame
    void Update()
    {
        if (Rdoor.GetComponent<Open>().open)
            Destroy(Rdoor);
        if (Ldoor.GetComponent<Open>().open)
            Destroy(Ldoor);


        if (Rdoor.GetComponent<Open>().open && Ldoor.GetComponent<Open>().open) //左右の扉が開いたら
        {
            countdown -= Time.deltaTime;　　//カウントダウン開始
            if (countdown <= 1)
            {
                countdown = 1;
                ChangeScene();
            }
            TimerText.text = countdown.ToString("F0");
        }

    }

    IEnumerator StartText()
    {
        yield return new WaitForSeconds(3.0f);
        Text.gameObject.SetActive(false);
    }

    void ChangeScene()
    {
        SceneManager.LoadScene("MainScene");
    }
}
