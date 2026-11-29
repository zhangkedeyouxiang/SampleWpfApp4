using System;
using System.Collections.Generic;
using AutoSfcGenerator.Core.Models;

namespace AutoSfcGenerator.Models;

public class RelationsSummaryResult
{
    // 这里复用你原有的 RelationsSummaryRow 类
    public IReadOnlyList<RelationsSummaryRow> Rows { get; init; } = Array.Empty<RelationsSummaryRow>();

    public RelationsSummaryResult(IReadOnlyList<RelationsSummaryRow> rows)
    {
        Rows = rows ?? Array.Empty<RelationsSummaryRow>();
    }
}