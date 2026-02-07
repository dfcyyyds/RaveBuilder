namespace RaveBuilder.Domain;

public class Template
{
    public string Pattern { get; set; } = "";
    public List<string> Slots { get; set; } = new();
}