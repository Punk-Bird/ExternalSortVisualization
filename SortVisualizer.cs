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
        private Brush highlightBrush = new SolidBrush(Color.Yellow);
        private Brush pointerBrush = new SolidBrush(Color.Red);
        private Pen borderPen = new Pen(Color.Black, 2);
        private Pen highlightPen = new Pen(Color.Red, 2);
        private Font pointerFont;

        public SortVisualizer()
        {
            this.DoubleBuffered = true;
            this.BorderStyle = BorderStyle.FixedSingle;
            dataFont = new Font("Consolas", 11);
            boldFont = new Font("Consolas", 11, FontStyle.Bold);
            smallFont = new Font("Consolas", 9);
            pointerFont = new Font("Arial", 8, FontStyle.Bold);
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
            DrawFiles(g, ref x, ref y, 250, 350);

            // Если есть информация о сравнении, отображаем её
            if (currentStep.CurrentComparison != null)
            {
                DrawComparisonInfo(g, x, y);
            }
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

            // Отображаем информацию о сравнении, если есть
            if (currentStep.CurrentComparison != null)
            {
                g.DrawString($"Сравнение: {currentStep.CurrentComparison.File1Name}[{currentStep.CurrentComparison.File1Index}]={currentStep.CurrentComparison.File1Value} " +
                            $"и {currentStep.CurrentComparison.File2Name}[{currentStep.CurrentComparison.File2Index}]={currentStep.CurrentComparison.File2Value}",
                            dataFont, textBrush, x, y);
                y += 20;
                g.DrawString($"Результат: {currentStep.CurrentComparison.Result}", dataFont, pointerBrush, x, y);
                y += 25;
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
                // Рисуем элемент
                int elementX = x + 15;
                int elementY = dataY;

                // Если этот элемент выделен, рисуем фон
                if (file.HighlightedIndex == i)
                {
                    g.FillRectangle(highlightBrush, elementX - 5, elementY - 2, 35, 20);
                }

                g.DrawString($"{file.Data[i]}", dataFont, textBrush, elementX, elementY);

                // Если нужно показать указатель для этого элемента
                if (file.ShowPointer && file.HighlightedIndex == i && !string.IsNullOrEmpty(file.PointerLabel))
                {
                    DrawPointer(g, elementX + 40, elementY + 5, file.PointerLabel);
                }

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

        private void DrawPointer(Graphics g, int x, int y, string label)
        {
            // Рисуем стрелку
            Point[] arrowPoints = new Point[]
            {
                new Point(x, y),
                new Point(x + 10, y - 5),
                new Point(x + 10, y + 5),
                new Point(x, y)
            };

            g.FillPolygon(pointerBrush, arrowPoints);

            // Рисуем текст метки
            g.DrawString(label, pointerFont, pointerBrush, x + 12, y - 8);
        }

        private void DrawComparisonInfo(Graphics g, int x, int y)
        {
            // Рисуем панель с информацией о сравнении
            int infoX = this.Width - 320;
            int infoY = 20;
            int infoWidth = 300;
            int infoHeight = 80;

            g.FillRectangle(new SolidBrush(Color.LightYellow), infoX, infoY, infoWidth, infoHeight);
            g.DrawRectangle(new Pen(Color.Orange, 2), infoX, infoY, infoWidth, infoHeight);

            string comparisonText = $"СРАВНЕНИЕ:\n" +
                                  $"{currentStep.CurrentComparison.File1Name}[{currentStep.CurrentComparison.File1Index}] = {currentStep.CurrentComparison.File1Value}\n" +
                                  $"{currentStep.CurrentComparison.File2Name}[{currentStep.CurrentComparison.File2Index}] = {currentStep.CurrentComparison.File2Value}\n" +
                                  $"РЕЗУЛЬТАТ: {currentStep.CurrentComparison.Result}";

            g.DrawString(comparisonText, dataFont, textBrush, infoX + 10, infoY + 10);
        }
    }
}