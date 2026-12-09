using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    public float limitTime;
    public float MaxTime;
    public Image Fill;
    public TextMeshProUGUI TimerText;


    public TextMeshProUGUI timeUpText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        limitTime -= Time.deltaTime;

        if (0 < limitTime)   //カウントダウン
        {
            Fill.fillAmount = Mathf.InverseLerp(0,MaxTime,limitTime);

            TimerText.text = limitTime.ToString("F0");
        }

        else if (limitTime <= 0)  //タイムアップ
        {
            timeUpText.text = "TIME UP!";

            // Invoke("ChangeScene", 2.f);
            StartCoroutine("ChangeScene");
        }

    }

    IEnumerator ChangeScene()
    {
        yield return new WaitForSeconds(2.0f);

        SceneManager.LoadScene("ResultScene");
    }
}
