using System.Reflection;
using UnityEngine;
using UnityEngine.Audio;

public class ChildObject : MonoBehaviour
{
    [SerializeField] GameObject Door;

    public AudioSource asioto;Å@Å@//ë´âπ

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        asioto.Play();       //å¯â âπ
    }

    // Update is called once per frame
    void Update()
    {

        if (Door.GetComponent<Open>().stop)
        {
            this.gameObject.transform.parent = null;
            asioto.Stop();
        }
    }
}
