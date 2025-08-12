using UnityEngine;

[RequireComponent(typeof(Spring))]
public class SpringExample : MonoBehaviour
{
    public GameObject endObject;
    [SerializeField] private Spring spring;

    void Start()
    {
        spring = GetComponent<Spring>();
    }

    void Update()
    {
        endObject.transform.localPosition = new Vector3(spring.position, 0, 0);
    }
}
