using System.Collections.Concurrent;

namespace SMS3.Components.Shared;

public interface IRecordLockLeaseCoordinator
{
    Task OnLockAcquiredAsync(
        string ownerToken,
        string lockKey,
        string? userCode,
        Func<string, bool, string, Task> publishAsync,
        string action);

    Task OnLockReleasedAsync(
        string ownerToken,
        string lockKey,
        string? userCode,
        Func<string, bool, string, Task> publishAsync,
        string action);

    IReadOnlyCollection<string> GetOwnedLockKeys();

    bool TryGetOwnerToken(string lockKey, out string? ownerToken);

    Task ReleaseOwnedLocksAsync(
        string? userCode,
        Func<string, bool, string, Task> publishAsync,
        string action);

    Task ReleaseOwnedLocksByPrefixAsync(
        string lockKeyPrefix,
        string? userCode,
        Func<string, bool, string, Task> publishAsync,
        string action);

    Task ForceReleaseLockAsync(
        string lockKey,
        Func<string, bool, string, Task> publishAsync,
        string action);

    void StopHeartbeat(string ownerToken);
}

public sealed class RecordLockLeaseCoordinator : IRecordLockLeaseCoordinator, IDisposable
{
    private readonly ConcurrentDictionary<string, string> _ownedLockByOwnerToken = new(StringComparer.OrdinalIgnoreCase);

    public async Task OnLockAcquiredAsync(
        string ownerToken,
        string lockKey,
        string? userCode,
        Func<string, bool, string, Task> publishAsync,
        string action)
    {
        if (string.IsNullOrWhiteSpace(lockKey))
        {
            return;
        }

        var previousOwnerTokens = _ownedLockByOwnerToken
            .Where(x => string.Equals(x.Value, lockKey, StringComparison.OrdinalIgnoreCase)
                && !string.Equals(x.Key, ownerToken, StringComparison.OrdinalIgnoreCase))
            .Select(x => x.Key)
            .ToArray();

        foreach (var previousOwnerToken in previousOwnerTokens)
        {
            _ownedLockByOwnerToken.TryRemove(previousOwnerToken, out _);
        }

        _ownedLockByOwnerToken[ownerToken] = lockKey;
        RecordLockStateStore.SetLocked(lockKey, userCode, DateTime.UtcNow);
        await publishAsync(lockKey, true, action);
    }

    public async Task OnLockReleasedAsync(
        string ownerToken,
        string lockKey,
        string? userCode,
        Func<string, bool, string, Task> publishAsync,
        string action)
    {
        if (string.IsNullOrWhiteSpace(lockKey))
        {
            return;
        }

        if (!_ownedLockByOwnerToken.TryGetValue(ownerToken, out var ownedLockKey)
            || !string.Equals(ownedLockKey, lockKey, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        _ownedLockByOwnerToken.TryRemove(ownerToken, out _);
        RecordLockStateStore.SetReleased(lockKey);
        await publishAsync(lockKey, false, action);
    }

    public IReadOnlyCollection<string> GetOwnedLockKeys()
    {
        return _ownedLockByOwnerToken.Values
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    public bool TryGetOwnerToken(string lockKey, out string? ownerToken)
    {
        ownerToken = _ownedLockByOwnerToken
            .FirstOrDefault(x => string.Equals(x.Value, lockKey, StringComparison.OrdinalIgnoreCase))
            .Key;

        return !string.IsNullOrWhiteSpace(ownerToken);
    }

    public async Task ReleaseOwnedLocksAsync(
        string? userCode,
        Func<string, bool, string, Task> publishAsync,
        string action)
    {
        var ownershipSnapshot = _ownedLockByOwnerToken.ToArray();
        if (ownershipSnapshot.Length == 0)
        {
            return;
        }

        foreach (var ownerToken in ownershipSnapshot.Select(x => x.Key).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            _ownedLockByOwnerToken.TryRemove(ownerToken, out _);
        }

        var lockKeys = ownershipSnapshot
            .Select(x => x.Value)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        foreach (var lockKey in lockKeys)
        {
            RecordLockStateStore.SetReleased(lockKey);
            await publishAsync(lockKey, false, action);
        }
    }

    public async Task ReleaseOwnedLocksByPrefixAsync(
        string lockKeyPrefix,
        string? userCode,
        Func<string, bool, string, Task> publishAsync,
        string action)
    {
        if (string.IsNullOrWhiteSpace(lockKeyPrefix))
        {
            return;
        }

        var ownershipSnapshot = _ownedLockByOwnerToken
            .Where(x => x.Value.StartsWith(lockKeyPrefix, StringComparison.OrdinalIgnoreCase))
            .ToArray();

        foreach (var ownerToken in ownershipSnapshot.Select(x => x.Key).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            _ownedLockByOwnerToken.TryRemove(ownerToken, out _);
        }

        foreach (var lockKey in ownershipSnapshot
            .Select(x => x.Value)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.OrdinalIgnoreCase))
        {
            RecordLockStateStore.SetReleased(lockKey);
            await publishAsync(lockKey, false, action);
        }
    }

    public async Task ForceReleaseLockAsync(
        string lockKey,
        Func<string, bool, string, Task> publishAsync,
        string action)
    {
        if (string.IsNullOrWhiteSpace(lockKey))
        {
            return;
        }

        var ownerTokens = _ownedLockByOwnerToken
            .Where(x => string.Equals(x.Value, lockKey, StringComparison.OrdinalIgnoreCase))
            .Select(x => x.Key)
            .ToArray();

        foreach (var ownerToken in ownerTokens)
        {
            _ownedLockByOwnerToken.TryRemove(ownerToken, out _);
        }

        RecordLockStateStore.SetReleased(lockKey);
        await publishAsync(lockKey, false, action);
    }

    public void StopHeartbeat(string ownerToken)
    {
        // Retained for source compatibility with existing page disposal paths.
    }

    public void Dispose()
    {
        var ownedLockKeys = _ownedLockByOwnerToken.Values
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        _ownedLockByOwnerToken.Clear();

        foreach (var lockKey in ownedLockKeys)
        {
            RecordLockStateStore.SetReleased(lockKey);
        }
    }
}
