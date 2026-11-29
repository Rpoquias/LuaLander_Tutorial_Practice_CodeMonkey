using UnityEngine;

public class LanderVisuals : MonoBehaviour
{
  
  
  [SerializeField] private ParticleSystem leftThruster; 
  [SerializeField] private ParticleSystem middleThruster;
  [SerializeField] private ParticleSystem rightThruster;

private Lander _lander;

  private void Awake()
  {
    _lander = GetComponent<Lander>();
    _lander.OnLeftThrusterOn += Lander_OnLeftThrusterOn;
    _lander.OnMiddleThrusterOn += Lander_OnMiddleThrusterOn;
    _lander.OnRightThrusterOn += Lander_OnRightThrusterOn;
    _lander.OnLeftThrusterOff += Lander_OnLeftThrusterOff;
    _lander.OnMiddleThrusterOff += Lander_OnMiddleThrusterOff;
    _lander.OnRightThrusterOff += Lander_OnRightThrusterOff;
  }


  private void Lander_OnRightThrusterOn()
  {
UpdateRightThrusterVisual();
  }

  private void Lander_OnMiddleThrusterOn()
  {
    middleThruster.Play();
    UpdateLeftThrusterVisual();
    UpdateRightThrusterVisual();
  }

  private void Lander_OnLeftThrusterOn()
  {
UpdateLeftThrusterVisual();
  }
  private void Lander_OnLeftThrusterOff()
    {
      UpdateLeftThrusterVisual();
    }
    private void Lander_OnMiddleThrusterOff()
    {
        middleThruster.Stop();
        UpdateLeftThrusterVisual();
        UpdateRightThrusterVisual();
    }

    private void Lander_OnRightThrusterOff()
    {
       UpdateRightThrusterVisual();
    
    }
    

    private void UpdateLeftThrusterVisual()
    {
        if (_lander.IsLeftThrusterActive || _lander.IsMiddleThrusterActive)
        {
            leftThruster.Play();
        }
        else
        {
            leftThruster.Stop();
        }
    }
    private void UpdateRightThrusterVisual()
    {
        if (_lander.IsRightThrusterActive || _lander.IsMiddleThrusterActive)
        {
            rightThruster.Play();
        }
        else
        {
            rightThruster.Stop();
        }
    }



private void OnDestroy()
  {
    _lander.OnLeftThrusterOn -= Lander_OnLeftThrusterOn;
    _lander.OnMiddleThrusterOn -= Lander_OnMiddleThrusterOn;
    _lander.OnRightThrusterOn -= Lander_OnRightThrusterOn;
    _lander.OnLeftThrusterOff -= Lander_OnLeftThrusterOff;
    _lander.OnMiddleThrusterOff -= Lander_OnMiddleThrusterOff;
    _lander.OnRightThrusterOff -= Lander_OnRightThrusterOff;

  }






}
