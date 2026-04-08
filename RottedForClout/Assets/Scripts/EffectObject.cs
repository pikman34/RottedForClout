using UnityEngine;

public class EffectObject : MonoBehaviour
{
    public float lifetime = 1f;

    public GameObject effect;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        effect.transform.position += new Vector3(0f, 1f * Time.deltaTime, 0f);
        Destroy(gameObject, lifetime);
    }
}
