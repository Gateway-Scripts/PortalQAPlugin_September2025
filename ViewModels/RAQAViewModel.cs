using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VMS.CA.Scripting;

namespace VMS.DV.PD.Scripting.ViewModels
{
    public class RAQAViewModel
    {
        public PlotModel Dosimetry0PlotModel { get; set; }
        public PlotModel Dosimetry90PlotModel { get; set; }
        public PlotModel Dosimetry270PlotModel { get; set; }
        public PlotModel Dosimetry180PlotModel { get; set; }
        public RAQAViewModel()
        {
            //initialize plot models
            Dosimetry0PlotModel = new PlotModel { Title = "Dosimetry 0°" };
            Dosimetry90PlotModel = new PlotModel { Title = "Dosimetry 90°" };
            Dosimetry180PlotModel = new PlotModel { Title = "Dosimetry 180°" };
            Dosimetry270PlotModel = new PlotModel { Title = "Dosimetry 270°" };
        }
        public bool AnalyzeRAQA(PDSession session)
        {
            //find Dosimetry 0 field.
            var dosimetry0 = session.PortalDoseImages.FirstOrDefault(pdi => pdi.PDBeam.Id == "Dosimetry0");
            var dosimetry90 = session.PortalDoseImages.FirstOrDefault(pdi => pdi.PDBeam.Id == "Dosimetry90");
            var dosimetry180 = session.PortalDoseImages.FirstOrDefault(pdi => pdi.PDBeam.Id == "Dosimetry180");
            var dosimetry270 = session.PortalDoseImages.FirstOrDefault(pdi => pdi.PDBeam.Id == "Dosimetry270");
            //Calculate Gamma Image for all fields compared to dosimetry0.
            var analysis90 = Services.PDAnalysisService.AnalyzeImages(dosimetry0, dosimetry90, 2.0, 2.0);
            var analysis180 = Services.PDAnalysisService.AnalyzeImages(dosimetry0, dosimetry180, 2.0, 2.0);
            var analysis270 = Services.PDAnalysisService.AnalyzeImages(dosimetry0, dosimetry270, 2.0, 2.0);
            //build plot image for dosimetry0
            
            BuildPlotImage(dosimetry0.Image, Dosimetry0PlotModel);
            BuildPlotImage(analysis90.GammaImage, Dosimetry90PlotModel);
            BuildPlotImage(analysis180.GammaImage, Dosimetry180PlotModel);
            BuildPlotImage(analysis270.GammaImage, Dosimetry270PlotModel);
            return analysis90.EvaluationTests.All(t=>t.TestResult == EvaluationTestResult.Passed) &&
                analysis180.EvaluationTests.All(t => t.TestResult == EvaluationTestResult.Passed) &&
                analysis270.EvaluationTests.All(t => t.TestResult == EvaluationTestResult.Passed);
        }

        private void BuildPlotImage(ImageRT image, PlotModel plotModel)
        {
            var gImage = image.FramesRT.First();
            ushort[,] pixels = new ushort[gImage.XSize, gImage.YSize];
            double[,] plotPixels = new double[gImage.XSize, gImage.YSize];
            image.FramesRT.First().GetVoxels(0, pixels);

            for (int i = 0; i < gImage.XSize; i++)
            {
                for (int j = 0; j < gImage.YSize; j++)
                {
                    double value = gImage.VoxelToDisplayValue(pixels[i, j]);
                    //multiply gamma values > 1 by 100 to make them more visible on the plot. 
                    plotPixels[i, gImage.YSize - 1 - j] = value < 1 ? value : value * 100.0;
                }
            }
            plotModel.Series.Clear();
            plotModel.Axes.Add(new LinearColorAxis
            {
                Palette = OxyPalettes.Jet(100),
                IsAxisVisible = false
            });
            HeatMapSeries hms = new HeatMapSeries()
            {
                X0 = 0,
                X1 = gImage.XSize,
                Y0 = 0,
                Y1 = gImage.YSize,
                RenderMethod = HeatMapRenderMethod.Bitmap,
                Data = plotPixels,
            };
            plotModel.Series.Add(hms);
            //refresh plot.
            plotModel.InvalidatePlot(true);
        }
    }
}
