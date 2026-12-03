using System.Runtime.InteropServices;

namespace Strongthium.WordLink.Tools;

/// <summary>
/// Windows' own spell checker (the Spell Checking API, in Windows 8 and later), to keep the suggestions to dictionary
/// words: written in lower case, names of places and people ("norfolk") and abbreviations count as misspelled.
/// </summary>
internal sealed class SpellCheck
{
    private readonly ISpellChecker checker;

    private SpellCheck(ISpellChecker checker) => this.checker = checker;

    public static SpellCheck? Create(string language)
    {
        var type = Type.GetTypeFromCLSID(new Guid("7AB36653-1796-484B-BDFA-E74F1DB7C1DC"));
        if (type is null || Activator.CreateInstance(type) is not ISpellCheckerFactory factory) return null;
        factory.IsSupported(language, out var supported);
        return supported ? new SpellCheck(factory.CreateSpellChecker(language)) : null;
    }

    /// <summary>Whether the word is spelled right, just as it's given.</summary>
    public bool IsWord(string word)
    {
        var errors = checker.Check(word);
        try
        {
            return errors.Next(out var error) != 0 || error is null;
        }
        finally
        {
            Marshal.ReleaseComObject(errors);
        }
    }

    [ComImport, Guid("8E018A9D-2415-4677-BF08-794EA61F94BB"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface ISpellCheckerFactory
    {
        [return: MarshalAs(UnmanagedType.IUnknown)] object SupportedLanguages();
        void IsSupported([MarshalAs(UnmanagedType.LPWStr)] string languageTag, [MarshalAs(UnmanagedType.Bool)] out bool value);
        ISpellChecker CreateSpellChecker([MarshalAs(UnmanagedType.LPWStr)] string languageTag);
    }

    [ComImport, Guid("B6FD0B71-E2BC-4653-8D05-F197E412770B"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface ISpellChecker
    {
        [return: MarshalAs(UnmanagedType.LPWStr)] string LanguageTag();
        IEnumSpellingError Check([MarshalAs(UnmanagedType.LPWStr)] string text);
    }

    [ComImport, Guid("803E3BD4-2828-4410-8290-418D1D73C762"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IEnumSpellingError
    {
        [PreserveSig] int Next([MarshalAs(UnmanagedType.IUnknown)] out object? value);
    }
}
