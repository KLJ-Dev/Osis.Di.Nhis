using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Osis.DI.Tools.WindowsService
{
    class Adapter_Con
    {
        private string rootUri;
        private Type typeInfo;

        public Adapter_Con(string conPath)
        {
            this.rootUri = string.Empty;
            this.typeInfo = GetDynamicDll(conPath);
        }
        public Adapter_Con(string rootUri, string conPath)
        {
            this.rootUri = rootUri;
            this.typeInfo = GetDynamicDll(conPath);
        }

        private Type GetDynamicDll(string conPath)
        {
            Type typeResult = null;
            try
            {
                // 1. DLL 로드
                Assembly asm = LoadAssemblyNoLock(conPath);

                // 2. Osis.Con.Info 클래스 타입 가져오기
                typeResult = asm.GetType("Osis.Con.Info");
                if (typeResult == null)
                    throw new TypeLoadException("Osis.Con.Info 타입을 찾을 수 없습니다.");
            }
            catch { throw; }
            return typeResult;
        }

        // 원본 DLL을 잠그지 않고 로드
        private Assembly LoadAssemblyNoLock(string path)
        {
            byte[] bytes;
            using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read,
                                                  FileShare.ReadWrite | FileShare.Delete))
            {
                bytes = new byte[fs.Length];
                fs.Read(bytes, 0, bytes.Length);
            }

            return Assembly.Load(bytes);
        }
        public Dictionary<string, object> GetDic()
        {
            try
            {
                // 1. GetDic() 메서드 가져오기
                MethodInfo method = this.typeInfo.GetMethod("GetDic", BindingFlags.Public | BindingFlags.Static);
                if (method == null)
                    throw new MissingMethodException("GetDic() 메서드를 찾을 수 없습니다.");

                // 2. 메서드 실행
                var result = method.Invoke(null, null) as Dictionary<string, object>;
                if (result == null)
                    throw new InvalidOperationException("GetDic() 반환값이 null입니다.");

                // 3. rootUri 값이 있으면 INFO 안의 ROOT_URI 수정
                if (!string.IsNullOrEmpty(this.rootUri) && result.ContainsKey("INFO"))
                {
                    var info = result["INFO"] as Dictionary<string, object>;
                    if (info != null)
                    {
                        if (info.ContainsKey("ROOT_URI"))
                        {
                            info["ROOT_URI"] = this.rootUri; // ✅ 기존 값 갱신
                        }
                        else
                        {
                            info.Add("ROOT_URI", this.rootUri); // ✅ 없으면 새로 추가
                        }
                    }
                }

                return result;
            }
            catch { throw; }
        }

    }
}
