using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Osis.DI.Tools.Https
{
    public class Headers
    {
        private Dictionary<string, string> headerDic;
        

        public Headers()
        {
            this.headerDic = new Dictionary<string, string>();
        }

        public void Add(string key, string value)
        { 
            if (string.IsNullOrEmpty(key))
                throw new ArgumentNullException("key");

            this.headerDic.Add(key, value);
        }
        
        internal Dictionary<string,string> GetHeaderDic()
        {
            return headerDic;
        }
    }
}
