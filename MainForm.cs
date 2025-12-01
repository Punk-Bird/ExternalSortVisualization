using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ExternalSortVisualization.Algorithms;

namespace ExternalSortVisualization
{
    public partial class MainForm : Form
    {
        private ComboBox algorithmComboBox;
        private Button generateButton;
        private Button sortButton;
        private Button prevStepButton;
        private Button nextStepButton;
        private TextBox dataTextBox;
        private TextBox stepExplanationTextBox;
        private TextBox algorithmDescriptionTextBox;
        private SortVisualizer visualizer;
        private Label stepInfoLabel;
        private ListBox stepsListBox;
        private Label stepsLabel;
        private Label dataLabel;
        private Label algorithmLabel;
        private Label stepExplanationLabel;
        private Label algorithmDescriptionLabel;

        private List<SortStep> currentSteps;
        private int currentStepIndex = -1;
        private Random random = new Random();

        public MainForm()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Визуализация внешних сортировок";
            this.Size = new Size(1400, 900);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Верхняя панель управления
            var topPanel = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(1370, 40),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(topPanel);

            // Заголовок для данных
            dataLabel = new Label
            {
                Text = "Данные:",
                Location = new Point(10, 10),
                Size = new Size(50, 20)
            };
            topPanel.Controls.Add(dataLabel);

            // Поле для ввода/отображения данных
            dataTextBox = new TextBox
            {
                Location = new Point(65, 7),
                Size = new Size(150, 25),
                Text = "5, 2, 8, 1, 9, 3, 7, 4, 6"
            };
            topPanel.Controls.Add(dataTextBox);

            // Заголовок для алгоритма
            algorithmLabel = new Label
            {
                Text = "Алгоритм:",
                Location = new Point(225, 10),
                Size = new Size(60, 20)
            };
            topPanel.Controls.Add(algorithmLabel);

            // ComboBox для выбора алгоритма
            algorithmComboBox = new ComboBox
            {
                Location = new Point(290, 7),
                Size = new Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            algorithmComboBox.Items.AddRange(new object[] {
                "Двухпутевое слияние",
                "Естественное слияние",
                "Многопутевое слияние"
            });
            algorithmComboBox.SelectedIndex = 0;
            algorithmComboBox.SelectedIndexChanged += AlgorithmComboBox_SelectedIndexChanged;
            topPanel.Controls.Add(algorithmComboBox);

            // Кнопка генерации данных
            generateButton = new Button
            {
                Text = "Сгенерировать",
                Location = new Point(450, 7),
                Size = new Size(100, 25)
            };
            generateButton.Click += GenerateButton_Click;
            topPanel.Controls.Add(generateButton);

            // Кнопка начала сортировки
            sortButton = new Button
            {
                Text = "Сортировать",
                Location = new Point(560, 7),
                Size = new Size(100, 25)
            };
            sortButton.Click += SortButton_Click;
            topPanel.Controls.Add(sortButton);

            // Визуализатор
            visualizer = new SortVisualizer
            {
                Location = new Point(10, 60),
                Size = new Size(1370, 450)
            };
            this.Controls.Add(visualizer);

            // Панель управления под визуализатором
            var controlPanel = new Panel
            {
                Location = new Point(10, 520),
                Size = new Size(1370, 40),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(controlPanel);

            // Кнопки навигации по шагам
            prevStepButton = new Button
            {
                Text = "← Предыдущий",
                Location = new Point(10, 5),
                Size = new Size(100, 30),
                Enabled = false
            };
            prevStepButton.Click += PrevStepButton_Click;
            controlPanel.Controls.Add(prevStepButton);

            nextStepButton = new Button
            {
                Text = "Следующий →",
                Location = new Point(120, 5),
                Size = new Size(100, 30),
                Enabled = false
            };
            nextStepButton.Click += NextStepButton_Click;
            controlPanel.Controls.Add(nextStepButton);

            // Информация о шаге
            stepInfoLabel = new Label
            {
                Location = new Point(230, 10),
                Size = new Size(200, 20),
                Text = "Шаг: -/-",
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            controlPanel.Controls.Add(stepInfoLabel);

            // Разделительная линия
            var separator = new Label
            {
                Location = new Point(10, 570),
                Size = new Size(1370, 2),
                BorderStyle = BorderStyle.Fixed3D,
                BackColor = Color.Gray
            };
            this.Controls.Add(separator);

            // Левая панель - список шагов
            var leftPanel = new Panel
            {
                Location = new Point(10, 580),
                Size = new Size(400, 280),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(leftPanel);

            // Label для списка шагов
            stepsLabel = new Label
            {
                Text = "СПИСОК ШАГОВ:",
                Location = new Point(10, 10),
                Size = new Size(150, 20),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            leftPanel.Controls.Add(stepsLabel);

            // Список шагов
            stepsListBox = new ListBox
            {
                Location = new Point(10, 35),
                Size = new Size(375, 230),
                Font = new Font("Consolas", 9)
            };
            stepsListBox.SelectedIndexChanged += StepsListBox_SelectedIndexChanged;
            leftPanel.Controls.Add(stepsListBox);

            // Центральная панель - подробное объяснение текущего шага
            var centerPanel = new Panel
            {
                Location = new Point(420, 580),
                Size = new Size(450, 280),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(centerPanel);

            // Label для объяснения шага
            stepExplanationLabel = new Label
            {
                Text = "ПОДРОБНОЕ ОБЪЯСНЕНИЕ ТЕКУЩЕГО ШАГА:",
                Location = new Point(10, 10),
                Size = new Size(300, 20),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            centerPanel.Controls.Add(stepExplanationLabel);

            // Объяснение текущего шага
            stepExplanationTextBox = new TextBox
            {
                Location = new Point(10, 35),
                Size = new Size(425, 230),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true,
                Font = new Font("Consolas", 9),
                BackColor = Color.LightYellow,
                WordWrap = true,  // Добавьте эту строку
                AcceptsReturn = true  // Добавьте эту строку
            };
            centerPanel.Controls.Add(stepExplanationTextBox);

            // Правая панель - общее описание алгоритма
            var rightPanel = new Panel
            {
                Location = new Point(880, 580),
                Size = new Size(500, 280),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(rightPanel);

            // Label для описания алгоритма
            algorithmDescriptionLabel = new Label
            {
                Text = "ОБЩЕЕ ОПИСАНИЕ АЛГОРИТМА:",
                Location = new Point(10, 10),
                Size = new Size(250, 20),
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            rightPanel.Controls.Add(algorithmDescriptionLabel);

            // Общее описание алгоритма
            algorithmDescriptionTextBox = new TextBox
            {
                Location = new Point(10, 35),
                Size = new Size(475, 230),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true,
                Font = new Font("Consolas", 9),
                BackColor = Color.LightCyan,
                WordWrap = true,  // Добавьте эту строку
                AcceptsReturn = true  // Добавьте эту строку
            };
            rightPanel.Controls.Add(algorithmDescriptionTextBox);

            UpdateAlgorithmDescription();
        }

        private void AlgorithmComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateAlgorithmDescription();
        }

        private void GenerateButton_Click(object sender, EventArgs e)
        {
            var data = new List<int>();
            for (int i = 0; i < 10; i++)
            {
                data.Add(random.Next(1, 100));
            }
            dataTextBox.Text = string.Join(", ", data);
        }

        private void SortButton_Click(object sender, EventArgs e)
        {
            try
            {
                var data = ParseData(dataTextBox.Text);
                if (data.Count == 0)
                {
                    MessageBox.Show("Введите данные для сортировки");
                    return;
                }

                IExternalSortAlgorithm algorithm = algorithmComboBox.SelectedIndex switch
                {
                    0 => new TwoWayMergeSort(),
                    1 => new NaturalMergeSort(),
                    2 => new MultiWayMergeSort(),
                    _ => new TwoWayMergeSort()
                };

                currentSteps = algorithm.Sort(data);
                currentStepIndex = -1;

                prevStepButton.Enabled = false;
                nextStepButton.Enabled = currentSteps.Count > 0;

                UpdateStepsList();

                if (currentSteps.Count > 0)
                {
                    stepsListBox.SelectedIndex = 0;
                    ShowNextStep();
                }

                UpdateAlgorithmDescription();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private List<int> ParseData(string text)
        {
            var result = new List<int>();
            var parts = text.Split(new[] { ',', ' ', ';' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var part in parts)
            {
                if (int.TryParse(part.Trim(), out int number))
                {
                    result.Add(number);
                }
            }
            return result;
        }

        private void PrevStepButton_Click(object sender, EventArgs e)
        {
            if (currentStepIndex > 0)
            {
                currentStepIndex--;
                ShowCurrentStep();
                UpdateStepsListSelection();
            }
        }

        private void NextStepButton_Click(object sender, EventArgs e)
        {
            ShowNextStep();
        }

        private void StepsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (stepsListBox.SelectedIndex >= 0 && currentSteps != null)
            {
                currentStepIndex = stepsListBox.SelectedIndex;
                ShowCurrentStep();
            }
        }

        private void ShowNextStep()
        {
            if (currentSteps == null || currentStepIndex >= currentSteps.Count - 1)
                return;

            currentStepIndex++;
            ShowCurrentStep();
            UpdateStepsListSelection();
        }

        private void ShowCurrentStep()
        {
            if (currentSteps != null && currentStepIndex >= 0 && currentStepIndex < currentSteps.Count)
            {
                visualizer.DisplayStep(currentSteps[currentStepIndex]);
                stepInfoLabel.Text = $"Шаг: {currentStepIndex + 1}/{currentSteps.Count}";

                // Обновляем объяснение текущего шага
                if (!string.IsNullOrEmpty(currentSteps[currentStepIndex].DetailedExplanation))
                {
                    stepExplanationTextBox.Text = currentSteps[currentStepIndex].DetailedExplanation;
                }
                else
                {
                    stepExplanationTextBox.Text = currentSteps[currentStepIndex].Description;
                }

                prevStepButton.Enabled = currentStepIndex > 0;
                nextStepButton.Enabled = currentStepIndex < currentSteps.Count - 1;
            }
        }

        private void UpdateStepsList()
        {
            stepsListBox.Items.Clear();
            if (currentSteps != null)
            {
                foreach (var step in currentSteps)
                {
                    string shortDescription = step.Description.Length > 35
                        ? step.Description.Substring(0, 35) + "..."
                        : step.Description;
                    stepsListBox.Items.Add($"Шаг {step.StepNumber:00}: {shortDescription}");
                }
            }
        }

        private void UpdateStepsListSelection()
        {
            if (stepsListBox.Items.Count > 0 && currentStepIndex >= 0 && currentStepIndex < stepsListBox.Items.Count)
            {
                stepsListBox.SelectedIndex = currentStepIndex;
                stepsListBox.TopIndex = Math.Max(0, currentStepIndex - 3);
            }
        }

        private void UpdateAlgorithmDescription()
        {
            string description = algorithmComboBox.SelectedIndex switch
            {
                0 => GetTwoWayMergeDescription(),
                1 => GetNaturalMergeDescription(),
                2 => GetMultiWayMergeDescription(),
                _ => GetTwoWayMergeDescription()
            };

            algorithmDescriptionTextBox.Text = description;
            stepExplanationTextBox.Text = "Выберите алгоритм и нажмите 'Сортировать' для начала визуализации.";
        }

        private string GetTwoWayMergeDescription()
        {
            return @"ДВУХПУТЕВАЯ СОРТИРОВКА СЛИЯНИЕМ

ОСНОВНАЯ ИДЕЯ:
Алгоритм разделяет исходные данные на две части, сортирует их рекурсивно, 
затем объединяет две отсортированные части в один отсортированный массив.

ПРИНЦИП РАБОТЫ:
1. РАСПРЕДЕЛЕНИЕ - Исходные данные попеременно распределяются по двум файлам
2. СЛИЯНИЕ - Элементы из обоих файлов сравниваются и сливаются в упорядоченные последовательности
3. УВЕЛИЧЕНИЕ СЕРИЙ - На каждой следующей фазе размер упорядоченных серий удваивается
4. ПОВТОРЕНИЕ - Процесс повторяется до полной сортировки всех элементов

ОСОБЕННОСТИ:
- Временная сложность: O(n log n) в любом случае
- Пространственная сложность: O(n)
- Стабильная сортировка
- Эффективна для больших объемов данных

ПРЕИМУЩЕСТВА:
- Гарантированное время выполнения
- Устойчивость к исходному порядку данных
- Хорошая производительность на внешней памяти";
        }

        private string GetNaturalMergeDescription()
        {
            return @"ЕСТЕСТВЕННАЯ СОРТИРОВКА СЛИЯНИЕМ

ОСНОВНАЯ ИДЕЯ:
Алгоритм использует естественные упорядоченные последовательности (серии) 
в исходных данных, что может сократить количество необходимых слияний.

ПРИНЦИП РАБОТЫ:
1. ОПРЕДЕЛЕНИЕ СЕРИЙ - Данные разбиваются на естественные упорядоченные последовательности
2. РАСПРЕДЕЛЕНИЕ - Серии поочередно распределяются по двум вспомогательным файлам
3. СЛИЯНИЕ - Серии из обоих файлов сливаются в более длинные упорядоченные последовательности
4. ПОВТОРЕНИЕ - Процесс повторяется до тех пор, пока не останется одна серия

ОСОБЕННОСТИ:
- Количество фаз зависит от исходной упорядоченности данных
- В лучшем случае: O(n) при уже отсортированных данных
- В худшем случае: O(n log n)
- Адаптивный алгоритм

ПРЕИМУЩЕСТВА:
- Эффективна для частично отсортированных данных
- Меньшее количество операций при благоприятных условиях
- Естественное поведение на реальных данных";
        }

        private string GetMultiWayMergeDescription()
        {
            return @"МНОГОПУТЕВАЯ СОРТИРОВКА СЛИЯНИЕМ

ОСНОВНАЯ ИДЕЯ:
Алгоритм использует более двух вспомогательных файлов для уменьшения 
количества проходов по данным и ускорения процесса сортировки.

ПРИНЦИП РАБОТЫ:
1. РАСПРЕДЕЛЕНИЕ - Данные равномерно распределяются по N вспомогательным файлам
2. N-ПУТЕВОЕ СЛИЯНИЕ - Одновременно сливаются серии из всех N файлов
3. ВЫБОР МИНИМУМА - На каждом шаге выбирается минимальный элемент среди всех файлов
4. УВЕЛИЧЕНИЕ СЕРИЙ - Размер серий увеличивается в N раз на каждой фазе
5. ПОВТОРЕНИЕ - Процесс продолжается до полной сортировки

ОСОБЕННОСТИ:
- Количество проходов: O(log_N n) вместо O(log_2 n)
- Требует больше оперативной памяти для хранения указателей
- Эффективна при работе с внешними носителями
- В данной реализации используется 3-путевое слияние

ПРЕИМУЩЕСТВА:
- Меньшее количество фаз слияния
- Высокая эффективность на больших объемах данных
- Оптимальна для систем с ограниченной оперативной памятью";
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.ResumeLayout(false);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Дополнительная инициализация при загрузке формы
        }
    }
}