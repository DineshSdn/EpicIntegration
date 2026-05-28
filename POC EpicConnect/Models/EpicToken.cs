namespace POC_EpicConnect.Model
{
    public class EpicToken
    {
        public string? access_token { get; set; }
        public string? token_type { get; set; }
        public string? expires_in { get; set; }
        public string? scope { get; set; }
    }
}
