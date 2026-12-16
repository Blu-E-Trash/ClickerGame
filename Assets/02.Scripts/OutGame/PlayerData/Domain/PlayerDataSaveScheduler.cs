using System;

// 진행 데이터를 언제 서버에 저장할지 정하는 규칙. 시간은 밖에서 받아 Unity 없이 테스트한다.
// - 중요한 변경(젬, 업그레이드)은 바로 저장한다.
// - 그 밖의 변경(골드)은 마지막 변경 후 debounce초가 지나거나, 저장하지 않은 첫 변경 후 maxWait초가 지나면 저장한다.
// - 바뀐 값이 없으면 저장하지 않는다. 저장에 실패하면 retryDelay초 뒤에 다시 저장한다.
public class PlayerDataSaveScheduler
{
    private readonly float _debounceSeconds;
    private readonly float _maxWaitSeconds;
    private readonly float _retryDelaySeconds;

    private bool _isImportant;
    private bool _changedWhileSaving;
    private float _firstChangeTime;
    private float _lastChangeTime;
    private float _changedWhileSavingTime;
    private float _retryAfterTime;

    // 저장하지 않은 변경이 있는지.
    public bool IsDirty { get; private set; }

    // 저장 요청을 보내고 답을 기다리는 중인지.
    public bool IsSaving { get; private set; }

    public PlayerDataSaveScheduler(float debounceSeconds, float maxWaitSeconds, float retryDelaySeconds)
    {
        // 음수 시간은 받지 않는다.
        if (debounceSeconds < 0 || maxWaitSeconds < 0 || retryDelaySeconds < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(debounceSeconds), "저장 시간 값은 0 이상이어야 합니다.");
        }

        _debounceSeconds = debounceSeconds;
        _maxWaitSeconds = maxWaitSeconds;
        _retryDelaySeconds = retryDelaySeconds;
    }

    // 값이 바뀌었음을 알린다. isImportant면 다음 확인 때 바로 저장한다.
    public void MarkChanged(float now, bool isImportant)
    {
        _lastChangeTime = now;
        _isImportant |= isImportant;

        // 저장 중에 바뀌면, 이번 저장이 끝난 뒤 다시 저장해야 하므로 따로 적어 둔다.
        if (IsSaving)
        {
            if (!_changedWhileSaving)
            {
                _changedWhileSaving = true;
                _changedWhileSavingTime = now;
            }

            return;
        }

        // 저장하지 않은 첫 변경이면 그 시각을 적는다.
        if (!IsDirty)
        {
            IsDirty = true;
            _firstChangeTime = now;
        }
    }

    // 지금 저장 요청을 보내야 하는지 돌려준다.
    public bool ShouldSave(float now)
    {
        // 바뀐 값이 없거나 이미 보내는 중이면 보내지 않는다.
        if (!IsDirty || IsSaving)
        {
            return false;
        }

        // 중요한 변경은 바로 보낸다.
        if (_isImportant)
        {
            return true;
        }

        // 저장에 실패했으면 잠시 기다린다.
        if (now < _retryAfterTime)
        {
            return false;
        }

        // 마지막 변경 후 debounce초가 지났거나, 첫 변경 후 maxWait초가 지났으면 보낸다.
        return now - _lastChangeTime >= _debounceSeconds || now - _firstChangeTime >= _maxWaitSeconds;
    }

    // 저장 요청을 보내기 시작했음을 알린다.
    public void BeginSave()
    {
        IsSaving = true;
        _isImportant = false;
        _changedWhileSaving = false;
    }

    // 저장이 끝났음을 알린다.
    public void EndSave(bool isSuccess, float now)
    {
        IsSaving = false;

        // 실패하면 바뀐 값이 그대로 남아 있으므로, 잠시 뒤 다시 보낸다.
        if (!isSuccess)
        {
            _retryAfterTime = now + _retryDelaySeconds;
            _changedWhileSaving = false;
            return;
        }

        // 저장하는 동안 바뀐 값이 있으면 그때부터 다시 센다. 없으면 깨끗하다.
        IsDirty = _changedWhileSaving;
        _firstChangeTime = _changedWhileSavingTime;
        _changedWhileSaving = false;
    }
}
