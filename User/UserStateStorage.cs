public static class UserStateStorage
{
    private static readonly Dictionary<long, UserState> _userStates = new Dictionary<long, UserState>();

    public static UserState GetUserState(long userId)
    {
        if (!_userStates.ContainsKey(userId))
        {
            _userStates[userId] = new UserState();
        }
        return _userStates[userId];
    }
}
