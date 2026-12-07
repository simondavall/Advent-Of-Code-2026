namespace AocHelper;

public static class Strings
{
    /// <summary>
    /// This is fast but unsafe. Use with great care. It mutates the string in place
    /// rather than creating a new string.
    /// </summary>
    /// <param name="str"></param>
    /// <param name="oldChar"></param>
    /// <param name="newChar"></param>
    public static void Replace(this string str, char oldChar, char newChar)
    {
        var spanStr = GetSpan(str);
        for (var i = 0; i < str.Length; i++) {
            if (spanStr[i] == oldChar)
                spanStr[i] = newChar;
        }
    }
    
    /// <summary>
    /// Danger: Unsafe creates a mutable string. User must make sure the string is not used outside this span's usage.
    /// </summary>
    /// <param name="str"></param>
    /// <returns>mutable Span&lt;char&gt; of str</returns>
    private static unsafe Span<char> GetSpan(string str)
    {
        if (str.Length == 0)
            throw new Exception();
        
        fixed (char* strPtr = &str.AsSpan()[0])
            return new Span<char>(strPtr, str.Length);
    }
}