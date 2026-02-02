using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TransformUtility : MonoBehaviour
{
	[SerializeField]
	Vector3 lerpedLocalScaleMin = Vector3.zero;

	[SerializeField]
	Vector3 lerpedLocalScaleMax = Vector3.one;

	Transform _tr;

	Transform tr { get { if (_tr == null) _tr = transform; return _tr; } }

    public void SetParent(Transform parent) => tr.parent = parent;
	public void ClearParent() => tr.parent = null;
	public void MatchParentPositionAndRotation() => tr.SetPositionAndRotation(tr.parent.position, tr.parent.rotation);

    #region Position Methods

    public void SetPosition(Vector3 position) => tr.position = position;

	public void SetPosition(Transform transform) => SetPosition(transform.position);

	public void SetXPosition(float x) => SetPosition(new Vector3(x, tr.position.y, tr.position.z));

	public void SetXPosition(Transform transform) => SetXPosition(transform.position.x);

    public void SetYPosition(float y) => SetPosition(new Vector3(tr.position.x, y, tr.position.z));

    public void SetYPosition(Transform transform) => SetYPosition(transform.position.y);

    public void SetZPosition(float z) => SetPosition(new Vector3(tr.position.x, tr.position.y, z));

	public void SetZPosition(Transform transform) => SetZPosition(transform.position.z);

	public void AddToPosition(Vector3 position) => tr.position += position;

	public void AddToYPosition(float y) => tr.position += Vector3.up * y;

	public void AddToXPosition(float x) => tr.position += Vector3.right * x;

	public void AddToZPosition(float z) => tr.position += Vector3.forward * z;

	public void ResetPosition() => SetPosition(Vector3.zero);

    #endregion

    #region Rotation Methods

    public void SetRotation(Quaternion rotation) => tr.rotation = rotation;

	public void SetRotation(Vector3 rotation) => SetRotation(Quaternion.Euler(rotation));

	public void SetRotation(Transform transform) => SetRotation(transform.rotation);

	public void SetYRotation(float y) => SetRotation(Quaternion.Euler(tr.rotation.x, y, tr.rotation.z));

	public void SetYRotation(Transform transform) => SetYRotation(transform.rotation.eulerAngles.y);

	public void SetXRotation(float x) => SetRotation(Quaternion.Euler(x, tr.rotation.y, tr.rotation.z));

	public void SetXRotation(Transform transform) => SetXRotation(transform.rotation.eulerAngles.x);

	public void SetZRotation(float z) => SetRotation(Quaternion.Euler(tr.rotation.x, tr.rotation.y, z));

	public void SetZRotation(Transform transform) => SetZRotation(transform.rotation.eulerAngles.z);

	public void ResetRotation() => SetRotation(Quaternion.identity);

    #endregion

    #region Scale Methods

    public void SetLocalScale(Vector3 scale) => tr.localScale = scale;

	public void SetLocalScale(Transform transform) => SetLocalScale(transform.localScale);

    public void SetLocalScale(float scale) => tr.localScale = Vector3.one * scale;

    public void SetLocalXScale(float x) => tr.localScale = new Vector3(x, tr.localScale.y, tr.localScale.z);

	public void SetLocalXScale(Transform transform) => SetLocalXScale(transform.localScale.x);

	public void SetLocalYScale(float y) => tr.localScale = new Vector3(tr.localScale.x, y, tr.localScale.z);

	public void SetLocalYScale(Transform transform) => SetLocalYScale(transform.localScale.y);

	public void SetLocalZScale(float z) => tr.localScale = new Vector3(tr.localScale.x, tr.localScale.y, z);
		
	public void SetLocalZScale(Transform transform) => SetLocalZScale(transform.localScale.z);

	public void LerpLocalScale(float t) => tr.localScale = Vector3.Lerp(lerpedLocalScaleMin, lerpedLocalScaleMax, t);

    #endregion
}