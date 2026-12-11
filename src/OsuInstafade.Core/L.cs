namespace OsuInstafade.Core;

public enum AppLanguage { Korean, English }

/// <summary>화면에 보이는 문구의 언어. L.T("한국어", "English") 처럼 두 언어를 나란히 적는다.</summary>
public static class L
{
    private static volatile AppLanguage _current = AppLanguage.Korean;

    public static AppLanguage Current
    {
        get => _current;
        set => _current = value;
    }

    /// <summary>지금 고른 언어의 문구를 돌려준다.</summary>
    public static string T(string korean, string english) => _current == AppLanguage.Korean ? korean : english;
}
