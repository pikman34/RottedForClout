using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NUnit.Framework.Constraints;

public class GameManager : MonoBehaviour
{
    public AudioSource theMusic;

    public bool startPlaying;

    public BeatScroller theBS;

    public static GameManager instance;

    public float currentScore;
    public int scorePerNote = 25;
    public int scorePerGreatNote = 50;
    public int scorePerPerfectNote = 100;

    public int currentMultiplier;
    public int multiplierTracker;
    public int[] multiplierThresholds;

    public Animator canvasAnimator;

    public TextMeshProUGUI scoreText;

    public float totalNotes;
    public float goodHits;
    public float greatHits;
    public float perfectHits;
    public float missedHits;

    public GameObject resultScreen;
    public TextMeshProUGUI goodsText, greatsText, perfectsText, missesText, finalScoreText;

    void Start()
    {
        instance = this;
        currentMultiplier =  1;
        canvasAnimator.enabled = false;

        totalNotes = FindObjectsByType<NoteObject>(FindObjectsSortMode.None).Length;
    }

    // Update is called once per frame
    void Update()
    {
        if(!startPlaying)
        {
            if (Input.anyKeyDown)
            {
                startPlaying = true;
                theBS.hasStarted = true;
                canvasAnimator.enabled = true;

                theMusic.Play();
            }
        }
        else
        {
            if (!theMusic.isPlaying && !resultScreen.activeInHierarchy)
            {
                resultScreen.SetActive(true);

                goodsText.text = goodHits.ToString();
                greatsText.text = greatHits.ToString();
                perfectsText.text = perfectHits.ToString();
                missesText.text = missedHits.ToString();

                finalScoreText.text = currentScore.ToString();
            }
        }
    }

    public void NoteHit()
    {
        Debug.Log("Hit");
        
        if (currentMultiplier - 1 < multiplierThresholds.Length)
        {
            multiplierTracker ++;

            if (multiplierThresholds[currentMultiplier - 1] <= multiplierTracker)
            {
                multiplierTracker = 0;
                currentMultiplier++;
            }
            scoreText.text = "" + currentScore;
        }
    }

    public void NormalHit()
    {
        currentScore += scorePerNote * currentMultiplier;
        NoteHit();

        goodHits++;
    }

    public void GreatHit()
    {
        currentScore += scorePerGreatNote * currentMultiplier;
        NoteHit();

        greatHits++;
    }

    public void PerfectHit()
    {
        currentScore += scorePerPerfectNote * currentMultiplier;
        NoteHit();

        perfectHits++;
    }

    public void NoteMiss()
    {
        Debug.Log("Miss");

        currentMultiplier = 1;
        multiplierTracker = 0;

        missedHits++;
    }
}
