using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ScoreManager : MonoBehaviour
{
    public static int score;
    public ScoreManager instance;

    [SerializeField] Text text;


    void Awake ()
    {
        instance = this;
        score = 0;
    }


    public void UpdateScore(int s)
    {
        score += s;
        text.text = "Score: " + score;
    }
}
