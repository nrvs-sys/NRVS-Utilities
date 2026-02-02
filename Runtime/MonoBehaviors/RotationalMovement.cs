using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class RotationalMovement : MonoBehaviour
{
    public Vector3 rotationRate;

    void Update() => transform.Rotate(rotationRate * Time.deltaTime);

    public void SetRotationRate(Vector3 newRotationRate) => rotationRate = newRotationRate;
    public void SetRotationRate(float newRotationRate) => rotationRate = new Vector3(newRotationRate, newRotationRate, newRotationRate);
    public void SetRotationRate(float newRotationRateX, float newRotationRateY, float newRotationRateZ) => rotationRate = new Vector3(newRotationRateX, newRotationRateY, newRotationRateZ);

    public void SetRotationRateX(float newRotationRateX) => rotationRate = new Vector3(newRotationRateX, rotationRate.y, rotationRate.z);
    public void SetRotationRateY(float newRotationRateY) => rotationRate = new Vector3(rotationRate.x, newRotationRateY, rotationRate.z);
    public void SetRotationRateZ(float newRotationRateZ) => rotationRate = new Vector3(rotationRate.x, rotationRate.y, newRotationRateZ);
}
