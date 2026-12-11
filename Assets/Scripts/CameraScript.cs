using UnityEngine;
using UnityEngine.InputSystem.XR;

using UnityEngine.XR.ARFoundation;

public class CameraScript : MonoBehaviour
{

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var driver = GetComponent<TrackedPoseDriver>();

        driver.trackingType = TrackedPoseDriver.TrackingType.RotationOnly;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
