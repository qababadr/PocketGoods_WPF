using Core.Util.Crypto;
using System.IO;

namespace Core.Util.Mock;

public class MockCryptoService : ICryptoService
{
    private string? _savedToken = null;

    public void DeleteProtectedFile(string filename)
    {
        _savedToken = null;
    }

    public void ProtectAndSave(string data, string fileName)
    {
        _savedToken = $"[CryptedToken]{data}";
    }

    public bool ProtectedFileExist(string filename)
    {
        return !string.IsNullOrEmpty(_savedToken);
    }

    public string RetrieveAndUnprotect(string fileName)
    {
        if (string.IsNullOrEmpty(_savedToken))
            throw new FileNotFoundException("No protected file found.");

        return _savedToken.Split("[CryptedToken]").Last();
    }
}
