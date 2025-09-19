using UnityEngine;

public class Enemy : MonoBehaviour
{
    private Vector3 _directionOfTravel;
    private float _speed = 3f;

    private void Update()
    {
        transform.position += _directionOfTravel * _speed * Time.deltaTime;
        transform.rotation = Quaternion.LookRotation(_directionOfTravel);
    }

    public void Init(Vector3 direction)
    {
        _directionOfTravel = direction;
    }
}
