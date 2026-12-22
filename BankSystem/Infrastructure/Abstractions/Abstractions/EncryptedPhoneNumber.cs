namespace Abstractions
{
    public sealed record EncryptedPhoneNumber(byte[] Ciphertext, byte[] Nonce, byte[] Tag);
}
