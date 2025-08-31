namespace Application.MainModule.Common.Interfaces
{
    public interface IEncryptService
    {
        Task<string> Encrypt(string inputText);
        Task<string> Decrypt(string inputText);
    }
}
