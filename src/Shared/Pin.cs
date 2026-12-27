internal static class VesselPin
{
    internal const string Channel = "Retooled.RVS.3";
    internal const string Management = "Retooled.RVS.Manage";
    internal const int MaxNumber=999;
    internal static bool ValidNumber(string text)=>int.TryParse(text,out var n) && n>0 && n<=MaxNumber && text==n.ToString();
    internal const int Length = 4;
    internal static bool Valid(string value)
    {
        if (value == null || value.Length != Length) return false;
        foreach (char c in value) if (c < '0' || c > '9') return false;
        return true;
    }
}
