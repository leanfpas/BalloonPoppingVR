using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class laserPewPew : MonoBehaviour
{
    private RaycastHit hit;
    public GameObject startObject;
    public float laserRange = 50f;
    private LineRenderer laserLine;

    // Start is called before the first frame update
    void Start()
    {
        laserLine = GetComponent<LineRenderer> ();
    }

    // Update is called once per frame
    void Update()
    {
        laserLine.SetPosition (0, startObject.transform.position);

        if (Physics.Raycast (startObject.transform.position, startObject.transform.forward, out hit, laserRange)) {
            laserLine.SetPosition(1, hit.point);

            if (hit.collider.gameObject.name == "BalloonPrefab(Clone)") {
                Destroy(hit.collider.gameObject);
            }
        } else {
            laserLine.SetPosition(1, startObject.transform.position + startObject.transform.forward * laserRange);
        }
    }
}
