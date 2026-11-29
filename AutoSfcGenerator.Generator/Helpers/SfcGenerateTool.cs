using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoSfcGenerator.Generator.Helpers
{
    public class SfcGenerateTool
    {

        private const string ActionExpression = "_retVal := OK;"; // Use := for nexeed action expression
        private const string ActionExpression2 = "_retVal2 := OK;";
        private const string ActionExpression3 = "_retVal3 := OK;";
        private const string ActionExpression4 = "_retVal4 := OK;";
        private const string ActionExpression5 = "_retVal5 := OK;";
        private const string ActionExpression6 = "_retVal6 := OK;";
        private const string ActionExpression7 = "_retVal7 := OK;";
        private const string ActionExpression8 = "_retVal8 := OK;";

        private const string RetVariable = "_retVal"; // Use := for nexeed _ret variable
        private const string RetVariable2 = "_retVal2";
        private const string RetVariable3 = "_retVal3";
        private const string RetVariable4 = "_retVal4";
        private const string RetVariable5 = "_retVal5";
        private const string RetVariable6 = "_retVal6";
        private const string RetVariable7 = "_retVal7";
        private const string RetVariable8 = "_retVal8";
        public static string GetBranchExpressionRet(int nodeCount) => nodeCount switch
        {
            -1 => ActionExpression,
            0 => ActionExpression,
            1 => ActionExpression2,
            2 => ActionExpression3,
            3 => ActionExpression4,
            4 => ActionExpression5,
            5 => ActionExpression6,
            6 => ActionExpression7,
            7 => ActionExpression8,
            _ => throw new ArgumentOutOfRangeException(nameof(nodeCount), "Unsupported node count for transition condition expression.")
        };
        public static string GetRetVariable(int nodeCount) => nodeCount switch
        {
            -1 => RetVariable,
            0 => RetVariable,
            1 => RetVariable2,
            2 => RetVariable3,
            3 => RetVariable4,
            4 => RetVariable5,
            5 => RetVariable6,
            6 => RetVariable7,
            7 => RetVariable8,
            _ => throw new ArgumentOutOfRangeException(nameof(nodeCount), "Unsupported node count for transition condition expression.")
        };
    }
}
