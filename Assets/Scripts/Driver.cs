using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Driver : MonoBehaviour
{
    [SerializeField] float steerSpeed = 200f;
    [SerializeField] float currentSpeed = 5f;
    [SerializeField] float boostSpeed = 2f;
    [SerializeField] float regularSpeed = 5f;
    [SerializeField] TMP_Text boostText;

    void Start()
    {
        boostText.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        float steer = 0f;
        float movement = 0f;

        Movement(movement, steer);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("SpeedBoost"))
        {
            currentSpeed = currentSpeed * boostSpeed;
            boostText.gameObject.SetActive(true);
            Destroy(collision.gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        currentSpeed = regularSpeed;
        boostText.gameObject.SetActive(false);
    }

    void Movement(float movement, float steer)
    {

        if (Keyboard.current.wKey.isPressed) {movement = 1f;}
        if (Keyboard.current.aKey.isPressed){steer = 1f;}
        if (Keyboard.current.sKey.isPressed){movement = -1f;}
        if (Keyboard.current.dKey.isPressed){steer = -1f;}

        transform.Rotate(0, 0, steerSpeed * steer * Time.deltaTime);
        transform.Translate(0, currentSpeed * movement * Time.deltaTime, 0);
    }
}
