namespace VehicleVision.PleasanterTools.IdentityProvider.Web.Services;

/// <summary><c>SecretProtector</c>（Core.Security）へ渡す、暗号文を用途へ束縛する文脈（AAD）。</summary>
/// <remarks>
/// <para>
/// ⚠️ **文脈の値は変えない。** 書き込んだ値は、同じ文脈でないと復号できない。変えると、既存の行が読めなくなる。
/// 値を固定するテスト（<c>SecretContextsTests</c>）がある。
/// </para>
/// <para>
/// 旧の自前の <c>SecretProtector</c> は文脈を取らず、書いた暗号文は <c>v1$</c> だった。
/// <c>v1$</c> は文脈なしで読めるので、既存の行はそのまま読める。**新しく書く値だけが文脈に束縛される**（<c>v2$</c>）。
/// </para>
/// </remarks>
public static class SecretContexts
{
    /// <summary>署名鍵の秘密部分の文脈の接頭辞。</summary>
    public const string SigningKeyPrefix = "idp:signing-key:";

    /// <summary>署名鍵の秘密部分（<c>SigningKeys.PrivateKeyEncrypted</c>）。行の主キー（<c>KeyId</c>）で束縛する。</summary>
    /// <remarks>
    /// **書く側（<c>RotateAsync</c>）が作る <c>KeyId</c> と、読む側が行から得る <c>KeyId</c> は同じ値。**
    /// <c>KeyId</c> は主キーで、行の作成後に変えない。**別の行へ暗号文を貼り替えても読めない。**
    /// </remarks>
    public static string SigningKey(string keyId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(keyId);
        return SigningKeyPrefix + keyId;
    }
}
