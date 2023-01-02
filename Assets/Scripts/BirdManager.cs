using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BirdManager : MonoBehaviour
{
    private Bird _bird;

    [SerializeField] private Transform clown;

    [SerializeField] private float birdCreationRate;

    [SerializeField] private float birdTimeLife;
    // Start is called before the first frame update
    void Start()
    {
        _bird =  Instantiate(Resources.Load("Bird")) as Bird;
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private IEnumerator CreateBird()
    {
        yield return new WaitForSeconds(birdCreationRate);
        _bird.CreateBird(clown.position);
        StartCoroutine(KellBird());
        StartCoroutine(CreateBird());
    }

    private IEnumerator KellBird()
    {
        yield return new WaitForSeconds(birdTimeLife);
        _bird.StopActivity();
    }
}
