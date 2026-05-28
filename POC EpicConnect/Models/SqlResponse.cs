namespace POC_EpicConnect.Model
{
    public class SqlResponse<T>
    {
        public int StatusCode { get; set; }

        // A message describing the result or error
        public string Message { get; set; }

        // The data returned in the response (could be any type of data)
        public T Data { get; set; }
    }
}
