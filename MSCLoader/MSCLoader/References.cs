namespace MSCLoader;

internal class References
{
#if !Mini
    public string AssemblyID = "null";
    public string AssemblyTitle;
    public string AssemblyDescription;
    public string AssemblyAuthor;
    public string AssemblyFileVersion;
    public string FileName;
    public string Guid; //Conflict check
    public bool Invalid = false;
    public bool Duplicate = false;
    public string ExMessage;
    public RefVersion UpdateInfo;

    public ModDisclosures disclosures = new ModDisclosures();
    public ModWarnings warnings = new ModWarnings();
#endif
}

