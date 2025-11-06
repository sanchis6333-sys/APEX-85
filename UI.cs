using UnityEngine;
using TMPro;
using System;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;
public class UI : MonoBehaviour
{
    private TMP_Text m_Text;
    private TMP_Text timer;
    private TMP_Text score;
    public float speed = 0, mins = 2, points = 0, secs = 0;


    public void GetTXT()
    {
        m_Text = GameObject.Find("Speedometer").GetComponent<TMP_Text>();
        score = GameObject.Find("Score").GetComponent<TMP_Text>();
        timer = GameObject.Find("Time").GetComponent<TMP_Text>();
        StartCoroutine(Count_Time());
    }
    private void Update()
    {
        speed = -GameObject.Find("DeLorean").GetComponent<Rigidbody>().linearVelocity.z;
        m_Text.text = Math.Round(speed).ToString();
        score.text = "Score: " + points.ToString();
    }
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name, LoadSceneMode.Single);
    }
    public void Pause(bool pause)
    {
        if (pause)
        {
            Time.timeScale = 0f;
            AudioListener.pause = true;
        }
        if (!pause)
        {
            Time.timeScale = 1f;
            AudioListener.pause = false;
        }
        
    }
    IEnumerator Count_Time()
    {
        while (true)
        {
            if (secs <= 0)
            {
                mins--;
                secs = 59;

            }
            timer.text = mins.ToString() + ":" + secs.ToString();
            yield return new WaitForSeconds(1);
            secs -= 1;
            if (mins <= -1)
            {
                mins = 0;
                secs = 0;
                break;
            }
        }
    }
}
