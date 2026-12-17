namespace TuVanPcLaptop.Services
{
    public class AiChatHistoryItem
    {
        public string Role { get; set; } = "user";
        public string Text { get; set; } = string.Empty;
    }

    public class AiChatRequest
    {
        public string Message { get; set; } = string.Empty;
        public List<AiChatHistoryItem>? History { get; set; }
    }

    public class AiChatSuggestedLink
    {
        public string Title { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string Badge { get; set; } = string.Empty;
    }

    public class AiChatResponse
    {
        public string Reply { get; set; } = string.Empty;
        public string Mode { get; set; } = "local";
        public List<AiChatSuggestedLink> SuggestedLinks { get; set; } = new();
    }

    public interface IAiChatService
    {
        Task<AiChatResponse> AskAsync(AiChatRequest request);
    }
}
