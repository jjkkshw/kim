using UnityEngine;

public class Foot : MonoBehaviour
{
    public GameObject circle;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        circle.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(0, 3);
    }

}
