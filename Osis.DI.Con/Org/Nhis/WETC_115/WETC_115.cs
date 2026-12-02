using System;
using System.Collections.Generic;
using System.Data;
using Osis.DI.Con.Common;
using Osis.DI.Con.Nhis.Common;

namespace Osis.DI.Con.Nhis
{
    /// <summary>
    /// 개발자 전용 상세조회 단계. 로그인과 문서 목록 조회는 수행하지 않는다.
    /// WETC_111이 WETC_110의 결과(DataRow, 사업장 정보)를 주입한다.
    /// 따라서 독립 API 서비스로 자동 등록하지 않는다 (서비스정의서: 개발자 전용).
    /// </summary>
    public partial class WETC_115 : IService
    {
        private Dictionary<string, string> _companyInfo;
        private List<DataRow> _documentRows;

        public string code { get { return "WETC_115"; } }
        public ParameterList paramters { get; private set; }
        public WorkFlow workFlow { get; private set; }
        public AuthManager AuthManager { get; private set; }

        public WETC_115() : this(new AuthManager()) { }

        public WETC_115(AuthManager authManager)
        {
            if (authManager == null) throw new ArgumentNullException("authManager");
            AuthManager = authManager;
            paramters = CreateParameters();
            workFlow = CreateWorkFlow();
        }

        /// <summary>WETC_110의 받은문서 목록과 사업장정보를 별도 HTTP 요청 없이 전달받는다.</summary>
        internal WETC_115(AuthManager authManager, Dictionary<string, string> companyInfo, DataRowCollection rows)
            : this(authManager)
        {
            if (companyInfo == null) throw new ArgumentNullException("companyInfo");
            if (rows == null) throw new ArgumentNullException("rows");
            _companyInfo = companyInfo;
            _documentRows = new List<DataRow>();
            foreach (DataRow row in rows) _documentRows.Add(row);
        }
    }
}
