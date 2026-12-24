namespace VehicleVision.PleasanterTools.IdentityProvider.Web;

/// <summary>Core.Web の Web 層の部品へ渡す、本アプリの設定名。</summary>
/// <remarks>
/// <para>
/// サブパス配置（<c>PathBaseOptions</c>・<c>UseStrictPathBase</c>）・信頼プロキシ（<c>ForwardedProxyNetworks</c>）・
/// 送信元の制限（<c>EndpointNetworkRestrictions</c>）・静的配信のキャッシュ（<c>StaticCachePolicy</c>）・
/// HTTP の許可（<c>TransportSecurityOptions</c>）の実装は Core.Web が持つ。**設定の名前は本アプリが決める。**
/// </para>
/// </remarks>
public static class WebSettingNames
{
    /// <summary>本アプリを置くサブパス。</summary>
    public const string PathBase = "IDP_PATH_BASE";

    /// <summary>信頼するリバースプロキシのネットワーク（カンマ区切りの CIDR）。</summary>
    public const string ForwardedNetworks = "IDP_FORWARDED_NETWORKS";

    /// <summary>生存確認と DB 接続確認を許すネットワーク。</summary>
    public const string HealthNetworks = "IDP_HEALTH_NETWORKS";

    /// <summary>HTTP でも通信を許すか。</summary>
    public const string AllowInsecure = "IDP_ALLOW_INSECURE";
}
