using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class AllyFormationManager : MonoBehaviour
{
    [Header("Ally Count")]
    [SerializeField] private int allyCount = 1;          // 실제 아군 수
    [SerializeField] private int maxVisibleAlly = 25;    // 화면에 보일 최대 아군 수

    [Header("Ally Prefab")]
    [SerializeField] private GameObject allyPrefab;      // 생성할 아군 프리팹

    [Header("Formation")]
    [SerializeField] private float spacing = 1.1f;       // 아군 간격
    [SerializeField] private int unitsPerRow = 5;        // 한 줄에 배치할 수

    [Header("UI")]
    [SerializeField] private TMP_Text allyCountText;     // 아군 수 UI

    private readonly List<GameObject> visibleAllies = new List<GameObject>();

    public int AllyCount => allyCount;                   // 실제 아군 수
    public int ProjectileCount => allyCount;             // 나중에 발사체 개수로 사용

    private void Start()
    {
        RefreshAllies();
    }

    // 아군 수를 직접 설정
    public void SetAllyCount(int newCount)
    {
        // 최소 1명 보장
        allyCount = Mathf.Max(1, newCount);

        RefreshAllies();
    }
    // 아군 수 증가
    public void AddAlly(int amount)
    {
        SetAllyCount(allyCount + amount);
    }
    // 아군 수 감소
    public void RemoveAlly(int amount)
    {
        SetAllyCount(allyCount - amount);
    }

    // 현재 아군 수에 맞게 보이는 아군 갱신
    private void RefreshAllies()
    {
        int visibleCount = Mathf.Min(allyCount, maxVisibleAlly);

        while (visibleAllies.Count < visibleCount)
        {
            GameObject ally = Instantiate(allyPrefab, transform);
            visibleAllies.Add(ally);
        }

        while (visibleAllies.Count > visibleCount)
        {
            int lastIndex = visibleAllies.Count - 1;
            Destroy(visibleAllies[lastIndex]);
            visibleAllies.RemoveAt(lastIndex);
        }

        UpdateFormation();
        UpdateUI();
    }

    // 5x5 형태로 배치
    private void UpdateFormation()
    {
        for (int i = 0; i < visibleAllies.Count; i++)
        {
            int row = i / unitsPerRow;
            int col = i % unitsPerRow;

            float x = (col - (unitsPerRow - 1) * 0.5f) * spacing;
            float z = -row * spacing;

            visibleAllies[i].transform.localPosition = new Vector3(x, 0f, z);
            visibleAllies[i].transform.localRotation = Quaternion.identity;
        }
    }

    // UI 갱신
    private void UpdateUI()
    {
        if (allyCountText == null) return;

        allyCountText.text = "Units : " + allyCount;
    }
}