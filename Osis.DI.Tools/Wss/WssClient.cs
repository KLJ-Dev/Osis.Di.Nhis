using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Osis.DI.Tools.Wss
{
    public class WssClient
    {
        private Osis.DI.Tools.Tcp.TcpClients tcpClient;
        private SslStream sslStream;
        private Uri uri;
        public Dictionary<string, string> fields;

        public WssClient(string uri)
        {
            this.uri = new Uri(uri);
            this.fields = new Dictionary<string, string>();
        }

        public WssClient(Uri uri)
        {
            this.uri = uri;
            this.fields = new Dictionary<string, string>();
        }

        private Dictionary<string, string> FieldsKeyLower(Dictionary<string, string> fields)
        {
            Dictionary<string, string> resultDic = new Dictionary<string, string>();
            try
            {
                if (fields == null)
                    return null;

                foreach (var pair in fields)
                {
                    string headerKey = NormalizeHeaderKey(pair.Key.Trim());
                    string headerValue = pair.Value.Trim();
                    resultDic.Add(headerKey, headerValue);
                }
            }
            catch
            {
                throw;
            }
            return resultDic;
        }
        private string NormalizeHeaderKey(string key)
        {
            var parts = key.Split('-');
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i].Length > 0)
                {
                    parts[i] = char.ToLower(parts[i][0]) + parts[i].Substring(1).ToLower();
                }
            }
            return string.Join("-", parts);
        }
        public bool Connect()
        {
            try
            {
                /*HTTP 표준(RFC 7230)에서 명시적으로:
            Header field names are case-insensitive.
            즉, 헤더 이름은 대소문자를 구분하지 않음.
            connection, Conneection, conNecTion 다 똑같이 받아들임*/

                this.fields = FieldsKeyLower(this.fields);
                Uri uri = this.uri;
                //this.tcpClient = new TcpClient(uri.Host,uri.Port); // DNS 뒤지는 시간까지 포함하여 시간 소모 됨.
                //  시간 소모 줄이는 로직
                IPAddress[] addresses = Dns.GetHostAddresses(uri.Host); // DNS 캐싱 
                //  [0] : IPV6
                //  [1] : IPV4 -> 보통은 이것을 사용한다.

                this.tcpClient = new Osis.DI.Tools.Tcp.TcpClients();
                try
                {
                    this.tcpClient.Connect(addresses[1], uri.Port);

                    // 연결 시도는 되었지만 아직 연결 완료가 안 되었을 수 있음
                    int waited = 0;
                    int maxWait = 3000;
                    int interval = 500;

                    while (!this.tcpClient.Connected && waited < maxWait)
                    {
                        Thread.Sleep(interval);
                        waited += interval;
                    }
                    if (!this.tcpClient.Connected)
                    {
                        throw new Exception($"TCP 연결 시도 후 3초 동안 연결되지 않았습니다: {addresses[1]}:{uri.Port}");
                    }
                }
                catch(Exception ex)
                {
                    throw new Exception($"TcpClient {addresses[1]}:{uri.Port} can not connect. \r\n{ex.Message}");
                }

                try
                {
                    this.sslStream = new SslStream(this.tcpClient.GetStream(), false, (sender, cert, chain, errors) => true);
                    this.sslStream.AuthenticateAsClient(addresses[1].ToString());

                    // sslStream의 read/write 가능 여부를 기다린다
                    int waitedSsl = 0;
                    int maxWaitSsl = 3000;
                    int intervalSsl = 500;

                    while ((!this.sslStream.CanRead || !this.sslStream.CanWrite) && waitedSsl < maxWaitSsl)
                    {
                        Thread.Sleep(intervalSsl);
                        waitedSsl += intervalSsl;
                    }

                    if (!this.sslStream.CanRead || !this.sslStream.CanWrite)
                    {
                        throw new Exception("SSL 스트림이 3초 대기 후에도 사용할 수 없는 상태입니다.");
                    }
                }
                catch(Exception ex)
                {
                    throw new Exception(ex.Message);
                }                


                StringBuilder sbHandshakeRequest = new StringBuilder();
                sbHandshakeRequest.Append("GET / HTTP/1.1\r\n");

                foreach (var pair in this.fields)
                {
                    //string headerKey = NormalizeHeaderKey(pair.Key);
                    sbHandshakeRequest.Append($"{pair.Key}: {pair.Value}\r\n");
                }

                sbHandshakeRequest.Append("\r\n");


                byte[] requestBytes = Encoding.ASCII.GetBytes(sbHandshakeRequest.ToString());
                this.sslStream.Write(requestBytes, 0, requestBytes.Length);

                // 응답 확인
                string response = ReadHttpHeader();
                if (response.Contains("200"))
                    throw new Exception("핸드셰이크에는 성공했으나 http(s)로 소통해야합니다.:\n" + response);
                if (!response.Contains("101 Switching Protocols"))
                    throw new Exception("WebSocket 핸드셰이크 실패:\n" + response);

                return true;
            }
            catch
            {
                return false;
            }
        }

        private string ReadHttpHeader()
        {
            byte[] buffer = new byte[1];
            MemoryStream ms = new MemoryStream();
            while (true)
            {
                int bytes = this.sslStream.Read(buffer, 0, 1);
                if (bytes == 0) break;

                ms.WriteByte(buffer[0]);
                if (ms.Length >= 4)
                {
                    byte[] last4 = ms.GetBuffer();
                    int len = (int)ms.Length;
                    if (last4[len - 4] == '\r' && last4[len - 3] == '\n' &&
                        last4[len - 2] == '\r' && last4[len - 1] == '\n')
                        break;
                }
            }
            return Encoding.UTF8.GetString(ms.ToArray());
        }

        public string SendCommand(string cmd)
        {
            byte[] payload = Encoding.UTF8.GetBytes(cmd);
            MemoryStream frame = new MemoryStream();

            frame.WriteByte(0x81); // FIN + Text Frame opcode (0x1)

            // 마스킹 키 생성
            byte[] maskingKey = new byte[4];
            new Random().NextBytes(maskingKey);

            if (payload.Length <= 125)
            {
                frame.WriteByte((byte)(payload.Length | 0x80)); // mask + 7bit length
            }
            else if (payload.Length <= ushort.MaxValue) // 126 ~ 65535
            {
                frame.WriteByte(126 | 0x80); // mask + 126 indicator
                frame.WriteByte((byte)((payload.Length >> 8) & 0xFF)); // high byte
                frame.WriteByte((byte)(payload.Length & 0xFF));        // low byte
            }
            else
            {
                frame.WriteByte(127 | 0x80); // mask + 127 indicator
                for (int i = 7; i >= 0; i--) // 8-byte big-endian
                {
                    frame.WriteByte((byte)((payload.Length >> (8 * i)) & 0xFF));
                }
            }

            // 마스킹 키 추가
            frame.Write(maskingKey, 0, 4);

            // 페이로드 마스킹 처리
            for (int i = 0; i < payload.Length; i++)
            {
                payload[i] ^= maskingKey[i % 4];
            }

            frame.Write(payload, 0, payload.Length);

            byte[] frameBytes = frame.ToArray();

            // 연결 확인 및 예외처리
            if (this.sslStream == null)
            {
                try
                {
                    Connect();
                    if (this.sslStream == null)
                        return "연결 실패: sslStream이 null입니다.";
                }
                catch (Exception ex)
                {
                    return "연결 예외: " + ex.Message;
                }
            }

            this.sslStream.Write(frameBytes, 0, frameBytes.Length);
            this.sslStream.Flush();

            string result = ReceiveText();
            return result;
        }


        public string ReceiveText()
        {
            // 1. 첫 2바이트 읽기
            byte[] header = ReadBytesExact(2);
            bool fin = (header[0] & 0x80) != 0;
            byte opcode = (byte)(header[0] & 0x0F);
            bool masked = (header[1] & 0x80) != 0;
            ulong payloadLength = (ulong)(header[1] & 0x7F);

            // 2. 확장 길이 처리
            if (payloadLength == 126)
            {
                byte[] ext = ReadBytesExact(2);
                payloadLength = (ulong)((ext[0] << 8) | ext[1]);
            }
            else if (payloadLength == 127)
            {
                byte[] ext = ReadBytesExact(8);
                payloadLength = 0;
                for (int i = 0; i < 8; i++)
                {
                    payloadLength = (payloadLength << 8) | ext[i];
                }
            }

            // 3. 서버 → 클라이언트 프레임은 마스킹되지 않아야 함
            if (masked)
                throw new Exception("서버가 마스킹된 메시지를 전송함 (프로토콜 위반)");

            // 4. payloadLength만큼 데이터를 무조건 다 받음
            byte[] payload = ReadBytesExact((int)payloadLength);

            // 5. 문자열 디코딩 후 리턴
            return Encoding.UTF8.GetString(payload);
        }

        private byte[] ReadBytesExact(int count)
        {
            byte[] buffer = new byte[count];
            int offset = 0;
            while (offset < count)
            {
                int read = this.sslStream.Read(buffer, offset, count - offset);
                if (read <= 0)
                    throw new IOException("소켓이 예상보다 먼저 종료됨");
                offset += read;
            }
            return buffer;
        }

        public void Close()
        {
            this.sslStream.Close();
            this.tcpClient.Close();
        }

        public static string CreateSecWebSocketKey()
        {
            string secWebSocketKey = Convert.ToBase64String(Encoding.UTF8.GetBytes(Guid.NewGuid().ToString().Substring(0, 16)));
            return secWebSocketKey;
        }
    }
}

