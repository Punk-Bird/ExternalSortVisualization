using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ExternalSortVisualization
{
    public partial class SortVisualizer : Panel
    {
        private SortStep currentStep;
        private Font dataFont;
        private Font boldFont;
        private Font smallFont;
        private Brush activeBrush = new SolidBrush(Color.LightGreen);
        private Brush inactiveBrush = new SolidBrush(Color.LightGray);
        private Brush textBrush = new SolidBrush(Color.Black);
        private Pen borderPen = new Pen(Color.Black, 2);

        public SortVisualizer()
        {
            this.DoubleBuffered = true;
            this.BorderStyle = BorderStyle.FixedSingle;
            dataFont = new Font("Consolas", 11);
            boldFont = new Font("Consolas", 11, FontStyle.Bold);
            smallFont = new Font("Consolas", 9);
        }

        public void DisplayStep(SortStep step)
        {
            currentStep = step;
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (currentStep == null) return;

            var g = e.Graphics;
            int x = 20;
            int y = 20;

            // Отображаем заголовок шага
            DrawStepHeader(g, ref x, ref y);

            // Отображаем файлы
            x = 20;
            y += 40;
            DrawFiles(g, ref x, ref y, 250, 350); // Увеличил высоту файлов
        }

        private void DrawStepHeader(Graphics g, ref int x, ref int y)
        {
            string stepInfo = $"ШАГ {currentStep.StepNumber}: {currentStep.Description}";
            g.DrawString(stepInfo, boldFont, textBrush, x, y);
            y += 25;

            if (!string.IsNullOrEmpty(currentStep.CurrentOperation))
            {
                g.DrawString($"Текущая операция: {currentStep.CurrentOperation}", dataFont, textBrush, x, y);
                y += 20;
            }
        }

        private void DrawFiles(Graphics g, ref int x, ref int y, int width, int height)
        {
            foreach (var file in currentStep.Files)
            {
                if (x + width > this.Width - 40)
                {
                    x = 20;
                    y += height + 20;

                    // Если не помещается по высоте, уменьшаем размер файлов
                    if (y + height > this.Height - 40)
                    {
                        height = 300;
                        width = 220;
                    }
                }

                DrawFileBox(g, x, y, file, width, height);
                x += width + 20;
            }
        }

        private void DrawFileBox(Graphics g, int x, int y, FileState file, int width, int height)
        {
            var backgroundBrush = file.IsActive ? activeBrush : inactiveBrush;

            g.FillRectangle(backgroundBrush, x, y, width, height);
            g.DrawRectangle(borderPen, x, y, width, height);

            // Заголовок файла
            g.DrawString(file.FileName, boldFont, textBrush, x + 10, y + 10);

            // Данные файла
            int dataY = y + 40;
            int maxElements = (height - 60) / 22; // Увеличил расстояние между строками

            for (int i = 0; i < Math.Min(file.Data.Count, maxElements); i++)
            {
                g.DrawString($"{file.Data[i]}", dataFont, textBrush, x + 15, dataY);
                dataY += 22;
            }

            // Если есть скрытые элементы
            if (file.Data.Count > maxElements)
            {
                g.DrawString($"... (+{file.Data.Count - maxElements})", smallFont, textBrush, x + 15, dataY);
                dataY += 20;
            }

            // Отображаем количество элементов
            g.DrawString($"Всего: {file.Data.Count} элементов", smallFont, textBrush, x + 10, y + height - 25);
        }
    }
}