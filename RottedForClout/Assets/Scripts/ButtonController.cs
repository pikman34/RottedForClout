using UnityEngine;

public class ButtonController : MonoBehaviour
{

    private SpriteRenderer sr;
    public Sprite defaultButton;
    public Sprite pressedButton;

    public KeyCode keyToPress;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(keyToPress))
        {
            sr.sprite = pressedButton;
        }

        if (Input.GetKeyUp(keyToPress))
        {
            sr.sprite = defaultButton;
        }
    }
}
