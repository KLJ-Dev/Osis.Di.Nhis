namespace Osis.DI.Con.Comwel.Common
{
    /// <summary>기존 상용 Comwel 로직과 HAR의 인증서 로그인 파라미터 유지.</summary>
    internal static class ComwelSettings
    {
        public const string UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/141.0.0.0 Safari/537.36";
        public const string SecChUa = "\"Chromium\";v=\"141\", \"Not=A?Brand\";v=\"24\", \"Google Chrome\";v=\"141\"";
        public const string SignData = "INJEUNGSEO";
        public static readonly string ServerCertPem = @"-----BEGIN CERTIFICATE-----
        MIIEizCCA3OgAwIBAgIBCjANBgkqhkiG9w0BAQsFADBcMQswCQYDVQQGEwJLUjEU
        MBIGA1UECgwLSEFOQ09NIFdJVEgxHjAcBgNVBAsMFVNlY3VyaXR5IFJuRCBEaXZp
        c2lvbjEXMBUGA1UEAwwOSEFOQ09NIFdJVEggQ0EwHhcNMjQwNjE4MDgwOTU5WhcN
        MzQwNjE2MDgwOTU5WjBIMQswCQYDVQQGEwJLUjETMBEGA1UECgwKSGFuY29tV2l0
        aDEQMA4GA1UECwwHZGV2X29wczESMBAGA1UEAwwJaHdpdGhDZXJ0MIIBIjANBgkq
        hkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEA0DMS6+g+B/WvqKyf+oFFXJR/tzr95cU+
        g7f/r2Eu5Q8o4UsLucHeYd0WnV/lzJFATfxWNlQmYw/sU2yIU5FL9rvtktA3UM66
        qdF8glfi3ieDxXHGkApq869EOlwDP5QBSZU9cofg7dmSc2oWbfyOMqLdg0gPdoyv
        SqfPx7WDmMbxtp26ODaKFs0VBkeKhd3P6Hf6mtymeM2RfsqwCIs3WLKfcDiUYnXT
        VGzXen8N0mcscDMplo7W8r5MmhWmLA4SFj2MVqenr01mQddjuZuJOueN8+JVOK++
        epk+o3p72QHoBGxs5srloBc93B3fQ8yrMXLr6jjgk4JlU7HYE5tGXQIDAQABo4IB
        ajCCAWYwaQYDVR0jBGIwYIAUgkNgIk5vXcofTHpAUPoBrAB90LmhRaRDMEExCzAJ
        BgNVBAYTAktSMRQwEgYDVQQKDAtIQU5DT00gV0lUSDEcMBoGA1UEAwwTSEFOQ09N
        IFdJVEggUm9vdCBDQYIBAjAdBgNVHQ4EFgQUC/xL0Z4wTS5MFr8EeRuUmgeQ+KIw
        DgYDVR0PAQH/BAQDAgSwMBYGA1UdIAQPMA0wCwYJKoMajJwIAQEBMAkGA1UdEwQC
        MAAwWwYDVR0fBFQwUjBQoE6gTIZKbGRhcDovL2xkYXAuaGFuY29td2l0aC5jb206
        Mzg5L289aGFuY29ud2l0aCxjPWtyP2NlcnRpZmljYXRlUmV2b2NhdGlvbmxpc3Qw
        NwYIKwYBBQUHAQEEKzApMCcGCCsGAQUFBzABhhtodHRwczovL29jc3AuaGFuY29t
        d2l0aC5jb20wEQYJYIZIAYb4QgEBBAQDAgWgMA0GCSqGSIb3DQEBCwUAA4IBAQBN
        w2Q/TL3Eq8KnrhRItgfUEBfnDu6KNLVyr1K96w/CVFmXd/V5rjtXKAbF7HCkOK5c
        jyHmtfDrKrJ1EhDx/nGAGJyFwJDUSZm6RA7cIHzccTh0qtXOFimZAWDBfHBdKYR8
        lMFgC4p9ozviF0wF1CUK8OlVbmkaJSOG+9KlWOoefDaXCP7OtHjDc8SuzNIw3Zt9
        /FiQqGUKj/5OYwf+WsDdY+U9UO5lQf4rQ9Y3cAupgFbkaOrz+ABKUl8Lw1Ph5USQ
        vBZBJbHqgEQS57BU5NDFHeWIOXRiMLEyTGsqRIu8X9E5qAcK3wqJmwelLJvdgznr
        21if+F5ocllw0NpMWHmp
        -----END CERTIFICATE-----
        ";
    }
}
