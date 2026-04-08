using UnityEngine;

public class BeatScroller : MonoBehaviour
{
    
    public float beatTempo;

    public bool hasStarted;

    void Start()
    {
        beatTempo = beatTempo / 60f;
    }

    // Update is called once per frame
    void Update()
    {

    }
}
