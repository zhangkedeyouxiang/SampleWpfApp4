//using AutoSfcGenerator.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoSfcGenerator.Core.Models;

namespace AutoSfcGenerator.Parse.Services.Helpers
{
     public class MermaidGenerate
    {
            public string GenerateMermaidFlowchart(List<RelationsSummaryRow> steps,float Timefilter)
        {

            //check Timefilter value
            var timeFilterValue = 0.0;
            if (Timefilter > 0)
            {
                timeFilterValue = Timefilter;
            }
            else
            {
                timeFilterValue = 5.0; // default value
            }
            StringBuilder mermaid = new StringBuilder();
            mermaid.AppendLine("graph TD");

            // use for save the unique nodes,prevent duplicate definition
            HashSet<string> definedNodes = new HashSet<string>();

            // 1. define all unique nodes
            foreach (var step in steps)
            {
                if (definedNodes.Add(step.UniqueId))
                {
                    mermaid.AppendLine($"    {step.UniqueId}[{step.BMK}]");
                }
            }

            
            mermaid.AppendLine("");
            // 2. creat relations=
                // used to track steps that have been used to prerequisites, to prevent duplication
            var availableSteps = steps.OrderBy(s => s.StartTime).ToList();
            foreach (var currentStep in steps.OrderBy(s => s.StartTime))
            {
                if (currentStep.Relations == 0)
                {
                   // start node ,not prerequisites, directly skip connection
                   continue;
                }
                 // Find all possible 'preceding' steps, which are the RelationName of currentStep
                 // And whose end time is adjacent to or overlaps with the start time of currentStep
                 // Used to record processed UniqueIds to avoid generating duplicate connections
                 HashSet<string> processedSteps = new HashSet<string>();

                // if current step has been processed, then jump
                if (processedSteps.Contains(currentStep.UniqueId))
                {
                   continue;
                }

                // Find potential prerequisite steps in availableSteps
                // First, filter all prerequisite steps that meet the criteria
                 var potentialPredecessorSteps = availableSteps
                     .Where(prevStep =>
                         prevStep.ObjectNameActionIoName == currentStep.RelationName &&
                         Math.Abs(prevStep.EndTime - currentStep.StartTime) < timeFilterValue
                     ).OrderBy(s => Math.Abs(s.EndTime - currentStep.StartTime)) // Prefer the one whose end time is closest to the current start time
                     .ToList();
                     

                // mark current step as processed
                processedSteps.Add(currentStep.UniqueId);

                if (potentialPredecessorSteps.Any())
                {
                        // linear relation or single source: only take the most matching one
                         var bestPrevStep = potentialPredecessorSteps.FirstOrDefault();
                         if (bestPrevStep != null)
                         {
                             //mermaid.AppendLine($"    {bestPrevStep.BMK} --> {currentStep.BMK}");
                             mermaid.AppendLine($"    {bestPrevStep.UniqueId} --> {currentStep.UniqueId}");
                             //mermaid.AppendLine($"    {bestPrevStep.UniqueId}[{bestPrevStep.BMK}] --> {currentStep.UniqueId}[{currentStep.BMK}]");
                             //mermaid.AppendLine($"    {bestPrevStep.BMK}_{bestPrevStep.ObjectNameActionIoName} --> {currentStep.BMK}_{currentStep.ObjectNameActionIoName}");
                         }
                        

                        }
                }
        
                return mermaid.ToString();
            }
        }
}
