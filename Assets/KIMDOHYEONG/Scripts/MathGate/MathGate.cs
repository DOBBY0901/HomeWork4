using UnityEngine;
using TMPro;

public class MathGate : MonoBehaviour
{
    public enum GateType
    {
        Add,        // +
        Subtract,   // -
        Multiply,   // x
        Divide      // /
    }

    [Header("Gate Settings")]
    [SerializeField] private GateType gateType;
    [SerializeField] private int value = 1;

    [Header("Move Settings")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float destroyZ = 10f;

    [Header("UI")]
    [SerializeField] private TMP_Text gateText;

    private bool isUsed = false;

    private void Start()
    {
        UpdateGateText();
    }

    private void Update()
    {
        // 플레이어 쪽으로 이동
        transform.position += Vector3.forward * moveSpeed * Time.deltaTime;

        // 화면 뒤로 지나가면 제거
        if (transform.position.z >= destroyZ)
        {
            Destroy(gameObject);
        }
    }

    // 스포너에서 게이트 타입과 값을 설정할 때 호출
    public void Init(GateType type, int gateValue)
    {
        gateType = type;
        value = gateValue;
        UpdateGateText();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isUsed) return;
        if (!other.CompareTag("Player")) return;

        AllyFormationManager allyManager =
            other.GetComponent<AllyFormationManager>();

        if (allyManager == null)
        {
            allyManager =
                other.GetComponentInParent<AllyFormationManager>();
        }

        if (allyManager == null) return;

        isUsed = true;

        ApplyGateEffect(allyManager);

        Destroy(gameObject);
    }

    private void ApplyGateEffect(AllyFormationManager allyManager)
    {
        int current = allyManager.AllyCount;
        int result = current;

        switch (gateType)
        {
            case GateType.Add:
                result = current + value;
                break;

            case GateType.Subtract:
                result = current - value;
                break;

            case GateType.Multiply:
                result = current * value;
                break;

            case GateType.Divide:
                if (value > 0)
                {
                    result = current / value;
                }
                break;
        }

        allyManager.SetAllyCount(result);
    }

    private void UpdateGateText()
    {
        if (gateText == null) return;

        gateText.text = GetSymbol() + value.ToString();
    }

    private string GetSymbol()
    {
        switch (gateType)
        {
            case GateType.Add:
                return "+";

            case GateType.Subtract:
                return "-";

            case GateType.Multiply:
                return "x";

            case GateType.Divide:
                return "/";

            default:
                return "";
        }
    }
}