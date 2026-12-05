using MigraDocCore.DocumentObjectModel;
using MigraDocCore.DocumentObjectModel.Shapes.Charts;
using MigraDocCore.Rendering;

namespace HouseholdBudgetManager.Reports;

public class PdfBuilder
{
    private readonly string _filePath;
    private readonly Document _document;

    public PdfBuilder(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentNullException(nameof(filePath));
        }
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        _filePath = filePath;
        _document = new Document();
        DefineStyles();
        _document.AddSection();
    }

    public PdfBuilder AddHeader(string header)
    {
        _document.LastSection.AddParagraph(header, "NormalBold");
        return this;
    }

    public PdfBuilder AddParagraph(string text)
    {
        _document.LastSection.AddParagraph(text, StyleNames.Normal);
        return this;
    }

    public PdfBuilder AddPieChart(string title, List<(string Caption, double Value)> data)
    {
        if (data is null || data.Count == 0)
        {
            return this;
        }

        var chart = new Chart(ChartType.Pie2D);
        var series = chart.SeriesCollection.AddSeries();
        series.Add(data.Select(x => x.Value).ToArray());

        var xseries = chart.XValues.AddXSeries();
        xseries.Add(data.Select(x => x.Caption).ToArray());

        chart.DataLabel.Type = DataLabelType.Percent;
        chart.DataLabel.Position = DataLabelPosition.OutsideEnd;

        chart.Width = Unit.FromCentimeter(16);
        chart.Height = Unit.FromCentimeter(12);

        var titleParagraph = chart.TopArea.AddParagraph(title);
        titleParagraph.Format.Font.Bold = true;

        chart.XAxis.MajorTickMark = TickMarkType.Outside;

        chart.YAxis.MajorTickMark = TickMarkType.Outside;
        chart.YAxis.HasMajorGridlines = true;

        chart.PlotArea.LineFormat.Width = 1;
        chart.PlotArea.LineFormat.Visible = true;

        chart.TopArea.AddLegend();

        _document.LastSection.Add(chart);

        return this;
    }

    public void Build()
    {
        var renderer = new PdfDocumentRenderer(true)
        {
            Document = _document
        };

        renderer.RenderDocument();
        renderer.PdfDocument.Save(_filePath);
    }

    private void DefineStyles()
    {
        var style = _document.Styles[StyleNames.Normal]!;
        style.Font.Name = "Arial";
        style.Font.Size = 11;

        style = _document.Styles[StyleNames.Heading1]!;
        style.Font.Name = "Arial";
        style.Font.Size = 18;
        style.Font.Bold = true;
        style.Font.Color = Colors.DarkBlue;
        style.ParagraphFormat.SpaceAfter = 12;
        style.ParagraphFormat.Alignment = ParagraphAlignment.Center;

        style = _document.Styles[StyleNames.Heading2]!;
        style.Font.Name = "Arial";
        style.Font.Size = 14;
        style.Font.Bold = true;
        style.Font.Color = Colors.Black;
        style.ParagraphFormat.SpaceBefore = 12;
        style.ParagraphFormat.SpaceAfter = 6;

        style = _document.Styles.AddStyle("NormalBold", StyleNames.Normal);
        style.Font.Bold = true;
        style.Font.Size = 12;
        style.ParagraphFormat.SpaceAfter = 8;
    }
}
