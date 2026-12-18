using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 서버의 /tables/upgrade_specs에서 업그레이드 기획 값을 받아 UpgradeSpec 목록으로 바꾸는 클래스.
public class ServerUpgradeSpecSource
{
    private const string UpgradeSpecsPath = "/tables/upgrade_specs";

    // 받은 기획 값. 받기 전이나 실패하면 null이다.
    public IReadOnlyList<UpgradeSpec> Specs { get; private set; }

    public async UniTask<PlayerDataLoadStatus> LoadAsync(CancellationToken cancellationToken)
    {
        // 기획 값은 모두 같으므로 토큰 없이 받는다.
        ServerResponse response = await ServerApi.GetAsync(UpgradeSpecsPath, cancellationToken);
        if (!response.IsSuccess)
        {
            Debug.LogWarning($"업그레이드 기획 값을 받지 못했습니다. ({response.StatusCode})");
            return response.IsRetryable ? PlayerDataLoadStatus.RetryableFailure : PlayerDataLoadStatus.Failure;
        }

        // JSON을 DTO로 읽고 게임에서 쓰는 UpgradeSpec으로 바꾼다. 잘못된 값이면 다시 받아도 같으므로 실패로 끝낸다.
        UpgradeSpecTableDto table = JsonUtility.FromJson<UpgradeSpecTableDto>(response.Body) ?? new UpgradeSpecTableDto();
        if (!table.TryToSpecs(out List<UpgradeSpec> specs, out string error))
        {
            Debug.LogWarning($"업그레이드 기획 값을 읽지 못했습니다: {error}");
            return PlayerDataLoadStatus.Failure;
        }

        Specs = specs;
        return PlayerDataLoadStatus.Success;
    }
}
