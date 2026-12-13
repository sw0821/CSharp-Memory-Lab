using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Profiling;

public class QueueLinkedListTester : MonoBehaviour
{
    private const int SHIFT_COUNT = 5000;
    private const int NODE_TEST_COUNT = 500;

    private List<int> listBuffer = new List<int>(SHIFT_COUNT);
    private Queue<int> queueBuffer = new Queue<int>(SHIFT_COUNT);
    private LinkedList<int> linkedListBuffer = new LinkedList<int>();

    void Update()
    {
        // [실험 1] List 맨 앞 삭제 (RemoveAt(0)): 매번 뒤의 데이터를 한 칸씩 당기는 O(N) 복사 발생
        Profiler.BeginSample("01_Bad_List_RemoveAt0_ON");
        listBuffer.Clear();
        for (int i = 0; i < SHIFT_COUNT; i++) listBuffer.Add(i);
        for (int i = 0; i < 500; i++) listBuffer.RemoveAt(0); // 앞쪽 500개 제거
        Profiler.EndSample();

        // [실험 2] Queue 맨 앞 삭제 (Dequeue): 원형 배열 포인터만 이동하는 O(1) 초고속 + Zero-GC
        Profiler.BeginSample("02_Good_Queue_Dequeue_O1");
        queueBuffer.Clear();
        for (int i = 0; i < SHIFT_COUNT; i++) queueBuffer.Enqueue(i);
        for (int i = 0; i < 500; i++) queueBuffer.Dequeue(); // 앞쪽 500개 제거
        Profiler.EndSample();

        // [실험 3] LinkedList 삽입/삭제: O(1)이지만 AddLast()마다 LinkedListNode 클래스가 힙에 할당(GC 폭발)
        Profiler.BeginSample("03_Bad_LinkedList_NodeGC");
        for (int i = 0; i < NODE_TEST_COUNT; i++) linkedListBuffer.AddLast(i);
        for (int i = 0; i < NODE_TEST_COUNT; i++) linkedListBuffer.RemoveFirst();
        Profiler.EndSample();

        // [실험 4] Queue 삽입/삭제 (재사용): 미리 확보한 배열 버퍼를 재사용하므로 GC 완벽한 0 Byte
        Profiler.BeginSample("04_Good_Queue_ZeroGC");
        queueBuffer.Clear();
        for (int i = 0; i < NODE_TEST_COUNT; i++) queueBuffer.Enqueue(i);
        for (int i = 0; i < NODE_TEST_COUNT; i++) queueBuffer.Dequeue();
        Profiler.EndSample();
    }
}