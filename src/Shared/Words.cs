using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;

internal static class Words
{
    static readonly Dictionary<string,string[]> rows=new Dictionary<string,string[]>(StringComparer.Ordinal);
    static readonly Dictionary<string,int> names=new Dictionary<string,int>(StringComparer.OrdinalIgnoreCase);
    internal static readonly string[] Codes,Names;
    static Words()
    {
        using var reader=new StreamReader(typeof(Words).Assembly.GetManifestResourceStream("VesselSecurity.Languages"));
        Codes=reader.ReadLine().Split('|');
        Names=reader.ReadLine().Split('|');
        for(int i=0;i<Codes.Length;i++){names[Codes[i]]=i;names[Names[i]]=i;}
        names["Chinese"]=names["SimplifiedChinese"]=names["zh-Hans"]=names["zh"];
        string line;
        while((line=reader.ReadLine())!=null)
        {
            if(line.Length==0)continue;
            var fields=line.Split('|');
            rows.Add(fields[0],fields);
        }
    }
    internal static bool TryLanguage(string name,out int index)
    {
        if(names.TryGetValue(name??"",out index))return true;
        if(name!=null && name.Length>=4 && (name[2]=='-' || name[2]=='_'))
            return names.TryGetValue(name.Substring(0,2),out index);
        return false;
    }
    internal static string Get(int lang,string key)
    {
        if(key==null)return "";
        if(lang<=0 || !rows.TryGetValue(key,out var cells) || lang>=cells.Length || cells[lang]=="")return key;
        return cells[lang];
    }
}
