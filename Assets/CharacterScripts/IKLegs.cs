using UnityEngine;

public class IKLegs : MonoBehaviour
{
    [SerializeField] private GameObject Hip;
    [SerializeField] private GameObject InnerUpper;
    [SerializeField] private GameObject InnerLower;
    [SerializeField] private GameObject InnerAnkle;
    [SerializeField] private GameObject OuterUpper;
    [SerializeField] private GameObject OuterLower;
    [SerializeField] private GameObject OuterAnkle;

    private IKSolver InnerLeg = new IKSolver(0.5f, 0.5f, false);
    private IKSolver OuterLeg = new IKSolver(0.5f, 0.5f, false);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        OuterLeg.Solve(Hip.transform.position, OuterAnkle.transform.position, OuterUpper.transform, OuterLower.transform);
        InnerLeg.Solve(Hip.transform.position, InnerAnkle.transform.position, InnerUpper.transform, InnerLower.transform);
    }
}
