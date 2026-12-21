using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// 오래 걸리는 일을 동기와 코루틴으로 기다려 보고, 화면이 멈추는지 보는 연습 스크립트.
public class TaskTest : MonoBehaviour
{
    // 계속 돌릴 네모. 화면이 멈추면 네모도 멈춘다.
    [SerializeField] private Transform _cube;

    // 체크하면 34.1의 동기 방식, 끄면 34.2의 코루틴 방식으로 기다린다.
    [SerializeField] private bool _useSync = true;

    private void Start()
    {
        Debug.Log("카페에 오신 것을 환영합니다.");
    }

    private void Update()
    {
        // 네모를 계속 돌린다.
        _cube.Rotate(new Vector3(0, 0, 90f * Time.deltaTime));

        // 화면을 클릭(또는 터치)했다 뗀 프레임에만 주문을 받는다.
        if (Pointer.current == null || !Pointer.current.press.wasReleasedThisFrame)
        {
            return;
        }

        if (_useSync)
        {
            // 동기: 커피가 다 나올 때까지 이 줄에서 기다린다.
            long sum = MakeCoffee();
            Debug.Log($"커피가 나왔습니다! {sum}");
            return;
        }

        Debug.Log("1. 주문을 받았습니다.");

        // 코루틴: 커피를 맡겨 두고 바로 다음 줄로 간다.
        StartCoroutine(MakeCoffeeCoroutine());

        Debug.Log("3. 다음 손님을 받습니다.");
    }

    // 시간이 오래 걸리는 일. 10억 번 더한다.
    private long MakeCoffee()
    {
        long sum = 0;

        for (long i = 0; i < 1_000_000_000; i++)
        {
            sum += i;
        }

        return sum;
    }

    // 커피가 나올 때까지 2초 기다린다. 기다리는 동안에도 다른 프레임이 돈다.
    private IEnumerator MakeCoffeeCoroutine()
    {
        yield return new WaitForSeconds(2f);
        Debug.Log("2. 커피가 완성됐습니다!");
    }
}
