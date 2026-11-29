using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Lander : MonoBehaviour
{


public event Action OnLeftThrusterOn;
public event Action OnMiddleThrusterOn;
public event Action OnRightThrusterOn;

public event Action OnLeftThrusterOff;
public event Action OnMiddleThrusterOff;
public event Action OnRightThrusterOff;

  private Rigidbody2D rb;


  [SerializeField]
  private float _thrust = 70;
  [SerializeField]
  private float _turnSpeed = 100f;

  private float softLandingVelocityMagnitude = 3.5f;
  private bool isMiddleThrusterActive;
  private bool isLeftThrusterActive;
  private bool isRightThrusterActive;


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

      if (!isMiddleThrusterActive)
      {
        isMiddleThrusterActive = true;
        OnMiddleThrusterOn?.Invoke();

      }

    }
    else
    {
      if(isMiddleThrusterActive)
      {
        isMiddleThrusterActive = false;
        OnMiddleThrusterOff?.Invoke();
        
      }
    }
       if (Keyboard.current.leftArrowKey.isPressed)
      {
          // Apply upward force to the lander
          rb.AddTorque(_turnSpeed);

          if(!isLeftThrusterActive)
          {
            isLeftThrusterActive = true;
            OnLeftThrusterOn?.Invoke();
          }
      }
        else
    {
      if(isLeftThrusterActive)
      {
        isLeftThrusterActive = false;
        OnLeftThrusterOff?.Invoke();
 
      }
    }
       if (Keyboard.current.rightArrowKey.isPressed)
      {
          // Apply upward force to the lander
          rb.AddTorque(-_turnSpeed);
          
          if(!isRightThrusterActive)
      {
         isRightThrusterActive = true;
          OnRightThrusterOn?.Invoke();

      }
      
       } else
    {
      if(isRightThrusterActive)
      {
       isRightThrusterActive = false;
        OnRightThrusterOff?.Invoke();
   
      }
    }
  
      
      
  }

  private void OnCollisionEnter2D(Collision2D collision2D)
  {
    if(!collision2D.gameObject.TryGetComponent(out LandingPad landingPad))
    {
      Debug.Log("Lander has Crashed! not a landing pad!");
      return;
    }

    if(collision2D.relativeVelocity.magnitude > softLandingVelocityMagnitude)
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

    float maxScoreAmountLandingAngle = 100f;
    float scoreDotVectorMultiplier = 10f;
    float relativeVelocityMagnitude = collision2D.relativeVelocity.magnitude;

    float landingAngleScore = maxScoreAmountLandingAngle - Mathf.Abs(dotVector - 1f) * scoreDotVectorMultiplier * maxScoreAmountLandingAngle;

    float maxScoreAmountLandingSpeed = 100f;
    float landingSpeedScore = (softLandingVelocityMagnitude - relativeVelocityMagnitude) * maxScoreAmountLandingSpeed;

      Debug.Log("Landing Angle Score: " + landingAngleScore);
      Debug.Log("Landing Speed Score: " + landingSpeedScore);


    float totalScore = (landingAngleScore + landingSpeedScore) * landingPad.GetScoreMultiplier();
    Debug.Log("Total Score: " + totalScore);
  }

  public bool IsMiddleThrusterActive => isMiddleThrusterActive;
  public bool IsLeftThrusterActive => isLeftThrusterActive;
  public bool IsRightThrusterActive => isRightThrusterActive;
}