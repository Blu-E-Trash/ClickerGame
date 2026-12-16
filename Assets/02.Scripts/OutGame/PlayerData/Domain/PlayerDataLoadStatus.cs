// 진행 데이터를 서버에서 불러온 결과.
public enum PlayerDataLoadStatus
{
    // 불러왔다.
    Success,

    // 서버에 닿지 못했거나 서버에 문제가 있다. 잠시 뒤 다시 해 볼 수 있다.
    RetryableFailure,

    // 서버가 거절했거나 받은 데이터를 읽지 못했다. 다시 해도 같다.
    Failure,
}
