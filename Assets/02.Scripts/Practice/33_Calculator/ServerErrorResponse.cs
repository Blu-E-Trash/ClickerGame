using System;

// 서버가 실패로 답할 때의 JSON({"detail":"이유"})을 담는 그릇. FastAPI의 HTTPException이 이 모양으로 보낸다.
[Serializable]
public class ServerErrorResponse
{
    public string detail;
}
