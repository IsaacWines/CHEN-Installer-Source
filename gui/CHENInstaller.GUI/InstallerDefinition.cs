namespace CHENInstaller.GUI;

public class InstallerDefinition
{
    public string Name { get; set; } = "";
    public string ScriptType { get; set; } = "";
    public string ScriptPath { get; set; } = "";
    public string Arguments { get; set; } = "";
    public string WorkingDirectory { get; set; } = "";
    public bool Enabled { get; set; } = true;

    public override string ToString()
    {
        return Name;
    }
}
