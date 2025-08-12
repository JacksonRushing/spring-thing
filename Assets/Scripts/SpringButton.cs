using UnityEngine;

[RequireComponent(typeof(Spring))]
public class SpringButton : MonoBehaviour
{
    public GameObject button;
    public GameObject buttonHolder;

    [SerializeField] private Spring spring;

    void Start()
    {
        spring = GetComponent<Spring>();
    }


}
