using System.Collections.Generic;
using UnityEngine;

public class NoteObject : MonoBehaviour
{
    public bool canBePressed;

    private bool obtained;

    public int orderInLayer;

    public KeyCode keyToPress;

    public BeatScroller bs;

    public GameObject parentThumbnail;
    public GameObject goodEffect;
    public GameObject greatEffect;
    public GameObject perfectEffect;
    public GameObject missEffect;

    public GameObject notesHolder;

    private SpriteRenderer thumbnailSprite;

    void Start()
    {
        thumbnailSprite = parentThumbnail.GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (!bs.hasStarted)
        {
            /*if (Input.anyKeyDown)
            {
                bs.hasStarted = true;
            }*/
        }
        else
        {
            parentThumbnail.transform.position += new Vector3(bs.beatTempo * Time.deltaTime, 0f, 0f);
        }

        if (Input.GetKeyDown(keyToPress))
        {
            if(canBePressed)
            {
                parentThumbnail.transform.position += new Vector3(0f, 0f, 0f);
                thumbnailSprite.sortingOrder += orderInLayer;
                obtained = true;
                gameObject.SetActive(false);

                //GameManager.instance.NoteHit();

                if (Mathf.Abs(transform.position.x) > 0.25)
                {
                    GameManager.instance.NormalHit();
                    Instantiate(goodEffect, transform.position, goodEffect.transform.rotation);
                }

                else if (Mathf.Abs(transform.position.x) > 0.05)
                {
                    GameManager.instance.GreatHit();
                    Instantiate(greatEffect, transform.position, greatEffect.transform.rotation);
                }

                else 
                {
                    GameManager.instance.PerfectHit();
                    Instantiate(perfectEffect, transform.position, perfectEffect.transform.rotation);
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Activator")
        {
            canBePressed = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Activator")
        {
            if (!obtained)
            {
                canBePressed = false;
                GameManager.instance.NoteMiss();
                Instantiate(missEffect, transform.position, missEffect.transform.rotation);
            }
        }
    }
}
