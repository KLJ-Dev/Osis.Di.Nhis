using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Osis.DI.Tools.Wss.AnysignCert.Cert.Common.Wss.Nhis
{
    public class WssCmds
    {
        public static string CreateMessageUID()
        {
            DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            long timestamp = (long)(DateTime.UtcNow - epoch).TotalMilliseconds;

            Random random = new Random();
            int randomSixDigits = random.Next(0, 1000000); // 0 ~ 999999

            // 6자리 문자열로 보장 (앞에 0 채움)
            string suffix = randomSixDigits.ToString("D6");

            return timestamp.ToString() + "_" + suffix;
        }

        public static string SetAttributeInfo()
        {
            string messageUID = CreateMessageUID();
            string cmd = "{\n" +
                "    \"protocolType\": \"general\",\n" +
                "    \"message\": {\n" +
                "        \"InterfaceName\": \"setAttributeInfo\",\n" +
                "        \"ParameterLength\": \"7\",\n" +
                "        \"Parameter\": [\n" +
                "            \"check_Version=1.1.3.3\",\n" +
                "            \"put_LicenseN=30820a3006092a864886f70d010702a0820a2130820a1d020101310b300906052b0e03021a05003082039806092a864886f70d010701a082038904820385313a6564692e6e6869732e6f722e6b723a67657443657274547265652c6765744d656469614c6973742c7369676e44617461434d532c73657449644e756d2c76657269667950617373776f72642c766572696679436572742c766572696679436572744f776e65722c766572696679526f6f744361436572742c64656c65746543657274696669636174652c6368616e67654365727450617373776f72642c636865636b5046585077642c696d706f7274436572742c6578706f7274436572742c676574504658466f6c6465724c6973742c73617665436572742c626c6f636b446563436f6e7374616e742c7265717565737443657274696669636174652c72656e657743657274696669636174652c7265766f6b6543657274696669636174652c656e76656c6f7049644e756d2c676574566964496e666f2c7365744c616e67756167652c696e7374616c6c43657274696669636174652c736574497373756572436f6e766572745461626c652c736574506f6c696379436f6e766572745461626c652c656e76656c6f7065446174615769746850454d2c656e76656c6f70654461746157697468436572742c656e76656c6f706544617461576974685061737377642c6465456e76656c6f70654461746157697468436572742c6465456e76656c6f706544617461576974685061737377642c6765744c6173744c6f636174696f6e2c6c6f67696e504b4353313146726f6d496e6465782c6c6f67696e504b4353313146726f6d4e616d652c676574504b4353313144656661756c7450726f76696465722c7369676e44617461576974685046582c67657450465841636365737361626c654d656469614c6973742c7769662c66696e616c697a65504b4353313146726f6d4e616d652c696e697469616c697a65504b4353313146726f6d4e616d652c68736d4472697665724d616e616765722c636865636b50617373776f72644c656e2c67657443657274496e666f45782c6765744361636865436572744c6f636174696f6e2c626c6f636b456e632c626c6f636b44656345782c67657450465841636365737361626c654d656469614c697374496e636c75646553797374656d44726976652c676574504658466f6c6465724c697374496e636c75646553797374656d44726976652c676574466f6c6465724c697374496e636c75646553797374656d44726976652c656e76656c6f7049644e756d2c616e797369676e6c697465a0820467308204633082034ba003020102020107300d06092a864886f70d01010505003077310b3009060355040613024b52311e301c060355040a1315536f6674666f72756d20436f72706f726174696f6e3121301f06035504031318536f6674666f72756d20526f6f7420417574686f726974793125302306092a864886f70d010901161663616d617374657240736f6674666f72756d2e636f6d301e170d3034303431393030303030305a170d3333303131333030303030305a308192310b3009060355040613024b52311e301c060355040a1315536f6674666f72756d20436f72706f726174696f6e311e301c060355040b1315536563757269747920524e44204469766973696f6e311c301a06035504031313536f6674666f72756d205075626c69632043413125302306092a864886f70d010901161663616d617374657240736f6674666f72756d2e636f6d30820121300d06092a864886f70d01010105000382010e00308201090282010043340b4e1f2f30d6634c818e9fa4b35c199e0628503dbe0d1f5ad2c05890a918408dc330c991083bc7cdfc50021303c04afab4cb522d22fced11d1be6559835f1f000d466120cff97a2a80e4fdf972ac127f9bb8e8ddb84974323e4cb822c5f15b22f82da3de6ef61a0b6798ca49a85af3d8f8298912b4d26411e2e1635c081a3306931716c5e56b279c4d36068a4b645c10aa582693086e14132ba67fb03526312790261f9c641993e2ffc3fd9e8df3efebfddecd722e874d6366ad1252ac0d8bddb5674533cc2717a7342e5cfb18f8a301e7196ca33d6c3bb7e1f1e4bee34f5358af6ae0fd52a9fc3bdd4925f5eab7db6628e24738f6c882bb0aaa0e10afbf0203010001a381de3081db301f0603551d2304183016801409b5e27e7d2ac24a8f56bb67accebb93f5318fd3301d0603551d0e041604142e49ab278ae8c8af977537de8b74bb240e0d275f300e0603551d0f0101ff04040302010630120603551d130101ff040830060101ff02010030750603551d1f046e306c306aa068a06686646c6461703a2f2f6c6461702e736f6674666f72756d2e636f6d3a3338392f434e3d58656375726543524c505542432c4f553d536563757269747920524e44204469766973696f6e2c4f3d536f6674666f72756d20436f72706f726174696f6e2c433d4b52300d06092a864886f70d010105050003820101003ce700a0492b225b1665d9c73d84c34f7a5faad7b397ed49231f030e4e0e91953a607bd9006425373d490ef3ba1cf47810ca8c22fabe0c609f93823efdede64744458e910267f9f857c907318e286da6c131c9dd5fada43fd8cfdf6bd1b1b239338cea83eb6b6893b88fbcfd8e86a677b7270ad96be5a82b40569efc2dda6df4bcd642d067183186d6cace6c8f73b80f30b57acb3bcd5cbbc51307922d5edb38cb0d90c3917a8e37534183ba10f403c1c034287f39442df795050f39d78ddad97da8a43f02d7641549af9b5d68908e49faa8a1597cfed4a43baadd42c8fe4fd44c96d314df56147b8a7fa6ba65ffdee9ed3a5da52ef9ac7f9ca5afb633e1ccdf31820202308201fe020101307c3077310b3009060355040613024b52311e301c060355040a1315536f6674666f72756d20436f72706f726174696f6e3121301f06035504031318536f6674666f72756d20526f6f7420417574686f726974793125302306092a864886f70d010901161663616d617374657240736f6674666f72756d2e636f6d020107300906052b0e03021a0500a05d301806092a864886f70d010903310b06092a864886f70d010701301c06092a864886f70d010905310f170d3230303930373036323630375a302306092a864886f70d01090431160414479d90edc6ca8842e83351df9979ded2f816f43f300d06092a864886f70d0101010500048201000af004fa01c71366904d09c5545f9b0b6516d79059de4e5e54d63e30d5926c074edac9bddc1a3ad2950a6e1a54916afc0ce12206046b799aebb9f72db9175f17b897949d0d009b5d31039f82ce42fd27cdae8dfd0fadb090bd1652d692582d6905c13314ae80ba14aa5ca048708597d0c892106bd9b160358c7fa4aa6f98011b9475add29fa374be18c51e0cb87c3984716a7cadeb8c4080bf342e09b8a8d4d810a4659f252eed86f5bdcfbcd7d3000e0ce0497246384b5894048ae748ff7a2a2da362d14c9286fe2e0ad00dd5f8a76009573186c9a605b396dc05f0fe1fac32ab23b7d4a75f4b69df0f2bc34d83efe36fa9c1b518e5317a97faabb902d01804\",\n" + // 생략 또는 압축 필요
                "            \"put_StorageN=HARD,REMOVABLE,SMARTCERT,MOBISIGN,MPHONE,PKCS11,ICCARD,USBTOKEN,CSP,SECUREDISK\",\n" +
                "            \"put_LanguageN=ko-KR\",\n" +
                "            \"put_CharsetN=utf-8\",\n" +
                "            \"put_ProxyUsageN=0\",\n" +
                "            \"put_TransKeyN=\"\n" +
                "        ],\n" +
                "        \"MessageUID\": \"" + messageUID + "\",\n" +
                "        \"SessionID\": \"edi.nhis.or.kr\"\n" +
                "    },\n" +
                "    \"hash\": \"\"\n" +
                "}";
            return cmd;
        }

        public static string GetMediaListHD()
        {
            string messageUID = CreateMessageUID();
            string cmd = "{\n" +
                "    \"protocolType\": \"general\",\n" +
                "    \"message\": {\n" +
                "        \"InterfaceName\": \"getMediaList\",\n" +
                "        \"ParameterLength\": \"3\",\n" +
                "        \"Parameter\": [\n" +
                "            \"0\",\n" +
                "            \"0\",\n" +
                "            \"1\"\n" +
                "        ],\n" +
                "        \"MessageUID\": \"" + messageUID + "\",\n" +
                "        \"SessionID\": \"edi.nhis.or.kr\"\n" +
                "    },\n" +
                "    \"hash\": \"\"\n" +
                "}";
            return cmd;
        }

        public static string GetCertTreeHD()
        {
            string messageUID = CreateMessageUID();
            string cmd = "{\n" +
                "    \"protocolType\": \"general\",\n" +
                "    \"message\": {\n" +
                "        \"InterfaceName\": \"getCertTree\",\n" +
                "        \"ParameterLength\": \"6\",\n" +
                "        \"Parameter\": [\n" +
                "            \"1\",\n" +
                "            \"2\",\n" +
                "            \"20\",\n" +
                "            \"5\",\n" +
                "            \"yessignCA Class 1:1.2.410.200005.1.1.1:1.2.410.200005.1.1.2:1.2.410.200005.1.1.4:1.2.410.200005.1.1.5,yessignCA Class 2:1.2.410.200005.1.1.1:1.2.410.200005.1.1.2:1.2.410.200005.1.1.4:1.2.410.200005.1.1.5,yessignCA Class 3:1.2.410.200005.1.1.1:1.2.410.200005.1.1.2:1.2.410.200005.1.1.4:1.2.410.200005.1.1.5,signGATE CA4:1.2.410.200004.5.2.1.1:1.2.410.200004.5.2.1.2:1.2.410.200004.5.2.1.7.1:1.2.410.200004.5.2.1.7.2:1.2.410.200004.5.2.1.7.3:1.2.410.200004.5.2.1.5.141:1.2.410.200004.5.2.1.6.141,signGATE CA5:1.2.410.200004.5.2.1.1:1.2.410.200004.5.2.1.2:1.2.410.200004.5.2.1.7.1:1.2.410.200004.5.2.1.7.2:1.2.410.200004.5.2.1.7.3:1.2.410.200004.5.2.1.5.141:1.2.410.200004.5.2.1.6.141,signGATE CA6:1.2.410.200004.5.2.1.1:1.2.410.200004.5.2.1.2:1.2.410.200004.5.2.1.7.1:1.2.410.200004.5.2.1.7.2:1.2.410.200004.5.2.1.7.3:1.2.410.200004.5.2.1.5.141:1.2.410.200004.5.2.1.6.141,SignKorea CA2:1.2.410.200004.5.1.1.3:1.2.410.200004.5.1.1.5:1.2.410.200004.5.1.1.7:1.2.410.200004.5.1.1.9:1.2.410.20004.5.1.1.9.2,SignKorea CA3:1.2.410.200004.5.1.1.3:1.2.410.200004.5.1.1.5:1.2.410.200004.5.1.1.7:1.2.410.200004.5.1.1.9:1.2.410.20004.5.1.1.9.2,SignKorea CA4:1.2.410.200004.5.1.1.3:1.2.410.200004.5.1.1.5:1.2.410.200004.5.1.1.7:1.2.410.200004.5.1.1.9:1.2.410.20004.5.1.1.9.2,CrossCertCA2:1.2.410.200004.5.4.1.1:1.2.410.200004.5.4.1.2:1.2.410.200004.5.4.1.101:1.2.410.200004.5.4.1.104:1.2.410.200004.5.4.1.2.410.200004.5.4.1.104,CrossCertCA3:1.2.410.200004.5.4.1.1:1.2.410.200004.5.4.1.2:1.2.410.200004.5.4.1.101:1.2.410.200004.5.4.1.104:1.2.410.200004.5.4.1.2.410.200004.5.4.1.104,CrossCertCA4:1.2.410.200004.5.4.1.1:1.2.410.200004.5.4.1.2:1.2.410.200004.5.4.1.101:1.2.410.200004.5.4.1.104:1.2.410.200004.5.4.1.2.410.200004.5.4.1.104,TradeSignCA2:1.2.410.200012.1.1.1:1.2.410.200012.1.1.3:1.2.410.200012.1.1.101:1.2.410.200012.1.1.103:1.2.410.200012.5.4.1.101:1.2.410.200012.5.4.1.103,TradeSignCA3:1.2.410.200012.1.1.1:1.2.410.200012.1.1.3:1.2.410.200012.1.1.101:1.2.410.200012.1.1.103:1.2.410.200012.5.4.1.101:1.2.410.200012.5.4.1.103,TradeSignCA4:1.2.410.200012.1.1.1:1.2.410.200012.1.1.3:1.2.410.200012.1.1.101:1.2.410.200012.1.1.103:1.2.410.200012.5.4.1.101:1.2.410.200012.5.4.1.103,INIPASS CA,yessignCA-Test Class 4,SignKorea Test CA5,signGATE FTCA06,CrossCertTestCA2,TradeSignCA2009Test2,INIPASS TEST CA2,subca,subca_02\",\n" +
                "            \"\"\n" +
                "        ],\n" +
                "        \"MessageUID\": \"" + messageUID + "\",\n" +
                "        \"SessionID\": \"edi.nhis.or.kr\"\n" +
                "    },\n" +
                "    \"hash\": \"\"\n" +
                "}";
            return cmd;
        }
        public static string GetMediaListMD01()
        {
            string messageUID = CreateMessageUID();
            string cmd = "{\n" +
                "    \"protocolType\": \"general\",\n" +
                "    \"message\": {\n" +
                "        \"InterfaceName\": \"getMediaList\",\n" +
                "        \"ParameterLength\": \"3\",\n" +
                "        \"Parameter\": [\n" +
                "            \"100\",\n" +
                "            \"0\",\n" +
                "            \"1\"\n" +
                "        ],\n" +
                 "        \"MessageUID\": \"" + messageUID + "\",\n" +
                "        \"SessionID\": \"edi.nhis.or.kr\"\n" +
                "    },\n" +
                "    \"hash\": \"\"\n" +
                "}";
            return cmd;
        }

        public static string GetMediaListMD02()
        {
            string messageUID = CreateMessageUID();
            string cmd = "{\n" +
                "    \"protocolType\": \"general\",\n" +
                "    \"message\": {\n" +
                "        \"InterfaceName\": \"getMediaList\",\n" +
                "        \"ParameterLength\": \"3\",\n" +
                "        \"Parameter\": [\n" +
                "            \"100\",\n" +
                "            \"1\",\n" +
                "            \"0\"\n" +
                "        ],\n" +
                 "        \"MessageUID\": \"" + messageUID + "\",\n" +
                "        \"SessionID\": \"edi.nhis.or.kr\"\n" +
                "    },\n" +
                "    \"hash\": \"\"\n" +
                "}";
            return cmd;
        }
        public static string GetCertTreeMD()
        {
            string messageUID = CreateMessageUID();
            string cmd = "개발중입니다.";
            return cmd;
        }



        public static string PutTransKeyN()
        {
            string messageUID = CreateMessageUID();
            string cmd = "{\n" +
                "    \"protocolType\": \"general\",\n" +
                "    \"message\": {\n" +
                "        \"InterfaceName\": \"put_TransKeyN\",\n" +
                "        \"ParameterLength\": \"1\",\n" +
                "        \"Parameter\": [\n" +
                "            \"\"\n" +
                "        ],\n" +
                "        \"MessageUID\": \"" + messageUID + "\",\n" +
                "        \"SessionID\": \"edi.nhis.or.kr\"\n" +
                "    },\n" +
                "    \"hash\": \"\"\n" +
                "}";
            return cmd;
        }

        public static string PutSecureInputN01()
        {
            string messageUID = CreateMessageUID();
            string cmd = "{\n" +
                "    \"protocolType\": \"general\",\n" +
                "    \"message\": {\n" +
                "        \"InterfaceName\": \"put_SecureInputN\",\n" +
                "        \"ParameterLength\": \"1\",\n" +
                "        \"Parameter\": [\n" +
                "            \"\"\n" +
                "        ],\n" +
                 "        \"MessageUID\": \"" + messageUID + "\",\n" +
                "        \"SessionID\": \"edi.nhis.or.kr\"\n" +
                "    },\n" +
                "    \"hash\": \"\"\n" +
                "}";
            return cmd;
        }

        public static string PutSecureInputN02()
        {
            string messageUID = CreateMessageUID();
            string cmd = "{\n" +
                "    \"protocolType\": \"general\",\n" +
                "    \"message\": {\n" +
                "        \"InterfaceName\": \"put_SecureInputN\",\n" +
                "        \"ParameterLength\": \"1\",\n" +
                "        \"Parameter\": [\n" +
                "            \"0|\"\n" +
                "        ],\n" +
                 "        \"MessageUID\": \"" + messageUID + "\",\n" +
                "        \"SessionID\": \"edi.nhis.or.kr\"\n" +
                "    },\n" +
                "    \"hash\": \"\"\n" +
                "}";
            return cmd;
        }

        public static string PutXecureKeyPadN()
        {
            string messageUID = CreateMessageUID();
            string cmd = "{\n" +
                "    \"protocolType\": \"general\",\n" +
                "    \"message\": {\n" +
                "        \"InterfaceName\": \"put_XecureKeyPadN\",\n" +
                "        \"ParameterLength\": \"1\",\n" +
                "        \"Parameter\": [\n" +
                "            \"\"\n" +
                "        ],\n" +
                 "        \"MessageUID\": \"" + messageUID + "\",\n" +
                "        \"SessionID\": \"edi.nhis.or.kr\"\n" +
                "    },\n" +
                "    \"hash\": \"\"\n" +
                "}";
            return cmd;
        }

        //public static string VerifyPassword(string cn, string ou, string o, string c, string serialnumber, string certpw)
        //{
        //    string CN = cn;
        //    string OU = ou;
        //    string O = o;
        //    string C = c;
        //    string Serialnumber = serialnumber;
        //    string Password = certpw;

        //    string messageUID = CreateMessageUID();
        //    string cmd = "{\n" +
        //        "    \"protocolType\": \"general\",\n" +
        //        "    \"message\": {\n" +
        //        "        \"InterfaceName\": \"verifyPassword\",\n" +
        //        "        \"ParameterLength\": \"4\",\n" +
        //        "        \"Parameter\": [\n" +
        //        "            \"1\",\n" +
        //        "            \"cn=" + CN + ",ou=" + OU + ",o=" + O + ",c=" + C + "\",\n" +
        //        "            \"" + Serialnumber + "\",\n" +
        //        "            \"0$" + Password + "\"\n" +
        //        "        ],\n" +
        //         "        \"MessageUID\": \"" + messageUID + "\",\n" +
        //        "        \"SessionID\": \"edi.nhis.or.kr\"\n" +
        //        "    },\n" +
        //        "    \"hash\": \"\"\n" +
        //        "}";
        //    return cmd;
        //}
        public static string VerifyPassword(string cn, string ou, string o, string c, string serialnumber, string certpw)
        {
            string messageUID = CreateMessageUID();

            string dn = $"cn={cn},ou={ou},o={o},c={c}";
            string cmd = "{\n" +
                "    \"protocolType\": \"general\",\n" +
                "    \"message\": {\n" +
                "        \"InterfaceName\": \"verifyPassword\",\n" +
                "        \"ParameterLength\": \"4\",\n" +
                "        \"Parameter\": [\n" +
                "            \"1\",\n" +
                "            \"" + dn + "\",\n" +
                "            \"" + serialnumber + "\",\n" +
                "            \"0$" + certpw + "\"\n" +
                "        ],\n" +
                "        \"MessageUID\": \"" + messageUID + "\",\n" +
                "        \"SessionID\": \"edi.nhis.or.kr\"\n" +
                "    },\n" +
                "    \"hash\": \"\"\n" +
                "}";

            return cmd;
        }


        public static string SignDataCMS(string cn, string ou, string o, string c, string serial, string pw)
        {
            string messageUID = CreateMessageUID();
            string dn = "cn=" + cn + ",ou=" + ou + ",o=" + o + ",c=" + c;
            string cmd = "{\n" +
                "    \"protocolType\": \"general\",\n" +
                "    \"message\": {\n" +
                "        \"InterfaceName\": \"signDataCMS\",\n" +
                "        \"ParameterLength\": \"7\",\n" +
                "        \"Parameter\": [\n" +
                "            \"edi.nhis.or.kr:1443:8080\",\n" +
                "            \"1\",\n" +
                "            \"" + dn + "\",\n" +
                "            \"" + serial + "\",\n" +
                "            \"0$" + pw + "\",\n" +
                "            \"\",\n" +
                "            \"0\"\n" +
                "        ],\n" +
                 "        \"MessageUID\": \"" + messageUID + "\",\n" +
                "        \"SessionID\": \"edi.nhis.or.kr\"\n" +
                "    },\n" +
                "    \"hash\": \"\"\n" +
                "}";
            return cmd;
        }

        public static string GetPFXAccessableMediaList()
        {
            string messageUID = CreateMessageUID();
            string cmd = "{\n" +
                "    \"protocolType\": \"general\",\n" +
                "    \"message\": {\n" +
                "        \"InterfaceName\": \"getPFXAccessableMediaList\",\n" +
                "        \"ParameterLength\": \"0\",\n" +
                "        \"Parameter\": [],\n" +
                 "        \"MessageUID\": \"" + messageUID + "\",\n" +
                "        \"SessionID\": \"edi.nhis.or.kr\"\n" +
                "    },\n" +
                "    \"hash\": \"\"\n" +
                "}";
            return cmd;
        }

        public static string CheckPFXPwdWithFilter(string pfxcert, string password)
        {
            string encoded = pfxcert.Replace("\\", "\\\\").Replace("\"", "\\\"");
            string messageUID = CreateMessageUID();
            string cmd = "{\n" +
                "    \"protocolType\": \"general\",\n" +
                "    \"message\": {\n" +
                "        \"InterfaceName\": \"checkPFXPwdWithFilter\",\n" +
                "        \"ParameterLength\": \"5\",\n" +
                "        \"Parameter\": [\n" +
                "            \"" + encoded + "\",\n" +
                "            \"0$" + password + "\",\n" +
                "            \"20\",\n" +
                "            \"yessignCA Class 1:1.2.410.200005.1.1.1:1.2.410.200005.1.1.2:1.2.410.200005.1.1.4:1.2.410.200005.1.1.5,yessignCA Class 2:1.2.410.200005.1.1.1:1.2.410.200005.1.1.2:1.2.410.200005.1.1.4:1.2.410.200005.1.1.5,yessignCA Class 3:1.2.410.200005.1.1.1:1.2.410.200005.1.1.2:1.2.410.200005.1.1.4:1.2.410.200005.1.1.5,signGATE CA4:1.2.410.200004.5.2.1.1:1.2.410.200004.5.2.1.2:1.2.410.200004.5.2.1.7.1:1.2.410.200004.5.2.1.7.2:1.2.410.200004.5.2.1.7.3:1.2.410.200004.5.2.1.5.141:1.2.410.200004.5.2.1.6.141,signGATE CA5:1.2.410.200004.5.2.1.1:1.2.410.200004.5.2.1.2:1.2.410.200004.5.2.1.7.1:1.2.410.200004.5.2.1.7.2:1.2.410.200004.5.2.1.7.3:1.2.410.200004.5.2.1.5.141:1.2.410.200004.5.2.1.6.141,signGATE CA6:1.2.410.200004.5.2.1.1:1.2.410.200004.5.2.1.2:1.2.410.200004.5.2.1.7.1:1.2.410.200004.5.2.1.7.2:1.2.410.200004.5.2.1.7.3:1.2.410.200004.5.2.1.5.141:1.2.410.200004.5.2.1.6.141,SignKorea CA2:1.2.410.200004.5.1.1.3:1.2.410.200004.5.1.1.5:1.2.410.200004.5.1.1.7:1.2.410.200004.5.1.1.9:1.2.410.20004.5.1.1.9.2,SignKorea CA3:1.2.410.200004.5.1.1.3:1.2.410.200004.5.1.1.5:1.2.410.200004.5.1.1.7:1.2.410.200004.5.1.1.9:1.2.410.20004.5.1.1.9.2,SignKorea CA4:1.2.410.200004.5.1.1.3:1.2.410.200004.5.1.1.5:1.2.410.200004.5.1.1.7:1.2.410.200004.5.1.1.9:1.2.410.20004.5.1.1.9.2,CrossCertCA2:1.2.410.200004.5.4.1.1:1.2.410.200004.5.4.1.2:1.2.410.200004.5.4.1.101:1.2.410.200004.5.4.1.104:1.2.410.200004.5.4.1.2.410.200004.5.4.1.104,CrossCertCA3:1.2.410.200004.5.4.1.1:1.2.410.200004.5.4.1.2:1.2.410.200004.5.4.1.101:1.2.410.200004.5.4.1.104:1.2.410.200004.5.4.1.2.410.200004.5.4.1.104,CrossCertCA4:1.2.410.200004.5.4.1.1:1.2.410.200004.5.4.1.2:1.2.410.200004.5.4.1.101:1.2.410.200004.5.4.1.104:1.2.410.200004.5.4.1.2.410.200004.5.4.1.104,TradeSignCA2:1.2.410.200012.1.1.1:1.2.410.200012.1.1.3:1.2.410.200012.1.1.101:1.2.410.200012.1.1.103:1.2.410.200012.5.4.1.101:1.2.410.200012.5.4.1.103,TradeSignCA3:1.2.410.200012.1.1.1:1.2.410.200012.1.1.3:1.2.410.200012.1.1.101:1.2.410.200012.1.1.103:1.2.410.200012.5.4.1.101:1.2.410.200012.5.4.1.103,TradeSignCA4:1.2.410.200012.1.1.1:1.2.410.200012.1.1.3:1.2.410.200012.1.1.101:1.2.410.200012.1.1.103:1.2.410.200012.5.4.1.101:1.2.410.200012.5.4.1.103,INIPASS CA,yessignCA-Test Class 4,SignKorea Test CA5,signGATE FTCA06,CrossCertTestCA2,TradeSignCA2009Test2,INIPASS TEST CA2,subca,subca_02\",\n" +
                "            \"\"\n" +
                "        ],\n" +
                 "        \"MessageUID\": \"" + messageUID + "\",\n" +
                "        \"SessionID\": \"edi.nhis.or.kr\"\n" +
                "    },\n" +
                "    \"hash\": \"\"\n" +
                "}";
            return cmd;
        }

        public static string SignDataWithPFX(string pfxcert, string password)
        {
            string encoded = pfxcert.Replace("\\", "\\\\").Replace("\"", "\\\"");
            string messageUID = CreateMessageUID();
            string cmd = "{\n" +
                "    \"protocolType\": \"general\",\n" +
                "    \"message\": {\n" +
                "        \"InterfaceName\": \"signDataWithPFX\",\n" +
                "        \"ParameterLength\": \"5\",\n" +
                "        \"Parameter\": [\n" +
                "            \"\",\n" +
                "            \"" + encoded + "\",\n" +
                "            \"0$" + password + "\",\n" +
                "            \"0\",\n" +
                "            \"0\"\n" +
                "        ],\n" +
                 "        \"MessageUID\": \"" + messageUID + "\",\n" +
                "        \"SessionID\": \"edi.nhis.or.kr\"\n" +
                "    },\n" +
                "    \"hash\": \"\"\n" +
                "}";
            return cmd;
        }
    }
}
