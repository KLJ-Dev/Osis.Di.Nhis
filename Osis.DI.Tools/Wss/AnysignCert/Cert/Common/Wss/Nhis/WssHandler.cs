using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Osis.DI.Tools.Wss.AnysignCert.Cert.Common.Wss.Nhis
{
    class WssHandler
    {
        private Tools.Wss.WssClient wssClient;
        private string uri = "wss://localhost:10531/";

        public void Connect()
        {
            WssElevator.Elevate();
            this.wssClient = new Tools.Wss.WssClient(this.uri);
            this.wssClient.fields.Add("Host", "localhost:10531");
            this.wssClient.fields.Add("Connection", "Upgrade");
            this.wssClient.fields.Add("Pragma", "no-cache");
            this.wssClient.fields.Add("Cache-Control", "no-cache");
            this.wssClient.fields.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/137.0.0.0 Safari/537.36");
            this.wssClient.fields.Add("Upgrade", "websocket");
            this.wssClient.fields.Add("Origin", "https://edi.nhis.or.kr");
            this.wssClient.fields.Add("Sec-WebSocket-Version", "13");
            this.wssClient.fields.Add("Sec-WebSocket-Key", Tools.Wss.WssClient.CreateSecWebSocketKey());
            this.wssClient.fields.Add("Sec-WebSocket-Extensions", "permessage-deflate; client_max_window_bits");
            this.wssClient.fields.Add("Accept-Encoding", "gzip, deflate, br, zstd");
            this.wssClient.fields.Add("Accept-Language", "ko-KR,ko;q=0.9,en-US;q=0.8,en;q=0.7");
            this.wssClient.Connect();
        }
        public string GetHarddiskCertList()
        {
            string response = this.wssClient.SendCommand(WssCmds.SetAttributeInfo());
            response = this.wssClient.SendCommand(WssCmds.GetMediaListHD());
            string certList = this.wssClient.SendCommand(WssCmds.GetCertTreeHD());
            return certList;
        }
        public string GetMovableCertList()
        {
            string response = this.wssClient.SendCommand(WssCmds.SetAttributeInfo());
            response = this.wssClient.SendCommand(WssCmds.GetMediaListMD01());
            response = this.wssClient.SendCommand(WssCmds.GetMediaListMD02());
            string certList = this.wssClient.SendCommand(WssCmds.GetCertTreeMD());
            return certList;
        }
        
        public string VerifyPassword(string cn, string ou, string o, string c, string serialnumber, string certpw)
        {
            string response = this.wssClient.SendCommand(WssCmds.PutTransKeyN());
            response = this.wssClient.SendCommand(WssCmds.PutSecureInputN01());
            response = this.wssClient.SendCommand(WssCmds.PutXecureKeyPadN());
            response = this.wssClient.SendCommand(WssCmds.PutSecureInputN02());
            response = this.wssClient.SendCommand(WssCmds.VerifyPassword(cn,ou,o,c,serialnumber,certpw));
            return response;
        }


        public string SignDataCMS(string cn, string ou, string o, string c, string serialnumber, string certpw)
        {
            string response = this.wssClient.SendCommand(WssCmds.SignDataCMS(cn, ou, o, c, serialnumber, certpw));
            return response;
        }

        public string VerifyPasswordPfx(string pfxPath, string certpw)
        {
            string response = this.wssClient.SendCommand(WssCmds.GetPFXAccessableMediaList());
            response = this.wssClient.SendCommand(WssCmds.PutTransKeyN());
            response = this.wssClient.SendCommand(WssCmds.PutSecureInputN01());
            response = this.wssClient.SendCommand(WssCmds.PutXecureKeyPadN());
            response = this.wssClient.SendCommand(WssCmds.PutSecureInputN02());
            response = this.wssClient.SendCommand(WssCmds.CheckPFXPwdWithFilter(pfxPath, certpw));
            return response;
        }

        public string SignDataWithPFX(string pfxPath, string certpw)
        {
            string response = this.wssClient.SendCommand(WssCmds.SignDataWithPFX(pfxPath, certpw));
            return response;
        }
    }
}
