namespace Products.Microservice.Entities
{
    public class Result
    {
        public bool Status { get; set; } = true;
        public int SubCode { get; set; } = 200;
        public string Message { get; set; } = "Successful";
        public dynamic Results { get; set; }

    }
}
