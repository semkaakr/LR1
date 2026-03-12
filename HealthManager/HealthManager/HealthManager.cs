using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace HealthManager
{
    public class HealthManager
    {
        private Dictionary<string, decimal> activityTracking = new Dictionary<string, decimal>();
        private Dictionary<string, decimal> nutritionTracking = new Dictionary<string, decimal>();
        private Dictionary<string, decimal> sleepTracking = new Dictionary<string, decimal>();
        public void TrackActivity(string activityType, decimal duration)
        {
            if (activityTracking.ContainsKey(activityType))
            {
                activityTracking[activityType] += duration;
            }
            else
            {
                activityTracking.Add(activityType, duration);
            }
            MessageBox.Show($"Активность '{activityType}' отслежена на {duration} минут.");
        }
        public void TrackNutrition(string foodItem, decimal calories)
        {
            if (nutritionTracking.ContainsKey(foodItem))
            {
                nutritionTracking[foodItem] += calories;
            }
            else
            {
                nutritionTracking.Add(foodItem, calories);
            }
            MessageBox.Show($"Пища '{foodItem}' отслежена: {calories} калорий.");
        }
        public void TrackSleep(string date, decimal hours)
        {
            if (sleepTracking.ContainsKey(date))
            {
                sleepTracking[date] = hours;
            }
            else
            {
                sleepTracking.Add(date, hours);
            }
            MessageBox.Show($"Сон на {date} отслежен: {hours} часов.");
        }
        public void DisplayActivityReport()
        {
            var reportForm = new ReportForm();
            reportForm.ActivityTracking = activityTracking;
            reportForm.NutritionTracking = nutritionTracking;
            reportForm.SleepTracking = sleepTracking;
            reportForm.GenerateReport();
            reportForm.ShowDialog();
        }
    }
    public class ReportForm : Form

    {
        private Dictionary<string, decimal> activityTracking = new Dictionary<string, decimal>();
        private Dictionary<string, decimal> nutritionTracking = new Dictionary<string, decimal>();
        private Dictionary<string, decimal> sleepTracking = new Dictionary<string, decimal>();
        private RichTextBox reportRichTextBox;

        public Dictionary<string, decimal> ActivityTracking
        {
            set { activityTracking = value; }
        }
        public Dictionary<string, decimal> NutritionTracking
        {
            set { nutritionTracking = value; }
        }
        public Dictionary<string, decimal> SleepTracking
        {
            set { sleepTracking = value; }
        }

        public ReportForm()
        {
            Text = "Отчёт по здоровью";
            Width = 470;
            Height = 330;
            CreateControls();
        }

        private void CreateControls()
        {
            reportRichTextBox = new RichTextBox  
            {
                Location = new System.Drawing.Point(10, 10),
                Size = new System.Drawing.Size(380, 280)
            };
            Controls.Add(reportRichTextBox);
        }

        public void GenerateReport()
        {
            reportRichTextBox.Clear();

            reportRichTextBox.AppendText("Отчёт по активностям:\n");
            foreach (var activity in activityTracking)
            {
                reportRichTextBox.AppendText($" {activity.Key}: {activity.Value} минут.\n");
            }

            reportRichTextBox.AppendText("\nОтчёт по питанию:\n");
            foreach (var food in nutritionTracking)
            {
                reportRichTextBox.AppendText($" {food.Key}: {food.Value} калорий.\n");
            }

            reportRichTextBox.AppendText("\nОтчёт по сну:\n");
            foreach (var sleep in sleepTracking)
            {
                reportRichTextBox.AppendText($" {sleep.Key}: {sleep.Value} часов.\n");
            }
        }
    }
}
//    private void CreateControls()
//    {
//        var reportRichTextBox = new RichTextBox
//        {
//            Location = new System.Drawing.Point(10, 10),
//            Size = new System.Drawing.Size(380, 280)
//        };
//        reportRichTextBox.AppendText("Отчёт по активностям:\n");
//        foreach (var activity in activityTracking)
//        {
//            reportRichTextBox.AppendText($" {activity.Key}: {activity.Value} минут.\n");
//        }
//        reportRichTextBox.AppendText("\nОтчёт по питанию:\n");
//        foreach (var food in nutritionTracking)
//        {
//            reportRichTextBox.AppendText($" {food.Key}: {food.Value} калорий.\n");
//        }
//        reportRichTextBox.AppendText("\nОтчёт по сну:\n");
//        foreach (var sleep in sleepTracking)
//        {
//            reportRichTextBox.AppendText($" {sleep.Key}: {sleep.Value} часов.\n");
//        }
//        this.Controls.Add(reportRichTextBox);
//    }
//}
