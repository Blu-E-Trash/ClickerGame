using System;

// 서버 GET /calc/{op}의 응답 JSON({"a":..,"b":..,"op":..,"result":..})을 담는 그릇. 이름이 JSON 키와 같아야 JsonUtility가 채운다.
[Serializable]
public class CalculateResponse
{
    public double a;
    public double b;
    public string op;
    public double result;
}
