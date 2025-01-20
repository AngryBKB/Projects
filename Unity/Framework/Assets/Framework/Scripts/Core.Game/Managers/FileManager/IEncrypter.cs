namespace Framework.Core
{
    public interface IEncrypter
    {
        void EncryptBytes(ref byte[] bytes);
        void DecryptBytes(ref byte[] bytes);
    }
}