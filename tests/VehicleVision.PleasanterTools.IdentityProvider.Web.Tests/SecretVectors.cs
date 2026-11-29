namespace VehicleVision.PleasanterTools.IdentityProvider.Web.Tests;

/// <summary>
/// 暗号文の固定ベクトル。**移行前の自前の <c>SecretProtector</c>（文脈を取らない旧 <c>v1$</c> 書式）で作った文字列。**
/// 既存の署名鍵の行が、Core.Security へ置き換えたあとも読めることを確かめる。
/// </summary>
/// <remarks>
/// ⚠️ **値を作り直さない。** 作り直すと「既存の暗号文が読める」確認にならない。
/// 鍵は 0x00〜0x1F の 32 バイト（<see cref="SecretKey"/>）。
/// 作り方: 削除前のコミット（<c>bc67fce</c> の <c>Web/Services/SecretProtector.cs</c>）をそのまま使い、
/// 上の鍵で <c>Protect</c> した。署名鍵は RSA 2048 を PKCS#8 → Base64 にした文字列を暗号化し、証明書は同じ鍵の自己署名。
/// </remarks>
internal static class SecretVectors
{
    /// <summary>0x00〜0x1F の 32 バイトを Base64 にした鍵。</summary>
    public const string SecretKey = "AAECAwQFBgcICQoLDA0ODxAREhMUFRYXGBkaGxwdHh8=";

    /// <summary>平文は <see cref="ShortPlaintext"/>。</summary>
    public const string ShortPlaintext = "signing-key-secret-vector";

    /// <summary>旧の自前の実装が書いた <c>v1$</c>（平文は <see cref="ShortPlaintext"/>）。</summary>
    public const string ShortV1 = "v1$JEgMH7Z7ngD1EX8J$dWe+geENlKOXVwKWH+eBig==$OjXeuK5anshMkiI1G3cKc0EVwWxBPkpq/Q==";

    /// <summary>Core.Security 0.5.0 が書いた <c>v2$</c>。平文は <see cref="ShortPlaintext"/>、文脈は <c>idp:signing-key:vector-kid</c>。</summary>
    public const string ShortV2 = "v2$mPacMEAKMTF4pJSd$E/7n3LhGlGq5k3VfL6vW4A==$m6wFgmrhCt6PUbhiESg/+IAvIH7cGNpFWw==";

    /// <summary>旧の実装が書いた、署名鍵の秘密部分（RSA 2048 の PKCS#8 を Base64 にしたもの）の <c>v1$</c>。<see cref="CertificatePem"/> と対。</summary>
    public const string SigningKeyV1 =
        "v1$lnvhyEzgOMEU+r37$LZTjRN+rBTHmJXC19M4aXg==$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";

    /// <summary><see cref="SigningKeyV1"/> と同じ鍵の自己署名証明書。</summary>
    public const string CertificatePem =
        """
        -----BEGIN CERTIFICATE-----
        MIIC6zCCAdOgAwIBAgIJAMPgaa6JAmcvMA0GCSqGSIb3DQEBCwUAMDUxGTAXBgNV
        BAoTEElkZW50aXR5UHJvdmlkZXIxGDAWBgNVBAMTD2lkcC5leGFtcGxlLmNvbTAe
        Fw0yNjExMjkyMTI1MjJaFw0zNjExMjkyMTMwMjJaMDUxGTAXBgNVBAoTEElkZW50
        aXR5UHJvdmlkZXIxGDAWBgNVBAMTD2lkcC5leGFtcGxlLmNvbTCCASIwDQYJKoZI
        hvcNAQEBBQADggEPADCCAQoCggEBAN9zELCxnQb9Yu/DRTCsdyM+HDRdhp80oOwF
        D1E8hEhcP9Lp3p7TN2KfqAe4uQrNXyzv20/6iz8/2EGOuacGhhPbeuijEeKI2s/f
        Wm5shkEF85O0b35T63Hg79JeSXRFU1fzR7g3wGMEApsb6WhMrSdwbGwzUVa17kH/
        aGWOMrxFeUn0xGbIeHnaiawR5Liqs5pC7RYmXTlkYvJrAceBrtUqTwW+awANcJNz
        pJ3jMhM/xzLIaCcEsJ0eNC2bkUegmpglzSCQ0PT7gcD914jKpjzS0OEhpBosQLQi
        gIZLl0hF0x0Dw5LGZtZvrKLpcOyqkPsMn5b8aOlQHu8rp1E29mkCAwEAATANBgkq
        hkiG9w0BAQsFAAOCAQEAwcNNECq6aKjTQWSnVI+THyDYcZkjTl3vIAQEdckP6nZx
        IXZNsROv/MTP005j/qMYNeMsXSY/7KHFif0aV/Zp/yW1GOzk2gMUu1Hxs+jDLU5G
        WMZl8XiLA5+OnfQUqKDNkIk3EK+RqB4qaSjF5Ysl6GHUdSyVQ4EbE1WgK0hTylIz
        de4r01pEpQgoM8PfbSiV+ZLuv98WFnRIY+4h0hYx1PB0PccPeM9mSu2z2r6mr8im
        esdLa51wc54zGO4RYokKGQ4ngNnc0d4H8HyfWch4zyBVrwwhC+aTafUmXqCkR7FU
        RjXfw9cVVKGu+ujVy/7W2v9z0rDX7qVk1fiUwtHkkw==
        -----END CERTIFICATE-----
        """;

    public const string Thumbprint = "3eb07770f6042d6b273857e28edda35e737e8961";
}
