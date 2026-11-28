using UnityEngine;
using UnityEngine.InputSystem;

public class Lander : MonoBehaviour
{

  private Rigidbody2D rb;


  [SerializeField]
  private float _thrust = 70;
  [SerializeField]
  private float _turnSpeed = 100f;

  private float softLandingSpeed = 3.5f;

  private void Awake()
  {
    rb = GetComponent<Rigidbody2D>();
  }

    // Update is called once per frame
    private void Update()
    {
     
    }

    private void FixedUpdate()
  {
     if (Keyboard.current.upArrowKey.isPressed)
      {
          // Apply upward force to the lander
          rb.AddForce(_thrust * transform.up );
      }
       if (Keyboard.current.leftArrowKey.isPressed)
      {
          // Apply upward force to the lander
          rb.AddTorque(_turnSpeed);
      }
       if (Keyboard.current.rightArrowKey.isPressed)
      {
          // Apply upward force to the lander
          rb.AddTorque(-_turnSpeed);
      }
  }

  private void OnCollisionEnter2D(Collision2D collision2D)
  {
    if(collision2D.relativeVelocity.magnitude > softLandingSpeed)
    {
      Debug.Log("Lander has Crashed!");
         return;
    }
    float dotVector = Vector2.Dot(Vector2.up, transform.up);
    float minDotVector = 0.9f;

    if(dotVector < minDotVector)
    {
      Debug.Log("Lander has Crashed! too steep angle!");
      return;
    }

    Debug.Log("Lander has Landed!");
  }
}
