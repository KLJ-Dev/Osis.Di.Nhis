using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Osis.DI.Tools.Wss.AnysignCert.Cert.Common.Wss.Comwel
{
    public class WssCmds
    {
        public static string CreateMessageUID()
        {
            DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            long timestamp = (long)(DateTime.UtcNow - epoch).TotalMilliseconds;

            return timestamp.ToString();
        }

        public static string SetAttributeInfo()
        {
            string messageUID = CreateMessageUID();
            string cmd = "{\n" +
                "    \"protocolType\": \"general\",\n" +
                "    \"message\": {\n" +
                "        \"InterfaceName\": \"setAttributeInfo\",\n" +
                "        \"ParameterLength\": \"8\",\n" +
                "        \"Parameter\": [\n" +
                "            \"check_Version=1.1.4.4\",\n" +
                "            \"put_LicenseN=30820a3406092a864886f70d010702a0820a2530820a21020101310b300906052b0e03021a05003082039c06092a864886f70d010701a082038d04820389313a746f74616c2e636f6d77656c2e6f722e6b723a67657443657274547265652c6765744d656469614c6973742c7369676e44617461434d532c73657449644e756d2c76657269667950617373776f72642c766572696679436572742c766572696679436572744f776e65722c766572696679526f6f744361436572742c64656c65746543657274696669636174652c6368616e67654365727450617373776f72642c636865636b5046585077642c696d706f7274436572742c6578706f7274436572742c676574504658466f6c6465724c6973742c73617665436572742c626c6f636b446563436f6e7374616e742c7265717565737443657274696669636174652c72656e657743657274696669636174652c7265766f6b6543657274696669636174652c656e76656c6f7049644e756d2c676574566964496e666f2c7365744c616e67756167652c696e7374616c6c43657274696669636174652c736574497373756572436f6e766572745461626c652c736574506f6c696379436f6e766572745461626c652c656e76656c6f7065446174615769746850454d2c656e76656c6f70654461746157697468436572742c656e76656c6f706544617461576974685061737377642c6465456e76656c6f70654461746157697468436572742c6465456e76656c6f706544617461576974685061737377642c6765744c6173744c6f636174696f6e2c6c6f67696e504b4353313146726f6d496e6465782c6c6f67696e504b4353313146726f6d4e616d652c676574504b4353313144656661756c7450726f76696465722c7369676e44617461576974685046582c67657450465841636365737361626c654d656469614c6973742c7769662c66696e616c697a65504b4353313146726f6d4e616d652c696e697469616c697a65504b4353313146726f6d4e616d652c68736d4472697665724d616e616765722c636865636b50617373776f72644c656e2c67657443657274496e666f45782c6765744361636865436572744c6f636174696f6e2c626c6f636b456e632c626c6f636b44656345782c67657450465841636365737361626c654d656469614c697374496e636c75646553797374656d44726976652c676574504658466f6c6465724c697374496e636c75646553797374656d44726976652c676574466f6c6465724c697374496e636c75646553797374656d44726976652c656e76656c6f7049644e756d2c616e797369676e6c697465a0820467308204633082034ba003020102020107300d06092a864886f70d01010505003077310b3009060355040613024b52311e301c060355040a1315536f6674666f72756d20436f72706f726174696f6e3121301f06035504031318536f6674666f72756d20526f6f7420417574686f726974793125302306092a864886f70d010901161663616d617374657240736f6674666f72756d2e636f6d301e170d3034303431393030303030305a170d3333303131333030303030305a308192310b3009060355040613024b52311e301c060355040a1315536f6674666f72756d20436f72706f726174696f6e311e301c060355040b1315536563757269747920524e44204469766973696f6e311c301a06035504031313536f6674666f72756d205075626c69632043413125302306092a864886f70d010901161663616d617374657240736f6674666f72756d2e636f6d30820121300d06092a864886f70d01010105000382010e00308201090282010043340b4e1f2f30d6634c818e9fa4b35c199e0628503dbe0d1f5ad2c05890a918408dc330c991083bc7cdfc50021303c04afab4cb522d22fced11d1be6559835f1f000d466120cff97a2a80e4fdf972ac127f9bb8e8ddb84974323e4cb822c5f15b22f82da3de6ef61a0b6798ca49a85af3d8f8298912b4d26411e2e1635c081a3306931716c5e56b279c4d36068a4b645c10aa582693086e14132ba67fb03526312790261f9c641993e2ffc3fd9e8df3efebfddecd722e874d6366ad1252ac0d8bddb5674533cc2717a7342e5cfb18f8a301e7196ca33d6c3bb7e1f1e4bee34f5358af6ae0fd52a9fc3bdd4925f5eab7db6628e24738f6c882bb0aaa0e10afbf0203010001a381de3081db301f0603551d2304183016801409b5e27e7d2ac24a8f56bb67accebb93f5318fd3301d0603551d0e041604142e49ab278ae8c8af977537de8b74bb240e0d275f300e0603551d0f0101ff04040302010630120603551d130101ff040830060101ff02010030750603551d1f046e306c306aa068a06686646c6461703a2f2f6c6461702e736f6674666f72756d2e636f6d3a3338392f434e3d58656375726543524c505542432c4f553d536563757269747920524e44204469766973696f6e2c4f3d536f6674666f72756d20436f72706f726174696f6e2c433d4b52300d06092a864886f70d010105050003820101003ce700a0492b225b1665d9c73d84c34f7a5faad7b397ed49231f030e4e0e91953a607bd9006425373d490ef3ba1cf47810ca8c22fabe0c609f93823efdede64744458e910267f9f857c907318e286da6c131c9dd5fada43fd8cfdf6bd1b1b239338cea83eb6b6893b88fbcfd8e86a677b7270ad96be5a82b40569efc2dda6df4bcd642d067183186d6cace6c8f73b80f30b57acb3bcd5cbbc51307922d5edb38cb0d90c3917a8e37534183ba10f403c1c034287f39442df795050f39d78ddad97da8a43f02d7641549af9b5d68908e49faa8a1597cfed4a43baadd42c8fe4fd44c96d314df56147b8a7fa6ba65ffdee9ed3a5da52ef9ac7f9ca5afb633e1ccdf31820202308201fe020101307c3077310b3009060355040613024b52311e301c060355040a1315536f6674666f72756d20436f72706f726174696f6e3121301f06035504031318536f6674666f72756d20526f6f7420417574686f726974793125302306092a864886f70d010901161663616d617374657240736f6674666f72756d2e636f6d020107300906052b0e03021a0500a05d301806092a864886f70d010903310b06092a864886f70d010701301c06092a864886f70d010905310f170d3231313230313033323830325a302306092a864886f70d010904311604149bd8793b7e695583a60c7f78fabba86273e56cc3300d06092a864886f70d010101050004820100196c771c5956934ee4818ca74cebaa44e792254ae0999cf0d2443b9f343266c5c0287e49701ad712f1f20b663e44150584198055b20e32e2d23c344b923399c8bf74558f98d1e67ffbc86216b006bc896bb07bf48ff9c440f864bbf9715f09fe1ce3f9510b2bd96f7ff16f8ee7f85cefee1f0a896a7fec7cdc79293a7224778db928ca163df15d3f69393df06d24c32e022e955285c7eacc10753b4b70c32b2bc3ff863399e87ff8654b7c3884e3442ae772c5989a5dd42bd0a94158a7bb66bcc0508eb4e34a113f0504105dede53296da639d15a8b5873f1685832e912631115fd0b5e453704666af9c236cf2d371afc2c4945d10a93e6a9e319e4422c2d130\",\n" +
                "            \"put_License2N=308209a2020101310f300d06096086480165030402010500308203c006092a864886f70d010701a08203b1048203ad313a746f74616c2e636f6d77656c2e6f722e6b723a616e796365727472656c61792c616e797369676e6c6974652c67657443657274506174682c67657443657274547265652c6765744d656469614c6973742c7369676e44617461434d532c73657449644e756d2c76657269667950617373776f72642c766572696679436572742c766572696679436572744f776e65722c766572696679526f6f744361436572742c64656c65746543657274696669636174652c6368616e67654365727450617373776f72642c636865636b5046585077642c696d706f7274436572742c6578706f7274436572742c676574504658466f6c6465724c6973742c73617665436572742c626c6f636b446563436f6e7374616e742c7265717565737443657274696669636174652c72656e657743657274696669636174652c7265766f6b6543657274696669636174652c656e76656c6f7049644e756d2c676574566964496e666f2c7365744c616e67756167652c696e7374616c6c43657274696669636174652c736574497373756572436f6e766572745461626c652c736574506f6c696379436f6e766572745461626c652c656e76656c6f7065446174615769746850454d2c656e76656c6f70654461746157697468436572742c656e76656c6f706544617461576974685061737377642c6465456e76656c6f70654461746157697468436572742c6465456e76656c6f706544617461576974685061737377642c6765744c6173744c6f636174696f6e2c6c6f67696e504b4353313146726f6d496e6465782c6c6f67696e504b4353313146726f6d4e616d652c676574504b4353313144656661756c7450726f76696465722c7369676e44617461576974685046582c67657450465841636365737361626c654d656469614c6973742c7769662c66696e616c697a65504b4353313146726f6d4e616d652c696e697469616c697a65504b4353313146726f6d4e616d652c68736d4472697665724d616e616765722c636865636b50617373776f72644c656e2c67657443657274496e666f45782c6765744361636865436572744c6f636174696f6e2c626c6f636b456e632c626c6f636b44656345782c67657450465841636365737361626c654d656469614c697374496e636c75646553797374656d44726976652c73656c65637446696c652c676574504658466f6c6465724c697374496e636c75646553797374656d44726976652c676574466f6c6465724c697374496e636c75646553797374656d44726976652c656e76656c6f7049644e756da08204443082044030820328a003020102020107300d06092a864886f70d01010b0500304e310b3009060355040613026b723110300e060355040a0c074873656375726531173015060355040b0c0e48616e636f6d53656375726543413114301206035504030c0b536f6674666f72756d4341301e170d3138303930353035323332365a170d3438303832383034333034375a304f310b3009060355040613026b723110300e060355040a0c074873656375726531153013060355040b0c0c48616e636f6d5365637572653117301506035504030c0e487365637572654c6963656e736530820122300d06092a864886f70d01010105000382010f003082010a0282010100a31b364e34ca1ba831538813135e6c5818e7ec839e69613abf47485cee19d8b07a8bb8b0cb34ede15e14759f4b059817e6bed308b0d93ccb17dac90f1210312bdcc759f6407e882d0e2d9f423e4caa0bff22620069d4fbd19cb222404ff1cda7c5a3cc21f23aef5a1cf616e5c2984a04b978e28e4625c89d5a547aa8b6c160395488a8f22903dcd8ee7dff7e972d2d0030169b8f87316a09d1dd42d349e0a4b969993437f5a640004b8b97a6df8e13d8898d77da754eed62cb967672bbda109478709b05e16406d132d6f1da2e9775baa0ea095e1a0de3b48708668280275f402ff9a9087ae4d1da976a0a5bade5b222779c663a0cfcb8bfa473591280cbe56d0203010001a382012630820122301f0603551d230418301680140d6ec152449f866599a563278a7bdf2efee36b24301d0603551d0e04160414b241f363cd4cfa2f0ce87d26652034baa0f8c57f300e0603551d0f0101ff0404030206c030150603551d20040e300c300a06082a831a868d21020230090603551d130402300030630603551d1f045c305a3058a056a05486526c6461703a2f2f3139322e3136382e31302e38303a3338392f636e3d63612c206f3d736f6674666f72756d2c20633d6b723f63657274696669636174655265766f636174696f6e6c6973743b62696e617279303606082b06010505070101042a3028302606082b06010505073001861a687474703a2f2f3139322e3136382e31302e33303a3230313033301106096086480186f84201010404030205a0300d06092a864886f70d01010b050003820101000f4bac5381e9806f26076886ba6c023a7bc9cb2ec7e50e27fed409e24c595ed4bdfb1ded360e815674d6f1abaa2870791536c5897dd84ba10fbcb4084766b9412f7e8141c885052f287ea030a70aae0e32598ecb1f3811394cb55b3566c834d841a5354be1300ae3765cd63313663138009db8ce17a2cd062428e21dfe10af35a0289e04ddfa4977bd3483de652c204a5e884fbd53001cd6603943a179448e726188cc9d140c64832d17715122d4c95663c0d1daf9caa866b83ba930bbafa381111104569bc3192469b5cc169c7fece89f0a0d32b7f38980df26aaefd10bc1517aa0e01861dacfc02b8bf41572655b2c5e465330ca8cca684b6c28c6a5e696943182017e3082017a0201013053304e310b3009060355040613026b723110300e060355040a0c074873656375726531173015060355040b0c0e48616e636f6d53656375726543413114301206035504030c0b536f6674666f72756d4341020107300d06096086480165030402010500300d06092a864886f70d0101010500048201001a7c811f0ca580dc07eea20a144b6c6cdf621202a8221678d2269ecc80a06111e6ea78553649a302206bdfd182ee30de20e321d9457a21f73f70bf15cad8bc609f5a4acb2eac0bcc9f1c5e9920cf5e3b9aa468ab6f98dab2265d7d70146be017c905c6db456845294d997c68bf1926fe7a11da45af4da00d72cba2bdb3f4dc635305f06d7521badb1b5817edea3eff60294a755b3bc5e8f65ebc9510b880c777f5c4d5261788eced7589a55a2768bb02b45bc6405cec72dcbbdcbc33273beac0890d7b961aff47c435f493d2609a77582ea88800d172ebedbec92f4309710d8236ae76de7bda7d21da0e45512ae0ec4f0f90d80402197104988b597932f9b7b8\",\n" +
                "            \"put_StorageN=HARD,REMOVABLE,SMARTCERT,MOBISIGN,MPHONE,PKCS11,ICCARD,USBTOKEN,CSP,SECUREDISK\",\n" +
                "            \"put_LanguageN=ko-KR\",\n" +
                "            \"put_CharsetN=utf-8\",\n" +
                "            \"put_ProxyUsageN=\",\n" +
                "            \"put_TransKeyN=\"\n" +
                "        ],\n" +
                "        \"MessageUID\": \"" + messageUID + "\",\n" +
                "        \"SessionID\": \"total.comwel.or.kr\"\n" +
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
                "        \"SessionID\": \"total.comwel.or.kr\"\n" +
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
                "        \"SessionID\": \"total.comwel.or.kr\"\n" +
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
                "        \"SessionID\": \"total.comwel.or.kr\"\n" +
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
                "        \"SessionID\": \"total.comwel.or.kr\"\n" +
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
                "        \"SessionID\": \"total.comwel.or.kr\"\n" +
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
                "        \"SessionID\": \"total.comwel.or.kr\"\n" +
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
                "        \"SessionID\": \"total.comwel.or.kr\"\n" +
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
                "        \"SessionID\": \"total.comwel.or.kr\"\n" +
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
        //        "        \"SessionID\": \"total.comwel.or.kr\"\n" +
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
                "        \"SessionID\": \"total.comwel.or.kr\"\n" +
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
                "            \"total.comwel.or.kr:443:8080\",\n" +
                "            \"1\",\n" +
                "            \"" + dn + "\",\n" +
                "            \"" + serial + "\",\n" +
                "            \"0$" + pw + "\",\n" +
                "            \"INJEUNGSEO\",\n" +
                "            \"12\"\n" +
                "        ],\n" +
                 "        \"MessageUID\": \"" + messageUID + "\",\n" +
                "        \"SessionID\": \"total.comwel.or.kr\"\n" +
                "    },\n" +
                "    \"hash\": \"\"\n" +
                "}";
            return cmd;
        }

        public static string SetIdNum(string aId_num)
        {
            string messageUID = CreateMessageUID();
            string cmd = "{\n" +
                "    \"protocolType\": \"general\",\n" +
                "    \"message\": {\n" +
                "        \"InterfaceName\": \"setIdNum\",\n" +
                "        \"ParameterLength\": \"1\",\n" +
                "        \"Parameter\": [\n" +
                "            \""+ aId_num + "\"\n" +
                "        ],\n" +
                 "        \"MessageUID\": \"" + messageUID + "\",\n" +
                "        \"SessionID\": \"total.comwel.or.kr\"\n" +
                "    },\n" +
                "    \"hash\": \"\"\n" +
                "}";
            return cmd;
        }

        public static string EnvelopIdNum(string cn, string ou, string o, string c, string serial, string pw)
        {
            string messageUID = CreateMessageUID();
            string dn = "cn=" + cn + ",ou=" + ou + ",o=" + o + ",c=" + c;
            string cmd = "{\n" +
                "    \"protocolType\": \"general\",\n" +
                "    \"message\": {\n" +
                "        \"InterfaceName\": \"envelopIdNum\",\n" +
                "        \"ParameterLength\": \"6\",\n" +
                "        \"Parameter\": [\n" +
                "            \"total.comwel.or.kr:443:8080\",\n" +
                "            \"1\",\n" +
                "            \"" + dn + "\",\n" +
                "            \"" + serial + "\",\n" +
                "            \"0$" + pw + "\",\n" +
                "            \"-----BEGIN CERTIFICATE-----\\n" +
                "MIIEizCCA3OgAwIBAgIBCjANBgkqhkiG9w0BAQsFADBcMQswCQYDVQQGEwJLUjEU\\n" +
                "MBIGA1UECgwLSEFOQ09NIFdJVEgxHjAcBgNVBAsMFVNlY3VyaXR5IFJuRCBEaXZp\\n" +
                "c2lvbjEXMBUGA1UEAwwOSEFOQ09NIFdJVEggQ0EwHhcNMjQwNjE4MDgwOTU5WhcN\\n" +
                "MzQwNjE2MDgwOTU5WjBIMQswCQYDVQQGEwJLUjETMBEGA1UECgwKSGFuY29tV2l0\\n" +
                "aDEQMA4GA1UECwwHZGV2X29wczESMBAGA1UEAwwJaHdpdGhDZXJ0MIIBIjANBgkq\\n" +
                "hkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEA0DMS6+g+B/WvqKyf+oFFXJR/tzr95cU+\\n" +
                "g7f/r2Eu5Q8o4UsLucHeYd0WnV/lzJFATfxWNlQmYw/sU2yIU5FL9rvtktA3UM66\\n" +
                "qdF8glfi3ieDxXHGkApq869EOlwDP5QBSZU9cofg7dmSc2oWbfyOMqLdg0gPdoyv\\n" +
                "SqfPx7WDmMbxtp26ODaKFs0VBkeKhd3P6Hf6mtymeM2RfsqwCIs3WLKfcDiUYnXT\\n" +
                "VGzXen8N0mcscDMplo7W8r5MmhWmLA4SFj2MVqenr01mQddjuZuJOueN8+JVOK++\\n" +
                "epk+o3p72QHoBGxs5srloBc93B3fQ8yrMXLr6jjgk4JlU7HYE5tGXQIDAQABo4IB\\n" +
                "ajCCAWYwaQYDVR0jBGIwYIAUgkNgIk5vXcofTHpAUPoBrAB90LmhRaRDMEExCzAJ\\n" +
                "BgNVBAYTAktSMRQwEgYDVQQKDAtIQU5DT00gV0lUSDEcMBoGA1UEAwwTSEFOQ09N\\n" +
                "IFdJVEggUm9vdCBDQYIBAjAdBgNVHQ4EFgQUC/xL0Z4wTS5MFr8EeRuUmgeQ+KIw\\n" +
                "DgYDVR0PAQH/BAQDAgSwMBYGA1UdIAQPMA0wCwYJKoMajJwIAQEBMAkGA1UdEwQC\\n" +
                "MAAwWwYDVR0fBFQwUjBQoE6gTIZKbGRhcDovL2xkYXAuaGFuY29td2l0aC5jb206\\n" +
                "Mzg5L289aGFuY29ud2l0aCxjPWtyP2NlcnRpZmljYXRlUmV2b2NhdGlvbmxpc3Qw\\n" +
                "NwYIKwYBBQUHAQEEKzApMCcGCCsGAQUFBzABhhtodHRwczovL29jc3AuaGFuY29t\\n" +
                "d2l0aC5jb20wEQYJYIZIAYb4QgEBBAQDAgWgMA0GCSqGSIb3DQEBCwUAA4IBAQBN\\n" +
                "w2Q/TL3Eq8KnrhRItgfUEBfnDu6KNLVyr1K96w/CVFmXd/V5rjtXKAbF7HCkOK5c\\n" +
                "jyHmtfDrKrJ1EhDx/nGAGJyFwJDUSZm6RA7cIHzccTh0qtXOFimZAWDBfHBdKYR8\\n" +
                "lMFgC4p9ozviF0wF1CUK8OlVbmkaJSOG+9KlWOoefDaXCP7OtHjDc8SuzNIw3Zt9\\n" +
                "/FiQqGUKj/5OYwf+WsDdY+U9UO5lQf4rQ9Y3cAupgFbkaOrz+ABKUl8Lw1Ph5USQ\\n" +
                "vBZBJbHqgEQS57BU5NDFHeWIOXRiMLEyTGsqRIu8X9E5qAcK3wqJmwelLJvdgznr\\n" +
                "21if+F5ocllw0NpMWHmp\\n" +
                "-----END CERTIFICATE-----\"\n" +
                "        ],\n" +
                "        \"MessageUID\": \"" + messageUID + "\",\n" +
                "        \"SessionID\": \"total.comwel.or.kr\"\n" +
                "    },\n" +
                "    \"hash\": \"\"\n" +
                "}";
            return cmd;
        }

        public static string EnvelopIdNumWithPfx(string pfxpath, string serial, string pw)
        {
            string messageUID = CreateMessageUID();
            // pfxpath 가 "C:\Users\gudtk\…\파일.pfx" 라면…
            var safePath = pfxpath.Replace("\\", "\\\\");
            string cmd = "{\n" +
                "    \"protocolType\": \"general\",\n" +
                "    \"message\": {\n" +
                "        \"InterfaceName\": \"envelopIdNumWithPFX\",\n" +
                "        \"ParameterLength\": \"3\",\n" +
                "        \"Parameter\": [\n" +
                "            \"" + safePath + "\",\n" +
               "            \"0$" + pw + "\",\n" +
               "            \"-----BEGIN CERTIFICATE-----\\n" +
                "MIIEizCCA3OgAwIBAgIBCjANBgkqhkiG9w0BAQsFADBcMQswCQYDVQQGEwJLUjEU\\n" +
                "MBIGA1UECgwLSEFOQ09NIFdJVEgxHjAcBgNVBAsMFVNlY3VyaXR5IFJuRCBEaXZp\\n" +
                "c2lvbjEXMBUGA1UEAwwOSEFOQ09NIFdJVEggQ0EwHhcNMjQwNjE4MDgwOTU5WhcN\\n" +
                "MzQwNjE2MDgwOTU5WjBIMQswCQYDVQQGEwJLUjETMBEGA1UECgwKSGFuY29tV2l0\\n" +
                "aDEQMA4GA1UECwwHZGV2X29wczESMBAGA1UEAwwJaHdpdGhDZXJ0MIIBIjANBgkq\\n" +
                "hkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEA0DMS6+g+B/WvqKyf+oFFXJR/tzr95cU+\\n" +
                "g7f/r2Eu5Q8o4UsLucHeYd0WnV/lzJFATfxWNlQmYw/sU2yIU5FL9rvtktA3UM66\\n" +
                "qdF8glfi3ieDxXHGkApq869EOlwDP5QBSZU9cofg7dmSc2oWbfyOMqLdg0gPdoyv\\n" +
                "SqfPx7WDmMbxtp26ODaKFs0VBkeKhd3P6Hf6mtymeM2RfsqwCIs3WLKfcDiUYnXT\\n" +
                "VGzXen8N0mcscDMplo7W8r5MmhWmLA4SFj2MVqenr01mQddjuZuJOueN8+JVOK++\\n" +
                "epk+o3p72QHoBGxs5srloBc93B3fQ8yrMXLr6jjgk4JlU7HYE5tGXQIDAQABo4IB\\n" +
                "ajCCAWYwaQYDVR0jBGIwYIAUgkNgIk5vXcofTHpAUPoBrAB90LmhRaRDMEExCzAJ\\n" +
                "BgNVBAYTAktSMRQwEgYDVQQKDAtIQU5DT00gV0lUSDEcMBoGA1UEAwwTSEFOQ09N\\n" +
                "IFdJVEggUm9vdCBDQYIBAjAdBgNVHQ4EFgQUC/xL0Z4wTS5MFr8EeRuUmgeQ+KIw\\n" +
                "DgYDVR0PAQH/BAQDAgSwMBYGA1UdIAQPMA0wCwYJKoMajJwIAQEBMAkGA1UdEwQC\\n" +
                "MAAwWwYDVR0fBFQwUjBQoE6gTIZKbGRhcDovL2xkYXAuaGFuY29td2l0aC5jb206\\n" +
                "Mzg5L289aGFuY29ud2l0aCxjPWtyP2NlcnRpZmljYXRlUmV2b2NhdGlvbmxpc3Qw\\n" +
                "NwYIKwYBBQUHAQEEKzApMCcGCCsGAQUFBzABhhtodHRwczovL29jc3AuaGFuY29t\\n" +
                "d2l0aC5jb20wEQYJYIZIAYb4QgEBBAQDAgWgMA0GCSqGSIb3DQEBCwUAA4IBAQBN\\n" +
                "w2Q/TL3Eq8KnrhRItgfUEBfnDu6KNLVyr1K96w/CVFmXd/V5rjtXKAbF7HCkOK5c\\n" +
                "jyHmtfDrKrJ1EhDx/nGAGJyFwJDUSZm6RA7cIHzccTh0qtXOFimZAWDBfHBdKYR8\\n" +
                "lMFgC4p9ozviF0wF1CUK8OlVbmkaJSOG+9KlWOoefDaXCP7OtHjDc8SuzNIw3Zt9\\n" +
                "/FiQqGUKj/5OYwf+WsDdY+U9UO5lQf4rQ9Y3cAupgFbkaOrz+ABKUl8Lw1Ph5USQ\\n" +
                "vBZBJbHqgEQS57BU5NDFHeWIOXRiMLEyTGsqRIu8X9E5qAcK3wqJmwelLJvdgznr\\n" +
                "21if+F5ocllw0NpMWHmp\\n" +
                "-----END CERTIFICATE-----\"\n" +
                "        ],\n" +
                "        \"MessageUID\": \"" + messageUID + "\",\n" +
                "        \"SessionID\": \"total.comwel.or.kr\"\n" +
                "    },\n" +
                "    \"hash\": \"\"\n" +
                "}";
            return cmd;
        }



        public static string GetVidInfo()
        {
            string messageUID = CreateMessageUID();
            string cmd = "{\n" +
                "    \"protocolType\": \"general\",\n" +
                "    \"message\": {\n" +
                "        \"InterfaceName\": \"getVidInfo\",\n" +
                "        \"ParameterLength\": \"0\",\n" +
                 "        \"Parameter\": [],\n" +
                 "        \"MessageUID\": \"" + messageUID + "\",\n" +
                "        \"SessionID\": \"total.comwel.or.kr\"\n" +
                "    },\n" +
                "    \"hash\": \"\"\n" +
                "}";
            return cmd;
        }

        public static string ImportCertFromPFX(string certInfo, string certpw)
        {
            string messageUID = CreateMessageUID();
            // Parameter 배열의 마지막 항목 뒤 쉼표(,) 제거
            string cmd = "{\n" +
                "  \"protocolType\": \"general\",\n" +
                "  \"message\": {\n" +
                "    \"InterfaceName\": \"importCertFromPFX\",\n" +
                "    \"ParameterLength\": \"11\",\n" +
                "    \"Parameter\": [\n" +
                "      \"2000\",\n" +
                "      \"" + certpw + "\",\n" +
                "      \"" + certpw + "\",\n" +
                "      \"" + certInfo + "\",\n" +
                "      \"\",\n" +
                "      \"\",\n" +
                "      \"\",\n" +
                "      \"\",\n" +
                "      \"\",\n" +
                "      \"1\",\n" +
                "      \"0\"\n" +   // ← 쉼표 제거
                "    ],\n" +
                "    \"MessageUID\": \"" + messageUID + "\",\n" +
                "    \"SessionID\": \"total.comwel.or.kr\"\n" +
                "  },\n" +
                "  \"hash\": \"\"\n" +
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
                "        \"SessionID\": \"total.comwel.or.kr\"\n" +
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
                "        \"SessionID\": \"total.comwel.or.kr\"\n" +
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
                     "        \"SessionID\": \"total.comwel.or.kr\"\n" +
                "    },\n" +
                "    \"hash\": \"\"\n" +
                "}";
            return cmd;
        }
    }
}
