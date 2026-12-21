using System.Collections.Generic;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using Supabase;
using Supabase.Postgrest.Models;

// 게임 서버를 거치지 않고 Supabase에 바로 접속해 테이블을 읽는 정적 클래스(2-Tier).
// 공개 키로 접속하므로, 읽는 테이블은 RLS로 「누구나 읽기만」 열어 두어야 한다.
public static class SupabaseApi
{
    // Unity 프로젝트 폴더(Assets와 같은 자리)의 .env. 빌드에는 들어가지 않으므로 에디터에서만 동작한다.
    private const string EnvPath = ".env";

    // 한 번 만든 클라이언트를 다시 쓴다.
    private static Client _client;

    // 테이블의 모든 행을 받는다. T는 테이블의 한 행과 짝지은 클래스다.
    public static async UniTask<List<T>> GetAllAsync<T>()
        where T : BaseModel, new()
    {
        Client client = await ConnectAsync();
        Supabase.Postgrest.Responses.ModeledResponse<T> response = await client.From<T>().Get();
        return response.Models;
    }

    private static async UniTask<Client> ConnectAsync()
    {
        if (_client != null)
        {
            return _client;
        }

        // .env가 없으면 어디에 두어야 하는지 알린다.
        if (!File.Exists(EnvPath))
        {
            throw new FileNotFoundException("Unity 프로젝트 폴더(Assets와 같은 자리)에 .env가 없습니다. 서버 프로젝트의 .env를 복사해 주세요.", EnvPath);
        }

        // .env의 「이름=값」 줄을 딕셔너리로 읽는다.
        Dictionary<string, string> env = File.ReadLines(EnvPath)
            .Select(line => line.Split(new[] { '=' }, 2))
            .Where(pair => pair.Length == 2)
            .ToDictionary(pair => pair[0].Trim(), pair => pair[1].Trim());

        // 주소와 공개 키로 접속한다.
        Client client = new Client(env["SUPABASE_URL"], env["SUPABASE_PUBLISHABLE_KEY"]);
        await client.InitializeAsync();
        _client = client;
        return client;
    }
}
