using System.Globalization;
using System.IO;
using OsuInstafade.Core;

namespace OsuInstafade.App;

/// <summary>고른 언어를 저장하고, 다음 실행 때 다시 불러온다.</summary>
internal static class LanguageSetting
{
    private static string FilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "osu-Instafade-by-LTH", "language.txt");

    /// <summary>저장된 언어 → 없으면 Windows 표시 언어(한국어면 한국어, 그 밖에는 영어)</summary>
    public static AppLanguage Load()
    {
        string? code = Environment.GetEnvironmentVariable("INSTAFADE_LANG"); // 개발용
        if (string.IsNullOrEmpty(code))
        {
            try { if (File.Exists(FilePath)) code = File.ReadAllText(FilePath).Trim(); }
            catch { /* 못 읽으면 Windows 언어를 따름 */ }
        }
        if (code is not ("ko" or "en")) code = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        return code == "ko" ? AppLanguage.Korean : AppLanguage.English;
    }

    public static void Save(AppLanguage language)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, language == AppLanguage.Korean ? "ko" : "en");
        }
        catch { /* 저장하지 못해도 이번 실행에는 적용됨 */ }
    }
}
