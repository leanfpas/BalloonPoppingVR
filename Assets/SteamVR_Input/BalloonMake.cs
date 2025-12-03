using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR;

public class BalloonMake : MonoBehaviour
{
    public Rigidbody BalloonPrefab;
    public Transform leftHandEnd;
    public Transform rightHandEnd;
    private bool leftInflating;
    private bool rightInflating;

    public GameObject leftLaser;
    public GameObject rightLaser;

    void Start()
    {
        leftInflating = false;
        rightInflating = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(SteamVR_Actions._default.BalloonMake.GetStateDown(SteamVR_Input_Sources.LeftHand) && ! leftInflating)
        {
            leftInflating = true;
            StartCoroutine(InstantiateBalloon(leftHandEnd));
        }
        if(SteamVR_Actions._default.BalloonMake.GetStateDown(SteamVR_Input_Sources.RightHand) && ! rightInflating)
        {
            rightInflating = true;
            StartCoroutine(InstantiateBalloon(rightHandEnd));
        }

        if(SteamVR_Actions._default.GrabPinch.GetStateDown(SteamVR_Input_Sources.LeftHand))
        {
            leftLaser.SetActive(!leftLaser.activeSelf);
        }
        if(SteamVR_Actions._default.GrabPinch.GetStateDown(SteamVR_Input_Sources.RightHand))
        {
            rightLaser.SetActive(!rightLaser.activeSelf);
        }
    }

    private IEnumerator InstantiateBalloon(Transform handEnd)
    {
        Rigidbody newBalloon = Instantiate(BalloonPrefab, handEnd.position, handEnd.rotation);
        newBalloon.transform.parent = handEnd;
        yield return new WaitForSeconds(2f);
        newBalloon.transform.parent = null; 
        newBalloon.isKinematic = false;
        if (handEnd == leftHandEnd) {
            leftInflating = false;
        } else {
            rightInflating = false;
        }
            
    }
}
