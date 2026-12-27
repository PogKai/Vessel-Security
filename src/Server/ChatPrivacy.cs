using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

internal static class ChatPrivacy
{
    static readonly Regex Hidden = new(@"\p{Cf}",RegexOptions.CultureInvariant);
    static readonly Regex CommandLine=new(@"(?:^|[\r\n])\s*!",RegexOptions.CultureInvariant);
    static readonly string[] Sensitive={"pin","drive","park","resetpin","showpin","lock","unlock","changepin","resume"};
    static readonly Regex Command = new(@"[!/]\s*(?<word>[a-z]{2,10})(?![a-z])",RegexOptions.CultureInvariant);
    static readonly Regex Code = new(@"\d(?:[ \t.-]*\d){2,}|[a-f0-9]{24}",RegexOptions.CultureInvariant);

    static bool Near(string word,string expected)
    {
        if(Math.Abs(word.Length-expected.Length)>1)return false;
        int i=0;
        while(i<word.Length && i<expected.Length && word[i]==expected[i])i++;
        if(i==word.Length || i==expected.Length)return true;
        if(word.Length<expected.Length)return word[i..]==expected[(i+1)..];
        if(word.Length>expected.Length)return word[(i+1)..]==expected[i..];
        return word[(i+1)..]==expected[(i+1)..] ||
            (i+1<word.Length && word[i]==expected[i+1] && word[i+1]==expected[i] &&
             word[(i+2)..]==expected[(i+2)..]);
    }

    internal static string SlashSuggestion(string first)
    {
        if(first.Length<3 || first[0]!='/')return null;
        string word=new string(first.Skip(1).TakeWhile(char.IsLetter).Take(12).ToArray()).ToLowerInvariant();
        if(word.Length<3)return null;
        foreach(var cmd in new[]{"unlock","lock","changepin","showpin","resetpin","makepublic","resume","pinhelp","language","status","drive"})
            if(Near(word,cmd))return "!"+cmd;
        return null;
    }
    internal static bool Withhold(string text)
    {
        if(text.IndexOfAny(new[]{'!','！','/','／'})<0)return false;
        // Normalize for filtering only, never for PIN authentication.
        string line;
        try{line=Hidden.Replace(text.Normalize(NormalizationForm.FormKC),"").ToLowerInvariant();}
        catch(ArgumentException){return true;}
        if(CommandLine.IsMatch(line))return true;
        if(!Code.IsMatch(line))return false;
        foreach(Match match in Command.Matches(line))
        {
            var word=match.Groups["word"].Value;
            int start=match.Index+match.Length;
            if(Sensitive.Any(name=>Near(word,name)) && Code.IsMatch(line,start))return true;
        }
        return false;
    }
}
