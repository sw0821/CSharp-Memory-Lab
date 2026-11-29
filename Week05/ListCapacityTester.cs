using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Profiling;

public class ListCapacityTester : MonoBehaviour
{
    private const int DATA_COUNT = 1000;

    // [실험 3용] 클래스 멤버로 미리 1,000칸짜리 리스트를 딱 한 번만 만들어 둠 (실무 표준)
    private List<int> reusableList = new List<int>(DATA_COUNT);

    void Update()
    {
        // [실험 1] 최악: 초기 용량(Capacity) 없이 생성 -> 9번이나 2배씩 이사 가며 옛날 배열을 GC로 버림
        Profiler.BeginSample("01_Bad_NoCapacity");
        List<int> badList = new List<int>();
        for (int i = 0; i < DATA_COUNT; i++)
        {
            badList.Add(i);
        }
        Profiler.EndSample();

        // [실험 2] 개선: 초기 용량(1000)을 미리 예약 -> 이사 비용 0 (단, List 자체 생성 비용은 1번 발생)
        Profiler.BeginSample("02_Better_WithCapacity");
        List<int> betterList = new List<int>(DATA_COUNT);
        for (int i = 0; i < DATA_COUNT; i++)
        {
            betterList.Add(i);
        }
        Profiler.EndSample();

        // [실험 3] 최상: 미리 만들어 둔 리스트를 Clear()해서 재사용 -> GC 완벽한 0 Byte
        Profiler.BeginSample("03_Best_ClearAndReuse");
        reusableList.Clear(); // 주의: Clear()는 데이터 개수(Count)만 0으로 만들 뿐, 1000칸짜리 방(Capacity)은 그대로 유지함
        for (int i = 0; i < DATA_COUNT; i++)
        {
            reusableList.Add(i);
        }
        Profiler.EndSample();
    }
}