using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

int count = 0;
void Check(bool ok, string id)
{
    if (!ok) throw new InvalidOperationException(id);
    Console.WriteLine($"OK {++count} {id}");
}

void Reject<T>(Action action, string id) where T : Exception
{
    try { action(); }
    catch (T) { Check(true, id); return; }
    throw new InvalidOperationException(id);
}

byte[] buffer = [1,2,3,4];
CryptographicOperations.ZeroMemory(buffer);
Check(buffer.All(b => b == 0), "buffer-clear");
Reject<OverflowException>(() => _ = checked(int.Parse("2147483647") * 2), "size-overflow");
Check(!new byte[4].AsSpan().TryCopyTo(new byte[2]), "short-destination");

var user = new object();
var password = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
var current = new PasswordHasher<object>();
var hash = current.HashPassword(user, password);
Check(hash != current.HashPassword(user, password), "independent-salts");
Check(current.VerifyHashedPassword(user, hash, password) == PasswordVerificationResult.Success, "password-match");
Check(current.VerifyHashedPassword(user, hash, password + "x") == PasswordVerificationResult.Failed, "password-reject");
// Test-only legacy cost for verifying rehash behavior.
var legacy = new PasswordHasher<object>(Options.Create(new PasswordHasherOptions { IterationCount = 10000 }));
Check(current.VerifyHashedPassword(user, legacy.HashPassword(user, password), password)
    == PasswordVerificationResult.SuccessRehashNeeded, "rehash");

byte[] key = RandomNumberGenerator.GetBytes(32);
try
{
    using var aes = new AesGcm(key, 16);
    var nonce = RandomNumberGenerator.GetBytes(12);
    var plain = "synthetic"u8.ToArray();
    var cipher = new byte[plain.Length];
    var output = new byte[plain.Length];
    var tag = new byte[16];
    aes.Encrypt(nonce, plain, cipher, tag, "A"u8);
    aes.Decrypt(nonce, cipher, tag, output, "A"u8);
    Check(output.SequenceEqual(plain), "aead-roundtrip");
    Reject<AuthenticationTagMismatchException>(() => aes.Decrypt(nonce, cipher, tag, output, "B"u8), "wrong-context");
    tag[0] ^= 1;
    Reject<AuthenticationTagMismatchException>(() => aes.Decrypt(nonce, cipher, tag, output, "A"u8), "wrong-tag");
}
finally { CryptographicOperations.ZeroMemory(key); }

var options = new JsonSerializerOptions
{
    AllowDuplicateProperties = false,
    UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
    MaxDepth = 4
};
Input? Read(string json) => JsonSerializer.Deserialize<Input>(json, options);
Check(Read("""{"Name":"test"}""")?.Name == "test", "json-valid");
Reject<JsonException>(() => Read("""{"Name":"a","Name":"b"}"""), "duplicate");
Reject<JsonException>(() => Read("""{"Name":"a","Extra":1}"""), "unknown");
Reject<JsonException>(() => Read("{}"), "missing");
Reject<JsonException>(() => JsonSerializer.Deserialize<JsonElement>("[[[[[0]]]]]", options), "depth");
void Parse(string xml)
{
    using var reader = XmlReader.Create(new StringReader(xml), new XmlReaderSettings
    {
        DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = 1024
    });
    while (reader.Read()) { }
}
Parse("<item/>");
Check(true, "xml-valid");
Reject<XmlException>(() => Parse("<!DOCTYPE item><item/>"), "xml-dtd");
Reject<XmlException>(() => Parse("<item>" + new string('a', 1024) + "</item>"), "xml-limit");
Console.WriteLine($"{count} checks passed");
internal sealed record Input([property: JsonRequired] string Name);
