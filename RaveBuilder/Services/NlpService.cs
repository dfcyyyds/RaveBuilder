namespace RaveBuilder.Services;

public class NlpService
{
    public bool IsGrammaticallyCorrect(string text)
    {
        // 简单检查：确保文本长度合适，有标点
        return text.Length > 10 && (text.Contains("！") || text.Contains("？") || text.Contains("。"));
    }

    public string ImproveGrammar(string text)
    {
        // 简单改进：添加标点
        if (!text.EndsWith("！") && !text.EndsWith("？") && !text.EndsWith("。"))
        {
            text += "！";
        }
        return text;
    }
}