namespace Application.MainModule.Configuration.Queries
{
    public class ConfigurationDTO
    {
        public int Id { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
        public string Type { get; set; }
        public string TypeOf { get; set; }
        public string Description { get; set; }
        public bool IsEncrypted { get; set; } = false;
        public string Ploliticas { get; set; }
    }
}
