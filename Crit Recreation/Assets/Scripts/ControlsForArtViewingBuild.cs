using UnityEngine;

public class ControlsForArtViewingBuild : MonoBehaviour
{

    public float speed = 5f;
    public float rotSpeed = 3f;

    public AudioSource music;

    public GameObject controlText;

    private float verticalRot = 0f;

    void Start()
    {
        if (music == null)
        {
            music = FindAnyObjectByType<AudioSource>();
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            transform.position += transform.forward * Time.deltaTime * speed;
        }
        if (Input.GetKey(KeyCode.S))
        {
            transform.position -= transform.forward * Time.deltaTime * speed;
        }
        if (Input.GetKey(KeyCode.A))
        {
            transform.position -= transform.right * Time.deltaTime * speed;
        }
        if (Input.GetKey(KeyCode.D))
        {
            transform.position += transform.right * Time.deltaTime * speed;
        }
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (music.isPlaying)
            {
                music.Pause();
            }
            else
            {
                music.Play();
            }
        }
        float mouseX = Input.GetAxis("Mouse X") * rotSpeed * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * rotSpeed * Time.deltaTime;
        verticalRot -= mouseY;
        verticalRot = Mathf.Clamp(verticalRot, -90, 90);
        transform.localRotation = Quaternion.Euler(verticalRot, transform.localEulerAngles.y + mouseX, 0f);
        if (Input.GetKeyDown(KeyCode.H))
        {
            controlText.SetActive(!controlText.activeSelf);
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }

}
