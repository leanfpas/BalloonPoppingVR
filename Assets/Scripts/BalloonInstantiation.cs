using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BalloonInstantiation : MonoBehaviour
{
    public float growSpeed;
    private Rigidbody balloonBody;
    private float scaleMultiplier;
    // Start is called before the first frame update
    void Start()
    {
        balloonBody = GetComponent<Rigidbody>();
        scaleMultiplier = 0;
        transform.localScale = Vector3.zero;
    }

    // Update is called once per frame
    void Update()
    {
        if(scaleMultiplier < 0.99f) {
            scaleMultiplier = Mathf.Lerp(scaleMultiplier, 1f, growSpeed);
            transform.localScale = new Vector3 (1, 1, 1) * scaleMultiplier;
        }

        if(transform.position.y > 100) {
            Destroy(gameObject);
        }
    }
}
