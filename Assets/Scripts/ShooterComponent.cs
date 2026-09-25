using System.Collections;
using UnityEngine;

public class ShooterComponent : MonoBehaviour
{
    [SerializeField] GameObject _prefabProjectile;
    [SerializeField] GameObject _target;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TryFire();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void TryFire()
    {
        StartCoroutine(Fire());

        IEnumerator Fire()
        {
            GameObject d = Instantiate(_prefabProjectile, transform.position + transform.forward, Quaternion.LookRotation(Vector3.RotateTowards(transform.forward, (_target.transform.position + _target.transform.up) - (transform.position + transform.forward), 360f, 0.0f)));
            Destroy(d, 5f);
            yield return new WaitForSeconds(1f);
            StartCoroutine(Fire());
        }
    }
}
