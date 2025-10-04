using System.Collections;
using UnityEngine;

public class CameraAnimationController : MonoBehaviour
{
    public Camera cam1;
    public Camera cam2;
    public Camera cam3;
    public Camera cam4;
    public Camera mainCam;

    public Camera p1; // Player 1 camera
    public Camera p2; // Player 2 camera

    public Transform target1; // Target for Cam1
    public Transform target2; // Target for Cam2

    public GameObject number3Image; // Countdown image for 3
    public GameObject number2Image; // Countdown image for 2
    public GameObject number1Image; // Countdown image for 1
    public GameObject brawlImage;
    public GameObject p1Dialogue;
    public GameObject p2Dialogue;

    public float cam1Duration;
    public float cam2Duration;
    public float cam3Duration;
    public float cam4Duration;
    public float p1p2MoveDuration; // Duration for P1 and P2 camera movements

    public AudioClip countdownMusic1; // Music clip for countdown

    private AudioSource audioSource1;

    public DuckAController duckAController;
    public DuckBController duckBController;

    public GameObject bubbleSpawn;
    public GameObject UI;

    private void Start()
    {
        // Initialize the AudioSource components
        audioSource1 = gameObject.AddComponent<AudioSource>();
        audioSource1.clip = countdownMusic1;
        audioSource1.loop = false; // No need to loop for countdown music

        // Start the camera sequence
        StartCoroutine(PlayCameraSequence());
    }

    private IEnumerator PlayCameraSequence()
    {
        // Step 1: Move P1 camera
        p1.gameObject.SetActive(true);
        yield return MoveCamera(p1, new Vector3(-28, 13, 2), new Vector3(-28, 13, 17), p1p2MoveDuration, p1.transform.rotation, p1.transform.rotation);
        p1Dialogue.SetActive(true);
        yield return new WaitForSeconds(3f);
        p1Dialogue.SetActive(false);
        p1.gameObject.SetActive(false);

        // Step 2: Move P2 camera
        p2.gameObject.SetActive(true);
        yield return MoveCamera(p2, new Vector3(-28, 13, 17.5f), new Vector3(-28, 13, 2.5f), p1p2MoveDuration, p2.transform.rotation, p2.transform.rotation);
        p2Dialogue.SetActive(true);
        yield return new WaitForSeconds(3f);
        p2Dialogue.SetActive(false);
        p2.gameObject.SetActive(false);

        // Step 3: Activate number 3 image, play countdown music, and enable Cam1
        audioSource1.Play();
        number3Image.SetActive(true);
        cam1.gameObject.SetActive(true);

        yield return MoveCameraCurved(cam1, new Vector3(-34, 13f, 28), new Vector3(-29, 13f, 33), new Vector3(-24, 13f, 28), cam1Duration, target1);
        number3Image.SetActive(false);
        cam1.gameObject.SetActive(false);

        // Step 4: Activate number 2 image and Cam2
        number2Image.SetActive(true);
        cam2.gameObject.SetActive(true);

        yield return MoveCameraCurved(cam2, new Vector3(-20, 13f, -8), new Vector3(-26, 13f, -13), new Vector3(-32, 13f, -8), cam2Duration, target2);
        number2Image.SetActive(false);
        cam2.gameObject.SetActive(false);

        // Step 5: Activate number 1 image and Cam3
        number1Image.SetActive(true);
        cam3.gameObject.SetActive(true);

        yield return MoveCamera(cam3, new Vector3(-28, 19, 10), new Vector3(-28, 34, 10), cam3Duration, Quaternion.Euler(90f, -90f, 0f), Quaternion.Euler(90f, -90f, 0f));
        number1Image.SetActive(false);
        cam3.gameObject.SetActive(false);

        // Step 6: Transition to Cam4
        cam4.gameObject.SetActive(true);
        yield return MoveCamera(cam4, new Vector3(-28, 34, 10), new Vector3(-12.68f, 30f, 10.38f), cam4Duration, Quaternion.Euler(90f, -90f, 0f), Quaternion.Euler(52f, -90f, 0f));
        cam4.gameObject.SetActive(false);

        // Step 7: Enable MainCam
        
        mainCam.gameObject.SetActive(true);
        mainCam.transform.position = cam4.transform.position;
        mainCam.transform.rotation = cam4.transform.rotation;

        // Display brawl text
        brawlImage.SetActive(true);
        yield return new WaitForSeconds(0.9f);
        brawlImage.SetActive(false);
        duckAController.enabled = true;
        duckBController.enabled = true;
        bubbleSpawn.SetActive(true);
        UI.SetActive(true);

        Debug.Log("Camera animation sequence completed!");
    }

    private IEnumerator MoveCameraCurved(Camera camera, Vector3 startPoint, Vector3 controlPoint, Vector3 endPoint, float duration, Transform target)
    {
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;
            Vector3 position = CalculateBezierPoint(t, startPoint, controlPoint, endPoint);
            camera.transform.position = position;
            camera.transform.LookAt(target);
            yield return null;
        }

        camera.transform.position = endPoint;
        camera.transform.LookAt(target);
    }

    private IEnumerator MoveCamera(Camera camera, Vector3 startPosition, Vector3 endPosition, float duration, Quaternion startRotation, Quaternion endRotation)
    {
        float elapsedTime = 0f;

        camera.transform.position = startPosition;
        camera.transform.rotation = startRotation;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;

            camera.transform.position = Vector3.Lerp(startPosition, endPosition, t);
            camera.transform.rotation = Quaternion.Slerp(startRotation, endRotation, t);
            yield return null;
        }

        camera.transform.position = endPosition;
        camera.transform.rotation = endRotation;
    }

    private Vector3 CalculateBezierPoint(float t, Vector3 p0, Vector3 p1, Vector3 p2)
    {
        float u = 1 - t;
        float tt = t * t;
        float uu = u * u;

        return (uu * p0) + (2 * u * t * p1) + (tt * p2);
    }
}