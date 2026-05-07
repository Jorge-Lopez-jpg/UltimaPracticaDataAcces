namespace ReposAPI.Domain.Entities
{
    public class ProductLine
    {
        public string ProductLineName { get; set; }
        public string? TextDescription { get; set; }
        public string? HtmlDescription { get; set; }
        public byte[]? ImageData { get; set; }
    }
}
