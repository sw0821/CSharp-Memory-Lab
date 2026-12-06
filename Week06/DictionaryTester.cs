using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Profiling;

// 나쁜 구조체 Key: IEquatable<T>를 구현하지 않음 -> Dictionary 비교 시 object.Equals()가 호출되며 박싱(GC) 발생
public struct BadGridKey
{
    public int x;
    public int y;
    public BadGridKey(int x, int y) { this.x = x; this.y = y; }
}

// 좋은 구조체 Key: IEquatable<T> 구현 + GetHashCode 재정의 -> 박싱 없이 0 Byte로 초고속 비교
public struct GoodGridKey : IEquatable<GoodGridKey>
{
    public int x;
    public int y;
    public GoodGridKey(int x, int y) { this.x = x; this.y = y; }

    public bool Equals(GoodGridKey other) => x == other.x && y == other.y;
    public override bool Equals(object obj) => obj is GoodGridKey other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(x, y);
}

public class DictionaryTester : MonoBehaviour
{
    private const int DATA_COUNT = 10000;
    private const int SEARCH_COUNT = 500;

    private List<int> itemList = new List<int>(DATA_COUNT);
    private Dictionary<int, int> itemDict = new Dictionary<int, int>(DATA_COUNT);

    private Dictionary<BadGridKey, int> badStructDict = new Dictionary<BadGridKey, int>(100);
    private Dictionary<GoodGridKey, int> goodStructDict = new Dictionary<GoodGridKey, int>(100);

    void Start()
    {
        for (int i = 0; i < DATA_COUNT; i++)
        {
            itemList.Add(i);
            itemDict.Add(i, i);
        }

        for (int i = 0; i < 100; i++)
        {
            badStructDict.Add(new BadGridKey(i, i), i);
            goodStructDict.Add(new GoodGridKey(i, i), i);
        }
    }

    void Update()
    {
        int targetId = DATA_COUNT - 1; // 최악의 경우(맨 끝에 있는 데이터 탐색)

        // [실험 1] CPU 속도 대결: List 선형 탐색 O(N) vs Dictionary 해시 탐색 O(1)
        Profiler.BeginSample("01_List_LinearSearch_ON");
        for (int i = 0; i < SEARCH_COUNT; i++)
        {
            bool found = itemList.Contains(targetId);
        }
        Profiler.EndSample();

        Profiler.BeginSample("02_Dict_HashSearch_O1");
        for (int i = 0; i < SEARCH_COUNT; i++)
        {
            itemDict.TryGetValue(targetId, out int val);
        }
        Profiler.EndSample();

        // [실험 2] GC 박싱 대결: IEquatable 없는 struct Key vs 구현된 struct Key
        BadGridKey badKey = new BadGridKey(50, 50);
        Profiler.BeginSample("03_Bad_StructKey_Boxing");
        for (int i = 0; i < SEARCH_COUNT; i++)
        {
            badStructDict.TryGetValue(badKey, out int val);
        }
        Profiler.EndSample();

        GoodGridKey goodKey = new GoodGridKey(50, 50);
        Profiler.BeginSample("04_Good_StructKey_ZeroGC");
        for (int i = 0; i < SEARCH_COUNT; i++)
        {
            goodStructDict.TryGetValue(goodKey, out int val);
        }
        Profiler.EndSample();
    }
}