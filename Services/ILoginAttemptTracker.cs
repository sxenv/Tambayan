namespace Tambayan.Services;

// Slows down password guessing: too many wrong logins = a short lock.
public interface ILoginAttemptTracker
{
    bool IsLockedOut(string key, out TimeSpan retryAfter);

    // Records a failed login. Returns how many tries are left before the lock starts.
    int RegisterFailure(string key);

    void Reset(string key);
}
