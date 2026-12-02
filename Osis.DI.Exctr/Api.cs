using System;
using Osis.DI.Con.Common;

namespace Osis.DI.Exctr
{
    public partial class Api
    {
        public static string Execute(string commandString)
        {
            Result executeResult = new Result();
            try
            {
                ParameterList inputParameters = Common.CommandParser.Extract(commandString);
                executeResult = Common.CommandValidator.Validate(inputParameters);
                if (executeResult.success)
                {
                    ParameterList validatedParameters = (ParameterList)executeResult.data;
                    executeResult = Common.CommandExecuter.Execute(
                        executeResult.orgCd, executeResult.svcCd, validatedParameters);
                }
            }
            catch (Exception e)
            {
                executeResult.success = false;
                executeResult.data = e.Message;
            }
            return executeResult.toXml();
        }
    }
}
