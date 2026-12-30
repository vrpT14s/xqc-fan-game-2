using System;
using UnityEngine;
using System.Collections;
using UnityEditor.Rendering;

public class DoorInteractable : MonoBehaviour, IInteractable
{
  public bool locked = false;

  public bool lockable = true;
  public bool closing = false;
  public float openAngle = 5f;
  public float openSpeed = 2f;
  private Quaternion _closedRotation;
  private Quaternion _openRotation;
  //private Coroutine _currentCoroutine;

  public float percentage_open = 0.0f;

  // Start is called once before the first execution of Update after the MonoBehaviour is created
  void Start()
  {
    _closedRotation = transform.rotation;
    _openRotation = Quaternion.Euler(transform.eulerAngles + new Vector3(0, openAngle, 0));
  }

  // Update is called once per frame
  void Update()
  {
    if (locked)
      transform.rotation = _closedRotation;
    else //in the open state
      if (lockable && Mathf.Abs(transform.rotation.eulerAngles.y - _closedRotation.eulerAngles.y) < 0.01f)
        locked = true;
  }
      private IEnumerator StartTimer(float duration, Action onComplete)
    {
        yield return new WaitForSeconds(duration);
        onComplete?.Invoke();
    }

  public void Interact()
  {
    if (locked)
    {
      locked = false;
      lockable = false;
      StartCoroutine(StartTimer(3f, () =>
        {
          Debug.Log("Timer finished! Running callback.");
          lockable = true;
        }));

    }

    Rigidbody rb = GetComponent<Rigidbody>();
    float direction = Mathf.Sign(Mathf.DeltaAngle(_openRotation.eulerAngles.y, _closedRotation.eulerAngles.y));
    if (!locked)
      direction *= -1;
    rb.AddTorque(direction * openSpeed * Vector3.up, ForceMode.Impulse);
  }
  public void OnHover() { }
  public void OnHoverExit() { }
}
