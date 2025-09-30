using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VMS.CA.Scripting;

namespace VMS.DV.PD.Scripting.Services
{
    //static classes cannot be instantiated and can only contain static members.
    public static class PDAnalysisService
    {
        public static PDAnalysis AnalyzeImages(PortalDoseImage reference, PortalDoseImage comparison,
            double dta, double dd)
        {
            var pdTemplate = new PDTemplate(
                false,
                false,
                false,
                false,
                AnalysisMode.CU,
                NormalizationMethod.MaxPredictedDose,
                true,
                0.05,
                ROIType.Field,
                10,
                dd / 100.0,
                dta,
                false,
                new List<EvaluationTestDesc> { new EvaluationTestDesc(EvaluationTestKind.GammaAreaLessThanOne, 0, 0.95, true) });
            var analysis = reference.CreateTransientAnalysis(pdTemplate, comparison);
            return analysis;
        }
    }
}
