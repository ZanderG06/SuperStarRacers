using UnityEngine;

public class ServiceHub : MonoBehaviour
{
    public static ServiceHub Instance { get; private set; }

    [Header("System References")]
    [SerializeField] private CarProgress carProgress;
    [SerializeField] private PointSystem pointSystem;
    [SerializeField] private UIManager uiManager;

    public PointSystem PointSystem => pointSystem;
    public CarProgress CarProgress => carProgress;
    public UIManager UIManager => uiManager;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(this);
        else Instance = this;
    }
}