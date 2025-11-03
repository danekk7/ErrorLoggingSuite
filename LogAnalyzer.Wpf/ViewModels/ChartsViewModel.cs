using System;
using System.Collections.Generic;
using System.Linq;
using Logger.Core.Model;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;

namespace LogAnalyzer.Wpf.ViewModels
{
    public class ChartsViewModel
    {
        public PlotModel EventsOverTimeModel { get; private set; }

        public ChartsViewModel(IEnumerable<LogEvent> eventsList)
        {
            EventsOverTimeModel = BuildChart(eventsList);
        }

        private PlotModel BuildChart(IEnumerable<LogEvent> eventsList)
        {
            var model = new PlotModel { Title = "Ошибки и события по времени" };

            // Ось X — время
            var xAxis = new DateTimeAxis
            {
                Position = AxisPosition.Bottom,
                StringFormat = "HH:mm\ndd.MM",
                Title = "Время",
                IntervalType = DateTimeIntervalType.Hours,
                MinorIntervalType = DateTimeIntervalType.Hours,
                IsZoomEnabled = true,
                IsPanEnabled = true
            };

            // Ось Y — количество событий
            var yAxis = new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "Количество событий"
            };

            model.Axes.Add(xAxis);
            model.Axes.Add(yAxis);

            // Группировка по часу
            var grouped = eventsList
                .GroupBy(e => new DateTime(e.TimestampUtc.UtcDateTime.Year, e.TimestampUtc.UtcDateTime.Month,
                                           e.TimestampUtc.UtcDateTime.Day, e.TimestampUtc.UtcDateTime.Hour, 0, 0))
                .OrderBy(g => g.Key)
                .Select(g => new DataPoint(DateTimeAxis.ToDouble(g.Key), g.Count()));

            var series = new LineSeries
            {
                Title = "События",
                StrokeThickness = 2,
                MarkerType = MarkerType.Circle,
                MarkerSize = 3
            };

            series.Points.AddRange(grouped);
            model.Series.Add(series);

            return model;
        }
    }
}