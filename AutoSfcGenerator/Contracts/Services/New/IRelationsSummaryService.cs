using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoSfcGenerator.Models;

namespace AutoSfcGenerator.Contracts.Services
{
 internal interface IRelationsSummaryService
 {
    RelationsSummaryResult Generate(string mermaidCode);
 }
}
